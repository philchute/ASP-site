using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace ASP_site.Helpers
{
    public readonly record struct TractatusScope(string Kind, string Label, string Start, string? End, string? Title);

    public static class TractatusNumbers
    {
        private static readonly Regex ScopeHeading = new(
            @"^(?<body>Preface|\d+(?:\.\d+)?(?:\s*[\u2013\u2014\-]\s*(?:Preface|\d+(?:\.\d+)?)|\*)?)(?:\s+(?<title>.+))?$",
            RegexOptions.CultureInvariant | RegexOptions.Compiled);

        private static readonly Regex CanonicalToken = new(
            @"^(?:Preface|\d+(?:\.\d+)?)$",
            RegexOptions.CultureInvariant | RegexOptions.Compiled);

        private static readonly Regex DecimalToken = new(
            @"\b\d+\.\d+\b",
            RegexOptions.CultureInvariant | RegexOptions.Compiled);

        private static readonly Regex PropositionRef = new(
            @"\[\[([^\]]+)\]\]",
            RegexOptions.CultureInvariant | RegexOptions.Compiled);

        private static readonly Regex WorkCite = new(
            @"\[@([A-Za-z0-9_-]+)(?:\s+([^\]]+))?\]",
            RegexOptions.CultureInvariant | RegexOptions.Compiled);

        public static string ToCanonical(string? treeId)
        {
            if (string.IsNullOrEmpty(treeId) || treeId == "Preface" || !treeId.Contains('.'))
                return treeId ?? "";

            var split = treeId.IndexOf('.');
            return treeId[..split] + "." + treeId[(split + 1)..].Replace(".", "");
        }

        public static string ToTreeId(string? canonical)
        {
            if (string.IsNullOrEmpty(canonical) || canonical == "Preface" || !canonical.Contains('.'))
                return canonical ?? "";

            var split = canonical.IndexOf('.');
            return canonical[..split] + "." + string.Join(".", canonical[(split + 1)..].ToCharArray());
        }

        public static bool TryParseScope(string? heading, out TractatusScope scope)
        {
            scope = default;
            if (string.IsNullOrWhiteSpace(heading)) return false;

            var match = ScopeHeading.Match(heading.Trim());
            if (!match.Success) return false;

            var body = match.Groups["body"].Value.Trim();
            var title = match.Groups["title"].Success ? match.Groups["title"].Value.Trim() : null;
            if (title?.Length == 0) title = null;

            if (body.EndsWith('*'))
            {
                var start = body[..^1].Trim();
                if (!IsCanonical(start)) return false;
                scope = new TractatusScope("prefix", start + "*", start, null, title);
                return true;
            }

            var dash = body.IndexOfAny(new[] { '\u2013', '\u2014', '-' });
            if (dash >= 0)
            {
                var start = body[..dash].Trim();
                var end = body[(dash + 1)..].Trim();
                if (!IsCanonical(start) || !IsCanonical(end)) return false;
                scope = new TractatusScope("range", start + "–" + end, start, end, title);
                return true;
            }

            if (!IsCanonical(body)) return false;
            scope = new TractatusScope("exact", body, body, null, title);
            return true;
        }

        public static bool Covers(TractatusScope scope, string canonical, IReadOnlyList<string> readingOrder)
        {
            if (string.IsNullOrEmpty(canonical)) return false;

            switch (scope.Kind)
            {
                case "exact":
                    return string.Equals(canonical, scope.Start, StringComparison.Ordinal);
                case "prefix":
                    return IsUnderPrefix(canonical, scope.Start);
                case "range":
                    if (scope.End == null) return false;
                    var start = IndexOfOrdinal(readingOrder, scope.Start);
                    var end = IndexOfOrdinal(readingOrder, scope.End);
                    var at = IndexOfOrdinal(readingOrder, canonical);
                    if (start < 0 || end < 0 || at < 0) return false;
                    if (start > end) (start, end) = (end, start);
                    return at >= start && at <= end;
                default:
                    return false;
            }
        }

        public static bool IsUnderPrefix(string canonical, string prefix)
        {
            if (string.Equals(canonical, prefix, StringComparison.Ordinal)) return true;
            if (canonical.StartsWith(prefix + ".", StringComparison.Ordinal)) return true;
            return prefix.Contains('.')
                && canonical.StartsWith(prefix, StringComparison.Ordinal)
                && canonical.Length > prefix.Length
                && char.IsDigit(canonical[prefix.Length]);
        }

        public static List<string> ExtractCitations(string? text, IReadOnlySet<string> knownCanonical)
        {
            var found = new List<string>();
            if (string.IsNullOrEmpty(text) || knownCanonical.Count == 0) return found;

            foreach (var segment in VisibleSegments(text))
            {
                foreach (Match match in DecimalToken.Matches(segment))
                {
                    if (knownCanonical.Contains(match.Value))
                        found.Add(match.Value);
                }
            }
            return found;
        }

        public static TractatusCitationGraph BuildCitationGraph(
            IReadOnlyDictionary<string, string> textByTreeId,
            IReadOnlySet<string> knownCanonical,
            IReadOnlyList<string> readingOrder,
            IReadOnlyDictionary<string, string> canonicalToTree)
        {
            var rank = new Dictionary<string, int>(readingOrder.Count, StringComparer.Ordinal);
            for (var i = 0; i < readingOrder.Count; i++)
                rank[readingOrder[i]] = i;

            var cites = new Dictionary<string, List<string>>(StringComparer.Ordinal);
            var citedBy = new Dictionary<string, List<string>>(StringComparer.Ordinal);

            foreach (var pair in textByTreeId)
            {
                var self = ToCanonical(pair.Key);
                var list = ExtractCitations(pair.Value, knownCanonical)
                    .Where(token => !string.Equals(token, self, StringComparison.Ordinal))
                    .Distinct(StringComparer.Ordinal)
                    .OrderBy(token => rank.TryGetValue(token, out var place) ? place : int.MaxValue)
                    .ToList();
                if (list.Count == 0) continue;

                cites[pair.Key] = list;
                foreach (var target in list)
                {
                    if (!canonicalToTree.TryGetValue(target, out var targetTree)) continue;
                    if (!citedBy.TryGetValue(targetTree, out var citers))
                    {
                        citers = new List<string>();
                        citedBy[targetTree] = citers;
                    }
                    if (!citers.Contains(self, StringComparer.Ordinal))
                        citers.Add(self);
                }
            }

            foreach (var citers in citedBy.Values)
            {
                citers.Sort((a, b) =>
                    (rank.TryGetValue(a, out var aRank) ? aRank : int.MaxValue)
                    .CompareTo(rank.TryGetValue(b, out var bRank) ? bRank : int.MaxValue));
            }

            return new TractatusCitationGraph(cites, citedBy);
        }

        public static string LinkifyPropositionNumbers(string? text, IReadOnlySet<string> knownCanonical)
        {
            if (string.IsNullOrEmpty(text) || knownCanonical.Count == 0) return text ?? "";

            return TransformVisible(text, segment => DecimalToken.Replace(segment, match =>
            {
                var token = match.Value;
                if (!knownCanonical.Contains(token)) return token;
                return $"<a class=\"tractatus-ref\" data-canonical=\"{token}\" href=\"#p{token}\">{token}</a>";
            }));
        }

        public static TractatusPreparedBody PrepareCommentaryBody(
            string markdown,
            IReadOnlyDictionary<string, TractatusBibliographyEntry> works)
        {
            var citations = new List<TractatusCitation>();
            var refs = new List<string>();

            var withCites = WorkCite.Replace(markdown, match =>
            {
                var workId = match.Groups[1].Value;
                var locator = match.Groups[2].Success ? match.Groups[2].Value.Trim() : "";
                works.TryGetValue(workId, out var work);
                var label = CitationLabel(workId, locator, work);
                citations.Add(new TractatusCitation { WorkId = workId, Locator = locator, Label = label });
                return $"<span class=\"tractatus-cite\" data-work=\"{WebUtility.HtmlEncode(workId)}\" data-locator=\"{WebUtility.HtmlEncode(locator)}\">{WebUtility.HtmlEncode(label)}</span>";
            });

            var withRefs = PropositionRef.Replace(withCites, match =>
            {
                var canonical = match.Groups[1].Value.Trim();
                refs.Add(canonical);
                var encoded = WebUtility.HtmlEncode(canonical);
                return $"<a class=\"tractatus-ref\" data-canonical=\"{encoded}\" href=\"#p{encoded}\">{encoded}</a>";
            });

            return new TractatusPreparedBody(withRefs, citations, refs);
        }

        public static string CitationLabel(string workId, string locator, TractatusBibliographyEntry? work)
        {
            string name;
            if (work == null || string.IsNullOrWhiteSpace(work.Author))
            {
                name = workId;
            }
            else
            {
                var head = work.Author.Split(',')[0].Trim();
                var bits = head.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                name = bits.Length == 0 ? workId : bits[^1];
                if (!string.IsNullOrWhiteSpace(work.Year))
                    name += " " + work.Year.Trim();
            }

            if (!string.IsNullOrWhiteSpace(locator))
                name += ", p. " + locator.Trim();
            return name;
        }

        public static IReadOnlyList<TractatusCommentaryDraft> ParseEntries(string? markdown)
        {
            var entries = new List<TractatusCommentaryDraft>();
            if (string.IsNullOrEmpty(markdown)) return entries;

            var lines = markdown.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            string? heading = null;
            var body = new StringBuilder();

            void Flush()
            {
                if (heading == null) return;
                if (TryParseScope(heading, out var scope))
                {
                    var text = body.ToString().Trim();
                    if (text.Length > 0)
                        entries.Add(new TractatusCommentaryDraft(scope, text));
                }
                heading = null;
                body.Clear();
            }

            foreach (var line in lines)
            {
                if (line.StartsWith("## ", StringComparison.Ordinal))
                {
                    Flush();
                    heading = line[3..].Trim();
                    continue;
                }
                if (heading != null)
                {
                    body.Append(line);
                    body.Append('\n');
                }
            }
            Flush();
            return entries;
        }

        public static string ForJsonScript(string? json)
        {
            if (string.IsNullOrEmpty(json)) return "null";
            return json.Replace("<", "\\u003c", StringComparison.Ordinal)
                .Replace("\u2028", "\\u2028", StringComparison.Ordinal)
                .Replace("\u2029", "\\u2029", StringComparison.Ordinal);
        }

        private static bool IsCanonical(string value) => CanonicalToken.IsMatch(value);

        private static int IndexOfOrdinal(IReadOnlyList<string> items, string value)
        {
            for (var i = 0; i < items.Count; i++)
            {
                if (string.Equals(items[i], value, StringComparison.Ordinal))
                    return i;
            }
            return -1;
        }

        private static IEnumerable<string> VisibleSegments(string text)
        {
            var sb = new StringBuilder();
            var i = 0;
            while (i < text.Length)
            {
                if (StartsWith(text, i, "[math]"))
                {
                    if (sb.Length > 0)
                    {
                        yield return sb.ToString();
                        sb.Clear();
                    }
                    var end = text.IndexOf("[/math]", i, StringComparison.Ordinal);
                    i = end < 0 ? text.Length : end + "[/math]".Length;
                    continue;
                }

                if (text[i] == '<')
                {
                    if (sb.Length > 0)
                    {
                        yield return sb.ToString();
                        sb.Clear();
                    }
                    var close = text.IndexOf('>', i);
                    if (close < 0) yield break;
                    var tag = text.Substring(i, close - i + 1);
                    i = close + 1;
                    if (!tag.StartsWith("</", StringComparison.Ordinal) && !tag.EndsWith("/>", StringComparison.Ordinal))
                    {
                        var skip = SkippedElement(tag);
                        if (skip != null)
                        {
                            var endMarker = "</" + skip;
                            var end = text.IndexOf(endMarker, i, StringComparison.OrdinalIgnoreCase);
                            if (end < 0) yield break;
                            var endClose = text.IndexOf('>', end);
                            i = endClose < 0 ? text.Length : endClose + 1;
                        }
                    }
                    continue;
                }

                sb.Append(text[i]);
                i++;
            }

            if (sb.Length > 0) yield return sb.ToString();
        }

        private static string TransformVisible(string text, Func<string, string> transform)
        {
            var sb = new StringBuilder();
            var i = 0;
            var visible = new StringBuilder();

            void FlushVisible()
            {
                if (visible.Length == 0) return;
                sb.Append(transform(visible.ToString()));
                visible.Clear();
            }

            while (i < text.Length)
            {
                if (StartsWith(text, i, "[math]"))
                {
                    FlushVisible();
                    var end = text.IndexOf("[/math]", i, StringComparison.Ordinal);
                    var stop = end < 0 ? text.Length : end + "[/math]".Length;
                    sb.Append(text, i, stop - i);
                    i = stop;
                    continue;
                }

                if (text[i] == '<')
                {
                    FlushVisible();
                    var close = text.IndexOf('>', i);
                    if (close < 0)
                    {
                        sb.Append(text, i, text.Length - i);
                        return sb.ToString();
                    }
                    var tag = text.Substring(i, close - i + 1);
                    sb.Append(tag);
                    i = close + 1;
                    if (!tag.StartsWith("</", StringComparison.Ordinal) && !tag.EndsWith("/>", StringComparison.Ordinal))
                    {
                        var skip = SkippedElement(tag);
                        if (skip != null)
                        {
                            var endMarker = "</" + skip;
                            var end = text.IndexOf(endMarker, i, StringComparison.OrdinalIgnoreCase);
                            if (end < 0)
                            {
                                sb.Append(text, i, text.Length - i);
                                return sb.ToString();
                            }
                            var endClose = text.IndexOf('>', end);
                            var stop = endClose < 0 ? text.Length : endClose + 1;
                            sb.Append(text, i, stop - i);
                            i = stop;
                        }
                    }
                    continue;
                }

                visible.Append(text[i]);
                i++;
            }

            FlushVisible();
            return sb.ToString();
        }

        private static string? SkippedElement(string tag)
        {
            var inner = tag.Trim('<', '>', ' ', '\t', '\r', '\n');
            var name = inner.Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
            if (name == null) return null;
            if (name.Equals("svg", StringComparison.OrdinalIgnoreCase)
                || name.Equals("script", StringComparison.OrdinalIgnoreCase)
                || name.Equals("style", StringComparison.OrdinalIgnoreCase))
                return name;
            return null;
        }

        private static bool StartsWith(string text, int index, string value)
            => index + value.Length <= text.Length
                && string.CompareOrdinal(text, index, value, 0, value.Length) == 0;
    }

    public sealed record TractatusCitationGraph(
        Dictionary<string, List<string>> Cites,
        Dictionary<string, List<string>> CitedBy);

    public sealed record TractatusPreparedBody(
        string Markdown,
        List<TractatusCitation> Citations,
        List<string> PropositionRefs);

    public sealed record TractatusCommentaryDraft(TractatusScope Scope, string Markdown);

    public sealed class TractatusBibliographyEntry
    {
        public string Id { get; set; } = "";
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public string Year { get; set; } = "";
    }

    public sealed class TractatusCitation
    {
        public string WorkId { get; set; } = "";
        public string Locator { get; set; } = "";
        public string Label { get; set; } = "";
    }

    public sealed class TractatusTrackEntry
    {
        public string ScopeLabel { get; set; } = "";
        public string? Title { get; set; }
        public List<string> TreeIds { get; set; } = new();
        public string Html { get; set; } = "";
        public List<TractatusCitation> Citations { get; set; } = new();
    }

    public sealed class TractatusTrack
    {
        public string Id { get; set; } = "";
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public List<TractatusTrackEntry> Entries { get; set; } = new();
    }

    public sealed class TractatusEditionLink
    {
        public string Id { get; set; } = "";
        public string Label { get; set; } = "";
        public string NumberedUrl { get; set; } = "";
        public string PrefaceUrl { get; set; } = "";
    }

    public sealed class TractatusCommentaryPayload
    {
        public List<TractatusTrack> Tracks { get; set; } = new();
        public List<TractatusBibliographyEntry> Bibliography { get; set; } = new();
        public List<TractatusEditionLink> Editions { get; set; } = new();
        public Dictionary<string, List<string>> Cites { get; set; } = new();
        public Dictionary<string, List<string>> CitedBy { get; set; } = new();
    }
}
