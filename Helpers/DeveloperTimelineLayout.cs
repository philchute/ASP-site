using System.Globalization;
using ASP_site.Models;

namespace ASP_site.Helpers
{
    public static class DeveloperTimelineLayout
    {
        public const double PixelsPerYear = 36;
        public const double LaneHeight = 28;
        public const double AxisHeight = 32;
        public const double DotRadius = 3.5;
        const double PadLeft = 28;
        const double PadRight = 48;
        const double CurveLead = 27;

        public static Chart Build(IReadOnlyList<Developer> roots, int todayYear)
        {
            var chart = new Chart();
            if (roots.Count == 0)
            {
                chart.YearMin = todayYear;
                chart.YearMax = todayYear;
                return chart;
            }

            var axisFloor = EarliestStudioYear(roots, todayYear);
            var eligibility = new Dictionary<string, bool>(StringComparer.Ordinal);
            var stack = new HashSet<string>(StringComparer.Ordinal);
            foreach (var root in roots)
                IsEligible(root, eligibility, stack, axisFloor);

            var seen = new HashSet<string>(StringComparer.Ordinal);
            var undated = new List<Developer>();
            var mergers = new List<Family>();
            var independentLanes = new List<Lane>();

            foreach (var root in roots)
            {
                CollectUndated(root, eligibility, seen, undated);
                var family = BuildFamily(root, eligibility, todayYear, axisFloor);
                if (family == null)
                    continue;
                if (family.IsMerger)
                    mergers.Add(family);
                else
                    independentLanes.AddRange(family.Lanes);
            }

            chart.Blocks.AddRange(mergers);
            if (independentLanes.Count > 0)
            {
                chart.Blocks.Add(new Family
                {
                    Name = "Independent",
                    IsMerger = false,
                    Lanes = independentLanes,
                    EarliestYear = independentLanes.Min(lane => lane.StartYear),
                    MergeYear = independentLanes.Min(lane => lane.StartYear)
                });
            }

            chart.Undated = undated
                .OrderBy(developer => developer.Name, StringComparer.OrdinalIgnoreCase)
                .ThenBy(developer => developer.DeveloperID, StringComparer.Ordinal)
                .ToList();
            chart.TodayYear = todayYear;
            chart.Publish(chart.Blocks, byName: false);
            return chart;
        }

        public static double StrokeForWeight(int weight)
        {
            if (weight < 1)
                weight = 1;
            var extra = Math.Min(6d, (weight - 1) * 1.25d);
            return 1.75d + extra;
        }

        static int EarliestStudioYear(IReadOnlyList<Developer> roots, int todayYear)
        {
            var years = new List<int>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            void Walk(Developer developer)
            {
                if (!seen.Add(developer.DeveloperID))
                    return;
                if (developer.Year is int year)
                    years.Add(year);
                if (developer.AcquiredYear is int acquired)
                    years.Add(acquired);
                foreach (var child in developer.Children)
                    Walk(child);
            }

            foreach (var root in roots)
                Walk(root);
            return years.Count == 0 ? todayYear : years.Min();
        }

        static bool IsEligible(Developer developer, Dictionary<string, bool> memo, HashSet<string> stack, int axisFloor)
        {
            if (memo.TryGetValue(developer.DeveloperID, out var known))
                return known;
            if (!stack.Add(developer.DeveloperID))
                return false;

            var self = developer.Year != null
                || developer.AcquiredYear != null
                || DatedGames(developer, axisFloor).Count > 0;
            var childEligible = false;
            foreach (var child in developer.Children)
            {
                if (IsEligible(child, memo, stack, axisFloor))
                    childEligible = true;
            }

            var eligible = self || childEligible;

            stack.Remove(developer.DeveloperID);
            memo[developer.DeveloperID] = eligible;
            return eligible;
        }

        static void CollectUndated(
            Developer developer,
            Dictionary<string, bool> eligibility,
            HashSet<string> seen,
            List<Developer> undated)
        {
            if (!seen.Add(developer.DeveloperID))
                return;
            if (!eligibility.TryGetValue(developer.DeveloperID, out var eligible) || !eligible)
                undated.Add(developer);
            foreach (var child in developer.Children)
                CollectUndated(child, eligibility, seen, undated);
        }

        static Family? BuildFamily(Developer root, Dictionary<string, bool> eligibility, int todayYear, int axisFloor)
        {
            if (!eligibility.TryGetValue(root.DeveloperID, out var rootEligible) || !rootEligible)
                return null;

            var lanes = new List<Lane>();
            var laneById = new Dictionary<string, Lane>(StringComparer.Ordinal);
            var curves = new List<Curve>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            AssignLanes(root, eligibility, seen, lanes, laneById);

            seen.Clear();
            Measure(root, eligibility, seen, laneById, curves, todayYear, axisFloor);
            if (lanes.Count == 0)
                return null;

            var family = new Family
            {
                DeveloperId = root.DeveloperID,
                Name = root.Name,
                IsMerger = curves.Count > 0 || lanes.Count > 1,
                Lanes = lanes,
                Curves = curves,
                EarliestYear = lanes.Min(lane => lane.StartYear)
            };
            family.Height = AxisHeight + lanes.Count * LaneHeight;
            family.MergeYear = curves.Count > 0 ? curves.Min(curve => curve.Year) : family.EarliestYear;
            PlaceAllDots(laneById);
            return family;
        }

        static void AssignLanes(
            Developer developer,
            Dictionary<string, bool> eligibility,
            HashSet<string> seen,
            List<Lane> lanes,
            Dictionary<string, Lane> laneById)
        {
            if (!eligibility.TryGetValue(developer.DeveloperID, out var eligible) || !eligible)
                return;
            if (!seen.Add(developer.DeveloperID))
                return;

            var children = EligibleChildren(developer, eligibility);
            var above = new List<Developer>();
            var below = new List<Developer>();
            for (var i = 0; i < children.Count; i++)
            {
                if (i % 2 == 0)
                    below.Add(children[i]);
                else
                    above.Add(children[i]);
            }

            for (var i = above.Count - 1; i >= 0; i--)
                AssignSubtree(above[i], parentIsAbove: false, eligibility, seen, lanes, laneById);

            PlaceLane(developer, lanes, laneById);

            foreach (var child in below)
                AssignSubtree(child, parentIsAbove: true, eligibility, seen, lanes, laneById);
        }

        static void AssignSubtree(
            Developer developer,
            bool parentIsAbove,
            Dictionary<string, bool> eligibility,
            HashSet<string> seen,
            List<Lane> lanes,
            Dictionary<string, Lane> laneById)
        {
            if (!eligibility.TryGetValue(developer.DeveloperID, out var eligible) || !eligible)
                return;
            if (!seen.Add(developer.DeveloperID))
                return;

            var children = EligibleChildren(developer, eligibility);
            if (parentIsAbove)
            {
                PlaceLane(developer, lanes, laneById);
                foreach (var child in children)
                    AssignSubtree(child, parentIsAbove: true, eligibility, seen, lanes, laneById);
                return;
            }

            for (var i = children.Count - 1; i >= 0; i--)
                AssignSubtree(children[i], parentIsAbove: false, eligibility, seen, lanes, laneById);
            PlaceLane(developer, lanes, laneById);
        }

        static void PlaceLane(Developer developer, List<Lane> lanes, Dictionary<string, Lane> laneById)
        {
            var lane = new Lane
            {
                DeveloperId = developer.DeveloperID,
                Name = developer.Name
            };
            lane.AcquiredYear = developer.AcquiredYear;
            lane.ParentId = string.IsNullOrEmpty(developer.AcquiredByID) ? null : developer.AcquiredByID;
            lane.Place(lanes.Count);
            lanes.Add(lane);
            laneById[developer.DeveloperID] = lane;
        }

        static List<Developer> EligibleChildren(Developer developer, Dictionary<string, bool> eligibility)
        {
            return developer.Children
                .Where(child => eligibility.TryGetValue(child.DeveloperID, out var eligible) && eligible)
                .OrderBy(child => child.AcquiredYear ?? int.MaxValue)
                .ThenBy(child => child.Name, StringComparer.OrdinalIgnoreCase)
                .ThenBy(child => child.DeveloperID, StringComparer.Ordinal)
                .ToList();
        }

        static void Measure(
            Developer developer,
            Dictionary<string, bool> eligibility,
            HashSet<string> seen,
            Dictionary<string, Lane> laneById,
            List<Curve> curves,
            int todayYear,
            int axisFloor)
        {
            if (!eligibility.TryGetValue(developer.DeveloperID, out var eligible) || !eligible)
                return;
            if (!seen.Add(developer.DeveloperID))
                return;

            foreach (var child in developer.Children)
                Measure(child, eligibility, seen, laneById, curves, todayYear, axisFloor);

            if (!laneById.TryGetValue(developer.DeveloperID, out var lane))
                return;

            var games = DatedGames(developer, axisFloor);
            lane.PendingGames = games;
            var startCandidates = new List<int>();
            if (developer.Year is int founded)
                startCandidates.Add(founded);
            else if (games.Count > 0)
                startCandidates.Add(games.Min(game => game.Year!.Value));
            else if (developer.AcquiredYear is int acquired)
                startCandidates.Add(acquired);
            if (developer.AcquiredYear is int ownAcquisition)
                startCandidates.Add(ownAcquisition);

            var directJoins = new List<(int Year, int Weight, Lane Child)>();
            foreach (var child in developer.Children)
            {
                if (child.AcquiredYear is not int year)
                    continue;
                if (!laneById.TryGetValue(child.DeveloperID, out var childLane))
                    continue;
                directJoins.Add((year, Math.Max(1, childLane.FinalWeight), childLane));
            }

            var localJoins = new List<(int Year, int Weight, Lane Child)>();
            foreach (var join in directJoins)
            {
                var host = HostLane(laneById, lane, join.Year);
                curves.Add(new Curve
                {
                    ChildId = join.Child.DeveloperId,
                    ParentId = host.DeveloperId,
                    Year = join.Year,
                    StrokeWidth = StrokeAt(join.Child, join.Year)
                });
                if (host.DeveloperId == lane.DeveloperId)
                    localJoins.Add(join);
                else
                    host.Incoming.Add(join);
            }

            localJoins.AddRange(lane.Incoming);
            foreach (var join in localJoins)
                startCandidates.Add(join.Year);

            if (startCandidates.Count == 0)
                startCandidates.Add(todayYear);

            var start = startCandidates.Min();
            int end;
            if (developer.AcquiredYear is int acquiredEnd)
                end = Math.Max(start, acquiredEnd);
            else
            {
                end = Math.Max(todayYear, start);
                foreach (var game in games)
                    end = Math.Max(end, game.Year!.Value);
            }

            localJoins.Sort((a, b) => a.Year.CompareTo(b.Year));
            if (developer.AcquiredYear == null && localJoins.Count > 0 && localJoins[^1].Year >= end)
                end = localJoins[^1].Year + 1;

            var weight = 1;
            var cursor = start;
            foreach (var join in localJoins)
            {
                if (join.Year < start)
                    continue;
                if (join.Year <= cursor)
                {
                    weight += join.Weight;
                    continue;
                }

                if (join.Year > cursor)
                {
                    lane.Spans.Add(MakeSpan(cursor, join.Year, weight, lane.Y));
                    cursor = join.Year;
                }

                weight += join.Weight;
            }

            if (cursor < end || lane.Spans.Count == 0)
                lane.Spans.Add(MakeSpan(cursor, Math.Max(end, cursor), weight, lane.Y));

            lane.StartYear = start;
            lane.EndYear = Math.Max(end, cursor);
            lane.FinalWeight = weight;
        }

        static Lane HostLane(Dictionary<string, Lane> laneById, Lane lane, int year)
        {
            var current = lane;
            for (var guard = 0; guard < 16; guard++)
            {
                if (current.AcquiredYear is not int acquired || acquired > year)
                    return current;
                if (string.IsNullOrEmpty(current.ParentId) || !laneById.TryGetValue(current.ParentId, out var parent))
                    return current;
                current = parent;
            }

            return current;
        }

        static void PlaceAllDots(Dictionary<string, Lane> laneById)
        {
            var byHost = new Dictionary<string, List<(Game Game, string StudioId, string StudioName)>>(StringComparer.Ordinal);
            foreach (var lane in laneById.Values)
            {
                foreach (var game in lane.PendingGames)
                {
                    var host = HostLane(laneById, lane, game.Year!.Value);
                    if (!byHost.TryGetValue(host.DeveloperId, out var list))
                    {
                        list = new List<(Game, string, string)>();
                        byHost[host.DeveloperId] = list;
                    }

                    list.Add((game, lane.DeveloperId, lane.Name));
                }
            }

            foreach (var (hostId, sources) in byHost)
            {
                if (laneById.TryGetValue(hostId, out var host))
                    AddDots(host, sources);
            }
        }

        static void AddDots(Lane host, List<(Game Game, string StudioId, string StudioName)> sources)
        {
            foreach (var group in sources.GroupBy(source => source.Game.Year!.Value).OrderBy(group => group.Key))
            {
                var sameYear = group
                    .OrderBy(source => source.Game.Name, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(source => source.Game.GameID, StringComparer.Ordinal)
                    .ToList();
                var count = sameYear.Count;
                var ySpan = count == 1 ? 0 : Math.Min(14d, (count - 1) * 8d);
                var xSpan = count <= 2 ? 0 : Math.Min(16d, (count - 1) * 4d);
                for (var i = 0; i < count; i++)
                {
                    var t = count == 1 ? 0 : i / (double)(count - 1);
                    var source = sameYear[i];
                    var hosted = !string.Equals(source.StudioId, host.DeveloperId, StringComparison.Ordinal);
                    host.Dots.Add(new Dot
                    {
                        GameId = source.Game.GameID,
                        Name = source.Game.Name,
                        Year = source.Game.Year!.Value,
                        StudioName = hosted ? source.StudioName : null,
                        OffsetX = count <= 2 ? 0 : -xSpan / 2 + t * xSpan,
                        OffsetY = count == 1 ? 0 : -ySpan / 2 + t * ySpan
                    });
                }
            }
        }

        static Span MakeSpan(int fromYear, int toYear, int weight, double y)
        {
            return new Span
            {
                FromYear = fromYear,
                ToYear = toYear,
                Weight = weight,
                StrokeWidth = StrokeForWeight(weight),
                Y = y
            };
        }

        static double StrokeAt(Lane lane, int year)
        {
            var span = lane.Spans.LastOrDefault(item => item.FromYear <= year);
            return span?.StrokeWidth ?? StrokeForWeight(1);
        }

        static List<Game> DatedGames(Developer developer, int axisFloor)
        {
            return developer.Games.Where(game => game.Year != null && game.Year.Value >= axisFloor).ToList();
        }

        static void SortLanes(List<Lane> lanes, bool byName)
        {
            lanes.Sort((a, b) =>
            {
                if (!byName)
                {
                    var year = a.StartYear.CompareTo(b.StartYear);
                    if (year != 0)
                        return year;
                }

                var name = string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
                return name != 0 ? name : string.Compare(a.DeveloperId, b.DeveloperId, StringComparison.Ordinal);
            });
        }

        static void AssignCoordinates(Chart chart, int todayYear)
        {
            var lanes = chart.Families.SelectMany(family => family.Lanes).ToList();
            if (lanes.Count == 0)
            {
                chart.YearMin = todayYear;
                chart.YearMax = todayYear;
                chart.Width = PadLeft + PadRight;
                return;
            }

            chart.YearMin = lanes.Min(lane => lane.StartYear);
            chart.YearMax = lanes.Max(lane => lane.EndYear);
            if (chart.YearMax < chart.YearMin)
                chart.YearMax = chart.YearMin;

            chart.Width = PadLeft + Math.Max(1, chart.YearMax - chart.YearMin) * PixelsPerYear + PadRight;
            chart.Ticks = BuildTicks(chart.YearMin, chart.YearMax);

            foreach (var family in chart.Families)
            {
                var laneById = family.Lanes.ToDictionary(lane => lane.DeveloperId, StringComparer.Ordinal);
                foreach (var lane in family.Lanes)
                {
                    foreach (var span in lane.Spans)
                    {
                        span.X1 = X(chart, span.FromYear);
                        span.X2 = X(chart, span.ToYear);
                        if (span.X2 < span.X1 + 8)
                            span.X2 = span.X1 + 8;
                        span.Y = lane.Y;
                    }

                    foreach (var dot in lane.Dots)
                    {
                        dot.X = X(chart, dot.Year) + dot.OffsetX;
                        dot.Y = lane.Y + dot.OffsetY;
                    }
                }

                foreach (var curve in family.Curves)
                {
                    if (!laneById.TryGetValue(curve.ChildId, out var child) || !laneById.TryGetValue(curve.ParentId, out var parent))
                        continue;

                    var x1 = X(chart, curve.Year);
                    var x2 = x1 + CurveLead;
                    var y1 = child.Y;
                    var y2 = parent.Y;
                    var dx = CurveLead * 0.55;
                    curve.Path = string.Create(
                        CultureInfo.InvariantCulture,
                        $"M {x1:0.##} {y1:0.##} C {x1 + dx:0.##} {y1:0.##}, {x2 - dx:0.##} {y2:0.##}, {x2:0.##} {y2:0.##}");

                    if (parent.Spans.Count > 0 && x2 > parent.Spans[^1].X2)
                        parent.Spans[^1].X2 = x2;
                }
            }
        }

        static List<Tick> BuildTicks(int yearMin, int yearMax)
        {
            var ticks = new List<Tick>();
            var first = ((yearMin + 4) / 5) * 5;
            if (first < yearMin)
                first += 5;
            for (var year = first; year <= yearMax; year += 5)
            {
                ticks.Add(new Tick
                {
                    Year = year,
                    X = PadLeft + (year - yearMin) * PixelsPerYear
                });
            }

            return ticks;
        }

        static double X(Chart chart, int year) => PadLeft + (year - chart.YearMin) * PixelsPerYear;

        public sealed class Chart
        {
            public int YearMin { get; set; }
            public int YearMax { get; set; }
            public int TodayYear { get; set; }
            public double Width { get; set; }
            public List<Family> Blocks { get; set; } = new();
            public List<Family> Families { get; set; } = new();
            public List<Developer> Undated { get; set; } = new();
            public List<Tick> Ticks { get; set; } = new();

            public void Prepare(string? sortField, string? search)
            {
                var byName = string.Equals(sortField, "Name", StringComparison.OrdinalIgnoreCase);
                foreach (var block in Blocks)
                {
                    foreach (var lane in block.Lanes)
                        lane.IsMatch = true;
                }

                var blocks = Blocks.ToList();
                if (!string.IsNullOrEmpty(search))
                {
                    foreach (var block in blocks)
                    {
                        foreach (var lane in block.Lanes)
                            lane.IsMatch = lane.Name.Contains(search, StringComparison.OrdinalIgnoreCase);
                    }

                    blocks.RemoveAll(block => block.Lanes.All(lane => !lane.IsMatch));
                    Undated.RemoveAll(developer => !developer.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
                }

                Publish(blocks, byName);
            }

            public void Publish(List<Family> blocks, bool byName)
            {
                var mergerBlocks = blocks.Where(block => block.IsMerger).ToList();
                var lanes = new List<Lane>();
                var curves = new List<Curve>();
                if (byName)
                {
                    lanes.AddRange(blocks.SelectMany(block => block.Lanes));
                    curves.AddRange(blocks.SelectMany(block => block.Curves));
                    SortLanes(lanes, byName: true);
                }
                else
                {
                    var independents = blocks.Where(block => !block.IsMerger).ToList();
                    mergerBlocks.Sort((a, b) =>
                    {
                        var year = a.MergeYear.CompareTo(b.MergeYear);
                        return year != 0
                            ? year
                            : string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
                    });

                    foreach (var block in mergerBlocks)
                    {
                        lanes.AddRange(block.Lanes);
                        curves.AddRange(block.Curves);
                    }

                    foreach (var block in independents)
                    {
                        var ordered = block.Lanes.ToList();
                        SortLanes(ordered, byName: false);
                        lanes.AddRange(ordered);
                        curves.AddRange(block.Curves);
                    }
                }

                for (var i = 0; i < lanes.Count; i++)
                    lanes[i].Place(i);

                Families = lanes.Count == 0
                    ? new List<Family>()
                    : new List<Family>
                    {
                        new Family
                        {
                            Name = "Developers",
                            IsMerger = mergerBlocks.Count > 0,
                            Lanes = lanes,
                            Curves = curves,
                            EarliestYear = lanes.Min(lane => lane.StartYear),
                            MergeYear = mergerBlocks.Count == 0 ? lanes.Min(lane => lane.StartYear) : mergerBlocks.Min(block => block.MergeYear),
                            Height = AxisHeight + lanes.Count * LaneHeight
                        }
                    };
                AssignCoordinates(this, TodayYear);
            }
        }

        public sealed class Family
        {
            public string? DeveloperId { get; init; }
            public required string Name { get; init; }
            public bool IsMerger { get; init; }
            public int EarliestYear { get; set; }
            public int MergeYear { get; set; }
            public double Height { get; set; }
            public List<Lane> Lanes { get; set; } = new();
            public List<Curve> Curves { get; set; } = new();
        }

        public sealed class Lane
        {
            public required string DeveloperId { get; init; }
            public required string Name { get; init; }
            public int LaneIndex { get; private set; }
            public int? AcquiredYear { get; set; }
            public string? ParentId { get; set; }
            public int StartYear { get; set; }
            public int EndYear { get; set; }
            public double Y { get; private set; }
            public int FinalWeight { get; set; } = 1;
            public bool IsMatch { get; set; } = true;
            public List<Game> PendingGames { get; set; } = new();
            public List<(int Year, int Weight, Lane Child)> Incoming { get; } = new();
            public List<Span> Spans { get; } = new();
            public List<Dot> Dots { get; } = new();

            public void Place(int index)
            {
                LaneIndex = index;
                Y = AxisHeight + index * LaneHeight + LaneHeight / 2d;
                foreach (var span in Spans)
                    span.Y = Y;
            }
        }

        public sealed class Span
        {
            public int FromYear { get; init; }
            public int ToYear { get; init; }
            public int Weight { get; init; }
            public double StrokeWidth { get; init; }
            public double X1 { get; set; }
            public double X2 { get; set; }
            public double Y { get; set; }
        }

        public sealed class Curve
        {
            public required string ChildId { get; init; }
            public required string ParentId { get; init; }
            public int Year { get; init; }
            public double StrokeWidth { get; init; }
            public string Path { get; set; } = "";
        }

        public sealed class Dot
        {
            public required string GameId { get; init; }
            public required string Name { get; init; }
            public int Year { get; init; }
            public string? StudioName { get; init; }
            public double OffsetX { get; init; }
            public double OffsetY { get; init; }
            public double X { get; set; }
            public double Y { get; set; }
        }

        public sealed class Tick
        {
            public int Year { get; init; }
            public double X { get; init; }
        }
    }
}
