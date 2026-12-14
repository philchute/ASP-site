using ASP_site.Data.Initializers;
using ASP_site.Models;
using ASP_site.Pages.Events;

namespace ASP_site.Tests
{
    public class EventPageTests
    {
        [Fact]
        public void LiveEvents_SortByEnd_AndUpcomingStayByStart()
        {
            var soon = View("Soon", IndexModel.EventTiming.Live,
                new DateOnly(2026, 12, 13), new TimeOnly(12, 0),
                new DateOnly(2026, 12, 13), new TimeOnly(15, 0));
            var openEnded = View("Open", IndexModel.EventTiming.Live,
                new DateOnly(2026, 12, 13), new TimeOnly(9, 0),
                new DateOnly(2026, 12, 13), null);
            var startedEarlier = View("Later", IndexModel.EventTiming.Live,
                new DateOnly(2026, 12, 1), new TimeOnly(10, 0),
                new DateOnly(2026, 12, 20), new TimeOnly(18, 0));
            var next = View("Next", IndexModel.EventTiming.Upcoming,
                new DateOnly(2026, 12, 14), new TimeOnly(8, 0),
                new DateOnly(2026, 12, 14), new TimeOnly(10, 0));
            var after = View("After", IndexModel.EventTiming.Upcoming,
                new DateOnly(2026, 12, 18), new TimeOnly(8, 0),
                new DateOnly(2026, 12, 18), new TimeOnly(9, 0));
            var longUpcoming = View("LongUp", IndexModel.EventTiming.Upcoming,
                new DateOnly(2026, 12, 15), new TimeOnly(8, 0),
                new DateOnly(2026, 12, 30), new TimeOnly(18, 0));

            var list = new List<IndexModel.EventView> { startedEarlier, after, openEnded, longUpcoming, soon, next };
            list.Sort(IndexModel.CompareListEvents);

            Assert.Equal(new[] { "Soon", "Open", "Later", "Next", "LongUp", "After" }, list.Select(v => v.Event.Name));
        }

        [Fact]
        public void MergeFacetSelection_KeepsUncheckedOff_AndChecksNewSeries()
        {
            var visible = new[] { "Chess", "NASCAR", "F1" };
            var offered = new[] { "Chess", "NASCAR" };
            var selected = new[] { "NASCAR" };

            var merged = IndexModel.MergeFacetSelection(offered, selected, visible);

            Assert.Equal(new[] { "NASCAR", "F1" }, merged);
        }

        [Fact]
        public void MergeFacetSelection_FirstLoad_UsesAllowList()
        {
            var visible = new[] { "Esports", "Racing", "Local" };
            var allow = new[] { "Esports", "Racing", "Sports" };

            var merged = IndexModel.MergeFacetSelection(Array.Empty<string>(), Array.Empty<string>(), visible, allow);

            Assert.Equal(new[] { "Esports", "Racing" }, merged);
        }

        [Fact]
        public void ScheduleLink_FillsEmptyLink_AndKeepsExplicitLink()
        {
            var nascar = EventInitializer.GetEvents().Single(e => e.Name == "NASCAR Daytona 500");
            Assert.Equal("https://www.nascar.com/nascar-cup-series/2026/schedule/", nascar.Link);
            Assert.Null(nascar.WatchLink);

            var custom = Assert.Single(EventInitializer.Normalize(new List<Event>
            {
                new Event
                {
                    Name = "Custom Cup",
                    Category = EventCategory.NASCAR,
                    Day = new DateOnly(2026, 5, 1),
                    Link = "https://example.com/race"
                }
            }));
            Assert.Equal("https://example.com/race", custom.Link);
        }

        private static IndexModel.EventView View(
            string name,
            IndexModel.EventTiming status,
            DateOnly start,
            TimeOnly? startTime,
            DateOnly end,
            TimeOnly? endTime)
        {
            return new IndexModel.EventView
            {
                Event = new Event { Name = name, Day = start },
                DisplayDay = start,
                DisplayTime = startTime,
                DisplayEndDay = end,
                DisplayEndTime = endTime,
                Status = status
            };
        }
    }
}
