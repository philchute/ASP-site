using ASP_site.Helpers;
using ASP_site.Models;

namespace ASP_site.Tests
{
    public class DeveloperTimelineLayoutTests
    {
        [Fact]
        public void ArkaneLineEndsAtTheMerge_AndLaterGamesMoveUpTheChain()
        {
            var arkane = new Developer
            {
                DeveloperID = "arkane-studios",
                Name = "Arkane Studios",
                Year = 1999,
                AcquiredByID = "zenimax-media",
                AcquiredYear = 2010,
                Games = new List<Game>
                {
                    new Game
                    {
                        GameID = "arx",
                        Name = "Arx Fatalis",
                        Year = 2002,
                        DeveloperID = "arkane-studios"
                    },
                    new Game
                    {
                        GameID = "dishonored",
                        Name = "Dishonored",
                        Year = 2012,
                        DeveloperID = "arkane-studios"
                    },
                    new Game
                    {
                        GameID = "deathloop",
                        Name = "Deathloop",
                        Year = 2022,
                        DeveloperID = "arkane-studios"
                    }
                }
            };
            var zenimax = new Developer
            {
                DeveloperID = "zenimax-media",
                Name = "ZeniMax Media",
                Year = 1999,
                AcquiredByID = "microsoft",
                AcquiredYear = 2021,
                Children = new List<Developer> { arkane }
            };
            var microsoft = new Developer
            {
                DeveloperID = "microsoft",
                Name = "Microsoft",
                Year = 1975,
                Children = new List<Developer> { zenimax }
            };

            var chart = DeveloperTimelineLayout.Build(new[] { microsoft }, 2026);
            var family = Assert.Single(chart.Families);
            var arkaneLane = family.Lanes.Single(lane => lane.DeveloperId == "arkane-studios");
            var zenimaxLane = family.Lanes.Single(lane => lane.DeveloperId == "zenimax-media");
            var microsoftLane = family.Lanes.Single(lane => lane.DeveloperId == "microsoft");

            Assert.Equal(2010, arkaneLane.EndYear);
            Assert.Equal(2021, zenimaxLane.EndYear);
            Assert.DoesNotContain(arkaneLane.Spans, span => span.ToYear > 2010);

            var beforeMerge = Assert.Single(arkaneLane.Dots);
            Assert.Equal("arx", beforeMerge.GameId);
            Assert.Null(beforeMerge.StudioName);

            var duringZenimax = Assert.Single(zenimaxLane.Dots);
            Assert.Equal("dishonored", duringZenimax.GameId);
            Assert.Equal("Arkane Studios", duringZenimax.StudioName);
            Assert.Equal(zenimaxLane.Y, duringZenimax.Y);

            var afterMicrosoft = Assert.Single(microsoftLane.Dots);
            Assert.Equal("deathloop", afterMicrosoft.GameId);
            Assert.Equal("Arkane Studios", afterMicrosoft.StudioName);
            Assert.Equal(microsoftLane.Y, afterMicrosoft.Y);

            var curve = family.Curves.Single(item => item.ChildId == "arkane-studios");
            Assert.Equal("zenimax-media", curve.ParentId);
            Assert.Equal(2010, curve.Year);
            Assert.False(string.IsNullOrWhiteSpace(curve.Path));

            Assert.True(zenimaxLane.FinalWeight > 1);
            var before = microsoftLane.Spans.Single(span => span.FromYear <= 2020 && span.ToYear > 2020);
            var after = microsoftLane.Spans.Single(span => span.FromYear <= 2023 && span.ToYear > 2023);
            Assert.True(after.StrokeWidth > before.StrokeWidth);
            Assert.Equal(before.Weight + zenimaxLane.FinalWeight, after.Weight);
        }

        [Fact]
        public void SeparateCompanies_ShareOneChart_OrderedByMergeYear()
        {
            var earlyStudio = new Developer
            {
                DeveloperID = "early-studio",
                Name = "Early Studio",
                Year = 1980,
                AcquiredByID = "early-buyer",
                AcquiredYear = 1990
            };
            var earlyBuyer = new Developer
            {
                DeveloperID = "early-buyer",
                Name = "Early Buyer",
                Year = 1970,
                Children = new List<Developer> { earlyStudio }
            };
            var lateStudio = new Developer
            {
                DeveloperID = "late-studio",
                Name = "Late Studio",
                Year = 2000,
                AcquiredByID = "late-buyer",
                AcquiredYear = 2010
            };
            var lateBuyer = new Developer
            {
                DeveloperID = "late-buyer",
                Name = "Late Buyer",
                Year = 1995,
                Children = new List<Developer> { lateStudio }
            };

            var chart = DeveloperTimelineLayout.Build(new[] { lateBuyer, earlyBuyer }, 2026);
            var family = Assert.Single(chart.Families);
            var earlyIndex = family.Lanes.Single(lane => lane.DeveloperId == "early-buyer").LaneIndex;
            var lateIndex = family.Lanes.Single(lane => lane.DeveloperId == "late-buyer").LaneIndex;
            Assert.True(earlyIndex < lateIndex);
        }

        [Fact]
        public void AncientGameYear_DoesNotPullTheAxisBeforeStudioFounding()
        {
            var various = new Developer
            {
                DeveloperID = "various",
                Name = "Various",
                Games = new List<Game>
                {
                    new Game { GameID = "chess", Name = "Chess", Year = 600, DeveloperID = "various" }
                }
            };
            var nintendo = new Developer
            {
                DeveloperID = "nintendo",
                Name = "Nintendo",
                Year = 1889
            };

            var chart = DeveloperTimelineLayout.Build(new[] { various, nintendo }, 2026);

            Assert.Equal(1889, chart.YearMin);
            Assert.DoesNotContain(chart.Families.SelectMany(family => family.Lanes), lane => lane.DeveloperId == "various");
            Assert.Contains(chart.Undated, developer => developer.DeveloperID == "various");
        }

        [Fact]
        public void EarlierMerges_SitCloserToTheBuyer()
        {
            Developer Studio(string id, string name, int year) => new Developer
            {
                DeveloperID = id,
                Name = name,
                Year = year - 5,
                AcquiredByID = "buyer",
                AcquiredYear = year
            };

            var buyer = new Developer
            {
                DeveloperID = "buyer",
                Name = "Buyer",
                Year = 1970,
                Children = new List<Developer>
                {
                    Studio("late", "Late", 2010),
                    Studio("early", "Early", 1990),
                    Studio("middle", "Middle", 2000)
                }
            };

            var chart = DeveloperTimelineLayout.Build(new[] { buyer }, 2026);
            var lanes = chart.Families.Single().Lanes;
            var buyerIndex = lanes.Single(lane => lane.DeveloperId == "buyer").LaneIndex;
            var earlyDistance = Math.Abs(lanes.Single(lane => lane.DeveloperId == "early").LaneIndex - buyerIndex);
            var lateDistance = Math.Abs(lanes.Single(lane => lane.DeveloperId == "late").LaneIndex - buyerIndex);

            Assert.Equal(1, earlyDistance);
            Assert.True(lateDistance > earlyDistance);
        }

        [Fact]
        public void NameSort_IsAlphabetical_IncludingIndependents()
        {
            var child = new Developer
            {
                DeveloperID = "child",
                Name = "Child",
                Year = 2000,
                AcquiredByID = "zulu",
                AcquiredYear = 2010
            };
            var zulu = new Developer
            {
                DeveloperID = "zulu",
                Name = "Zulu",
                Year = 1990,
                Children = new List<Developer> { child }
            };
            var alpha = new Developer
            {
                DeveloperID = "alpha",
                Name = "Alpha",
                Year = 1980
            };

            var chart = DeveloperTimelineLayout.Build(new[] { zulu, alpha }, 2026);
            chart.Prepare("Name", null);

            var names = chart.Families.Single().Lanes.Select(lane => lane.Name).ToList();
            Assert.Equal(new[] { "Alpha", "Child", "Zulu" }, names);
        }
    }
}
