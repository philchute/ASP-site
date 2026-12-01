using System.Text.Json;
using ASP_site.Helpers;
using ASP_site.Services;

namespace ASP_site.Tests
{
    public class TractatusNumberTests
    {
        [Theory]
        [InlineData("Preface", "Preface")]
        [InlineData("1", "1")]
        [InlineData("1.1", "1.1")]
        [InlineData("1.1.1", "1.11")]
        [InlineData("1.2.1", "1.21")]
        [InlineData("2.0.1", "2.01")]
        [InlineData("2.0.1.2.1", "2.0121")]
        [InlineData("4.0.3.1.2", "4.0312")]
        [InlineData("5.5.4.2.2", "5.5422")]
        [InlineData("5.6.1", "5.61")]
        [InlineData("6.5.4", "6.54")]
        [InlineData("7", "7")]
        public void PrintedNumbers_RoundTrip(string treeId, string canonical)
        {
            Assert.Equal(canonical, TractatusNumbers.ToCanonical(treeId));
            Assert.Equal(treeId, TractatusNumbers.ToTreeId(canonical));
        }

        [Fact]
        public void EveryStructureId_RoundTrips()
        {
            var ids = AllTreeIds();
            Assert.True(ids.Count > 500);
            foreach (var id in ids)
            {
                var canonical = TractatusNumbers.ToCanonical(id);
                Assert.Equal(id, TractatusNumbers.ToTreeId(canonical));
            }
        }

        [Fact]
        public void Scope_ExactRangeAndPrefix()
        {
            var order = new List<string> { "2", "2.01", "2.011", "2.012", "2.0121", "2.02", "2.06", "2.063", "2.1" };

            Assert.True(TractatusNumbers.TryParseScope("4.0312", out var exact));
            Assert.Equal("exact", exact.Kind);
            Assert.True(TractatusNumbers.Covers(exact, "4.0312", order));
            Assert.False(TractatusNumbers.Covers(exact, "4.031", order));

            Assert.True(TractatusNumbers.TryParseScope("4.0312 The fundamental thought", out var titled));
            Assert.Equal("The fundamental thought", titled.Title);
            Assert.Equal("4.0312", titled.Label);

            Assert.True(TractatusNumbers.TryParseScope("2.01–2.063", out var range));
            Assert.Equal("range", range.Kind);
            Assert.True(TractatusNumbers.Covers(range, "2.01", order));
            Assert.True(TractatusNumbers.Covers(range, "2.0121", order));
            Assert.True(TractatusNumbers.Covers(range, "2.063", order));
            Assert.False(TractatusNumbers.Covers(range, "2", order));
            Assert.False(TractatusNumbers.Covers(range, "2.1", order));

            Assert.True(TractatusNumbers.TryParseScope("2.01-2.063", out var hyphenated));
            Assert.Equal("2.01–2.063", hyphenated.Label);

            Assert.True(TractatusNumbers.TryParseScope("5.6*", out var prefix));
            Assert.True(TractatusNumbers.Covers(prefix, "5.6", order));
            Assert.True(TractatusNumbers.Covers(prefix, "5.61", order));
            Assert.True(TractatusNumbers.Covers(prefix, "5.6331", order));
            Assert.False(TractatusNumbers.Covers(prefix, "5.5", order));
            Assert.False(TractatusNumbers.Covers(prefix, "6", order));

            Assert.True(TractatusNumbers.TryParseScope("1*", out var main));
            Assert.True(TractatusNumbers.Covers(main, "1", order));
            Assert.True(TractatusNumbers.Covers(main, "1.21", order));
            Assert.False(TractatusNumbers.Covers(main, "2", order));
        }

        [Fact]
        public void ExtractCitations_UsesKnownOgdenRemarks()
        {
            var ogden = LoadOgden();
            var known = new HashSet<string>(StringComparer.Ordinal) { "4.31", "4.442", "4.0312", "5.101", "5.31", "6.54", "2.0121" };

            Assert.Empty(TractatusNumbers.ExtractCitations(ogden["4.0.3.1.2"], known));
            Assert.Empty(TractatusNumbers.ExtractCitations(ogden["6.5.4"], known));

            var from531 = TractatusNumbers.ExtractCitations(ogden["5.3.1"], known);
            Assert.Contains("4.31", from531);
            Assert.Contains("4.442", from531);
            Assert.DoesNotContain("5.31", from531);

            var synthetic = "See 2.0121 and 6.54, ignore 1.5 and p.20.";
            var found = TractatusNumbers.ExtractCitations(synthetic, known);
            Assert.Equal(new[] { "2.0121", "6.54" }, found);
        }

        [Fact]
        public void Linkify_SkipsSvgMathAndUnknownNumbers()
        {
            var known = new HashSet<string>(StringComparer.Ordinal) { "4.0312", "1.11" };
            var text = "<svg><path d=\"M 1.11 2\"></path></svg> See 4.0312. [math]1.11[/math] not 1.5.";
            var linked = TractatusNumbers.LinkifyPropositionNumbers(text, known);

            Assert.Contains("<path d=\"M 1.11 2\"></path>", linked);
            Assert.Contains("[math]1.11[/math]", linked);
            Assert.Contains("data-canonical=\"4.0312\"", linked);
            Assert.DoesNotContain(">1.5<", linked);
            Assert.Equal(1, Count(linked, "tractatus-ref"));
        }

        [Fact]
        public void CommentaryBody_LinksRemarksAndCitations()
        {
            var works = new Dictionary<string, TractatusBibliographyEntry>
            {
                ["white2006"] = new TractatusBibliographyEntry
                {
                    Id = "white2006",
                    Author = "Roger M. White",
                    Year = "2006",
                    Title = "Reader's Guide"
                }
            };

            var prepared = TractatusNumbers.PrepareCommentaryBody("Compare [[1.11]] with [@white2006 145].", works);
            Assert.Contains("data-canonical=\"1.11\"", prepared.Markdown);
            Assert.Equal("1.11", Assert.Single(prepared.PropositionRefs));
            var citation = Assert.Single(prepared.Citations);
            Assert.Equal("white2006", citation.WorkId);
            Assert.Equal("145", citation.Locator);
            Assert.Equal("White 2006, p. 145", citation.Label);

            var html = new MarkdownService().Parse(prepared.Markdown);
            Assert.Contains("tractatus-ref", html);
            Assert.DoesNotContain("&lt;a", html);
        }

        [Fact]
        public void CitationGraph_RecordsCitesAndCitedBy()
        {
            var texts = new Dictionary<string, string>
            {
                ["5.3.1"] = LoadOgden()["5.3.1"],
                ["4.3.1"] = "The schema.",
                ["4.0.3.1.2"] = LoadOgden()["4.0.3.1.2"],
                ["6.5.4"] = LoadOgden()["6.5.4"]
            };
            var order = new List<string> { "4.0312", "4.31", "4.442", "5.31", "6.54" };
            var canonicalToTree = new Dictionary<string, string>
            {
                ["4.0312"] = "4.0.3.1.2",
                ["4.31"] = "4.3.1",
                ["4.442"] = "4.4.4.2",
                ["5.31"] = "5.3.1",
                ["6.54"] = "6.5.4"
            };
            var known = new HashSet<string>(canonicalToTree.Keys, StringComparer.Ordinal);
            var graph = TractatusNumbers.BuildCitationGraph(texts, known, order, canonicalToTree);

            Assert.Equal(new[] { "4.31", "4.442" }, graph.Cites["5.3.1"]);
            Assert.Equal(new[] { "5.31" }, graph.CitedBy["4.3.1"]);
            Assert.False(graph.Cites.ContainsKey("4.0.3.1.2"));
            Assert.False(graph.Cites.ContainsKey("6.5.4"));
        }

        [Fact]
        public void MigratedNotes_UsePrintedNumbers()
        {
            var markdown = File.ReadAllText(RepoPath("wwwroot", "data", "commentary", "notes.md"));
            var entries = TractatusNumbers.ParseEntries(markdown);
            var canonicals = entries.Select(entry => entry.Scope.Label).ToList();

            Assert.Contains("Preface", canonicals);
            Assert.Contains("1.11", canonicals);
            Assert.Contains("2.0121", canonicals);
            Assert.Contains("4.0312", canonicals);
            Assert.Contains("5.5422", canonicals);
            Assert.Contains("5.61", canonicals);
            Assert.Contains("6.54", canonicals);
            Assert.DoesNotContain("1.1.1", canonicals);
            Assert.Equal(14, entries.Count);

            var order = AllTreeIds().Select(TractatusNumbers.ToCanonical).ToList();
            var tree = order.ToDictionary(id => id, TractatusNumbers.ToTreeId, StringComparer.Ordinal);
            foreach (var entry in entries)
            {
                Assert.Contains(order, canonical => TractatusNumbers.Covers(entry.Scope, canonical, order));
                Assert.True(tree.ContainsKey(entry.Scope.Start));
            }
        }

        [Fact]
        public void ForJsonScript_HidesScriptClosers()
        {
            var encoded = TractatusNumbers.ForJsonScript("{\"html\":\"</script><p>Phil's</p>\"}");
            Assert.DoesNotContain("<", encoded);
            Assert.Contains("\\u003c", encoded);
            Assert.Contains("Phil's", encoded);
        }

        private static int Count(string text, string token)
        {
            var count = 0;
            var index = 0;
            while ((index = text.IndexOf(token, index, StringComparison.Ordinal)) >= 0)
            {
                count++;
                index += token.Length;
            }
            return count;
        }

        private static Dictionary<string, string> LoadOgden()
        {
            var json = File.ReadAllText(RepoPath("wwwroot", "data", "englishOgdenRamsey.json"));
            return JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? new Dictionary<string, string>();
        }

        private static List<string> AllTreeIds()
        {
            var json = File.ReadAllText(RepoPath("wwwroot", "data", "structure.json"));
            var nodes = JsonSerializer.Deserialize<List<StructureNode>>(json) ?? new List<StructureNode>();
            var ids = new List<string>();
            void Walk(List<StructureNode>? items)
            {
                if (items == null) return;
                foreach (var node in items)
                {
                    ids.Add(node.Id);
                    Walk(node.Children);
                }
            }
            Walk(nodes);
            return ids;
        }

        private static string RepoPath(params string[] parts)
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                var candidate = Path.Combine(new[] { dir.FullName }.Concat(parts).ToArray());
                if (File.Exists(candidate)) return candidate;
                dir = dir.Parent;
            }
            throw new FileNotFoundException(string.Join("/", parts));
        }

        private sealed class StructureNode
        {
            public string Id { get; set; } = "";
            public List<StructureNode> Children { get; set; } = new();
        }
    }
}
