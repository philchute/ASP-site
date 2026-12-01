using System.Text.Json;
using System.Text.Json.Serialization;
using ASP_site.Services;

namespace ASP_site.Helpers
{
    public static class TractatusCommentaryLoader
    {
        private static readonly JsonSerializerOptions ReadOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip
        };

        public static TractatusCommentaryPayload Load(
            string dataDirectory,
            MarkdownService markdown,
            IReadOnlyList<string> readingOrder,
            IReadOnlyDictionary<string, string> canonicalToTree,
            IReadOnlyDictionary<string, string>? ogdenByTreeId)
        {
            var payload = new TractatusCommentaryPayload();
            var works = LoadBibliography(Path.Combine(dataDirectory, "bibliography.json"));
            payload.Bibliography = works.Values
                .Select(work => new TractatusBibliographyEntry
                {
                    Id = work.Id,
                    Title = work.Title,
                    Author = work.Author,
                    Year = work.Year
                })
                .ToList();
            payload.Editions = LoadEditions(Path.Combine(dataDirectory, "commentary", "editions.json"));
            payload.Tracks = LoadTracks(Path.Combine(dataDirectory, "commentary"), markdown, works, readingOrder, canonicalToTree);

            if (ogdenByTreeId != null)
            {
                var known = new HashSet<string>(readingOrder, StringComparer.Ordinal);
                var graph = TractatusNumbers.BuildCitationGraph(ogdenByTreeId, known, readingOrder, canonicalToTree);
                payload.Cites = graph.Cites;
                payload.CitedBy = graph.CitedBy;
            }

            return payload;
        }

        private static Dictionary<string, BibliographyFileEntry> LoadBibliography(string path)
        {
            var works = new Dictionary<string, BibliographyFileEntry>(StringComparer.Ordinal);
            if (!File.Exists(path)) return works;

            var entries = JsonSerializer.Deserialize<List<BibliographyFileEntry>>(File.ReadAllText(path), ReadOptions)
                ?? new List<BibliographyFileEntry>();
            foreach (var entry in entries)
            {
                if (string.IsNullOrWhiteSpace(entry.Id)) continue;
                works[entry.Id] = entry;
            }
            return works;
        }

        private static List<TractatusEditionLink> LoadEditions(string path)
        {
            if (!File.Exists(path)) return new List<TractatusEditionLink>();
            return JsonSerializer.Deserialize<List<TractatusEditionLink>>(File.ReadAllText(path), ReadOptions)
                ?? new List<TractatusEditionLink>();
        }

        private static List<TractatusTrack> LoadTracks(
            string commentaryDirectory,
            MarkdownService markdown,
            IReadOnlyDictionary<string, BibliographyFileEntry> works,
            IReadOnlyList<string> readingOrder,
            IReadOnlyDictionary<string, string> canonicalToTree)
        {
            var tracks = new List<TractatusTrack>();
            var manifestPath = Path.Combine(commentaryDirectory, "tracks.json");
            if (!File.Exists(manifestPath)) return tracks;

            var manifest = JsonSerializer.Deserialize<List<TrackManifestEntry>>(File.ReadAllText(manifestPath), ReadOptions)
                ?? new List<TrackManifestEntry>();
            var workLookup = works.ToDictionary(
                pair => pair.Key,
                pair => new TractatusBibliographyEntry
                {
                    Id = pair.Value.Id,
                    Title = pair.Value.Title,
                    Author = pair.Value.Author,
                    Year = pair.Value.Year
                },
                StringComparer.Ordinal);

            foreach (var item in manifest)
            {
                if (string.IsNullOrWhiteSpace(item.Id) || string.IsNullOrWhiteSpace(item.File)) continue;
                var track = new TractatusTrack
                {
                    Id = item.Id,
                    Title = item.Title,
                    Description = item.Description
                };
                var filePath = Path.Combine(commentaryDirectory, item.File);
                if (File.Exists(filePath))
                {
                    var source = File.ReadAllText(filePath);
                    foreach (var draft in TractatusNumbers.ParseEntries(source))
                    {
                        var prepared = TractatusNumbers.PrepareCommentaryBody(draft.Markdown, workLookup);
                        var treeIds = readingOrder
                            .Where(canonical => TractatusNumbers.Covers(draft.Scope, canonical, readingOrder))
                            .Select(canonical => canonicalToTree[canonical])
                            .ToList();
                        track.Entries.Add(new TractatusTrackEntry
                        {
                            ScopeLabel = draft.Scope.Label,
                            Title = draft.Scope.Title,
                            TreeIds = treeIds,
                            Html = markdown.Parse(prepared.Markdown),
                            Citations = prepared.Citations
                        });
                    }
                }
                tracks.Add(track);
            }

            return tracks;
        }

        private sealed class TrackManifestEntry
        {
            public string Id { get; set; } = "";
            public string Title { get; set; } = "";
            public string Description { get; set; } = "";
            public string File { get; set; } = "";
        }

        private sealed class BibliographyFileEntry
        {
            public string Id { get; set; } = "";
            public string Title { get; set; } = "";
            public string Author { get; set; } = "";
            public string Year { get; set; } = "";

            [JsonPropertyName("ISBN")]
            public string? Isbn { get; set; }
        }
    }
}
