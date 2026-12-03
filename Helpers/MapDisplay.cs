using ASP_site.Models;

namespace ASP_site.Helpers
{
    public static class MapDisplay
    {
        public static string TypeLabel(MapType type)
        {
            return type switch
            {
                MapType.Defuse => "Defuse",
                MapType.Assassination => "Assassination",
                MapType.HostageRescue => "Hostage Rescue",
                MapType.CaptureTheFlag => "Capture the Flag",
                MapType.AttackVsDefend => "Attack vs Defend",
                MapType.OneFlag => "One Flag",
                MapType.ReverseCtf => "Reverse CTF",
                MapType.ControlPoint => "Control Point",
                MapType.Fun => "Fun",
                MapType.Uncategorized => "Uncategorized",
                _ => type.ToString()
            };
        }

        private static readonly HashSet<string> CounterStrikeGameIds = new(StringComparer.OrdinalIgnoreCase)
        {
            "cs16", "csx", "cscz", "css", "csgo", "cs2"
        };

        public static bool IsCounterStrikeGame(string? gameId)
        {
            return gameId != null && CounterStrikeGameIds.Contains(gameId);
        }

        public static bool IsCounterStrikeMap(Map map)
        {
            return map.GameInfo.Any(g => IsCounterStrikeGame(g.GameID));
        }

        public static string VersionTeamSize(MapGameInfo info)
        {
            var label = FormatTeamSizes(info.SuggestedTeamSizes);
            if (label.Length > 0)
            {
                return label;
            }

            return IsCounterStrikeGame(info.GameID) ? "5v5" : "";
        }

        public static bool HasVersionNotes(MapGameInfo info)
        {
            return !string.IsNullOrEmpty(info.Description) && info.Description.Contains(' ');
        }

        public static List<int> TeamSizes(Map map)
        {
            var sizes = map.GameInfo
                .SelectMany(g => g.SuggestedTeamSizes)
                .Where(size => size > 0)
                .Distinct()
                .OrderBy(size => size)
                .ToList();
            if (sizes.Count == 0 && IsCounterStrikeMap(map))
            {
                sizes.Add(5);
            }

            return sizes;
        }

        public static string TeamSizeLabel(Map map)
        {
            var labels = map.GameInfo
                .Select(g => FormatTeamSizes(g.SuggestedTeamSizes))
                .Where(label => label.Length > 0)
                .Distinct()
                .ToList();
            if (labels.Count > 0)
            {
                return string.Join("; ", labels);
            }

            return IsCounterStrikeMap(map) ? "5v5" : "";
        }

        public static string FormatTeamSizes(IEnumerable<int>? sizes)
        {
            if (sizes == null)
            {
                return "";
            }

            var sorted = sizes.Where(n => n > 0).Distinct().OrderBy(n => n).ToList();
            if (sorted.Count == 0)
            {
                return "";
            }

            var parts = new List<string>();
            var start = sorted[0];
            var previous = sorted[0];
            for (var i = 1; i <= sorted.Count; i++)
            {
                if (i < sorted.Count && sorted[i] == previous + 1)
                {
                    previous = sorted[i];
                    continue;
                }

                parts.Add(start == previous
                    ? $"{start}v{start}"
                    : $"{start}v{start} - {previous}v{previous}");

                if (i < sorted.Count)
                {
                    start = sorted[i];
                    previous = sorted[i];
                }
            }

            return string.Join(", ", parts);
        }

        public static MapType? InferCounterStrikeType(Map map)
        {
            foreach (var info in map.GameInfo)
            {
                var file = info.FileName;
                if (string.IsNullOrEmpty(file))
                {
                    continue;
                }

                if (file.StartsWith("de_", StringComparison.OrdinalIgnoreCase))
                {
                    return MapType.Defuse;
                }

                if (file.StartsWith("as_", StringComparison.OrdinalIgnoreCase))
                {
                    return MapType.Assassination;
                }

                if (file.StartsWith("cs_", StringComparison.OrdinalIgnoreCase))
                {
                    return MapType.HostageRescue;
                }
            }

            return null;
        }
    }
}
