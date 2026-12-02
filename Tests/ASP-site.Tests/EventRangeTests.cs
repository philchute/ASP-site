using ASP_site.Data.Initializers;
using ASP_site.Models;

namespace ASP_site.Tests
{
    public class EventRangeTests
    {
        [Fact]
        public void GetEvents_CollapsesPairs_AndKeepsEndOnOrAfterStart()
        {
            var events = EventInitializer.GetEvents();
            var unmatched = events
                .Where(e => e.Name.EndsWith(" Starts", StringComparison.Ordinal))
                .Select(e => e.Name)
                .OrderBy(n => n, StringComparer.Ordinal)
                .ToList();
            Assert.True(unmatched.Count == 0, "Unmatched start rows:\n" + string.Join("\n", unmatched));

            var fissure = events.Single(e => e.Name == "FISSURE Playground #9");
            Assert.Equal(new DateOnly(2027, 10, 21), fissure.Day);
            Assert.Equal(new DateOnly(2027, 10, 30), fissure.EndDay);

            var blastFall = events.Single(e => e.Name == "BLAST Open Fall 2027");
            Assert.Equal(new DateOnly(2027, 10, 4), blastFall.Day);
            Assert.Equal(new DateOnly(2027, 10, 17), blastFall.EndDay);

            //var streetFighter = events.Single(e => e.Name == "Street Fighter 6 Street Fighter League Pro-JP 2026");
            //Assert.Equal(new DateOnly(2026, 8, 25), streetFighter.Day);
            //Assert.Equal(new DateOnly(2027, 2, 23), streetFighter.EndDay);

            var inverted = events
                .Where(e => e.EndDay.HasValue && e.EndDay.Value < e.Day)
                .Select(e => $"{e.Name}: {e.Day:yyyy-MM-dd} -> {e.EndDay:yyyy-MM-dd}")
                .ToList();
            Assert.True(inverted.Count == 0, string.Join("\n", inverted));

            var championship = events.Single(e => e.Name == "FIDE World Chess Championship 2026");
            Assert.Equal(new DateOnly(2026, 11, 24), championship.Day);
            Assert.Equal(new DateOnly(2026, 12, 12), championship.EndDay);
            Assert.Null(championship.EndTime);

            var australia = events.Single(e => e.Name == "F1 Australian Grand Prix" && e.Day == new DateOnly(2026, 3, 8));
            Assert.Equal(new DateOnly(2026, 3, 8), australia.Day);
            Assert.Equal(new TimeOnly(23, 0), australia.SortTime);
            Assert.Equal(new DateOnly(2026, 3, 9), australia.EndDay);
            Assert.Equal(new TimeOnly(1, 0), australia.EndTime);

            var daytona = events.Single(e => e.Name == "NASCAR Daytona 500");
            Assert.Equal(new TimeOnly(18, 30), daytona.EndTime);
            Assert.Null(daytona.EndDay);

            var opener = events.Single(e => e.Name == "World Cup USA vs Paraguay");
            Assert.Equal(new TimeOnly(22, 0), opener.EndTime);
            Assert.Null(opener.EndDay);
        }

        [Fact]
        public void LateNightStart_RollsEndToNextDay()
        {
            var raced = Assert.Single(EventInitializer.Normalize(new List<Event>
            {
                new Event
                {
                    Name = "Late race",
                    Category = EventCategory.F1,
                    Day = new DateOnly(2026, 3, 8),
                    SortTime = new TimeOnly(23, 0)
                }
            }));

            Assert.Equal(new DateOnly(2026, 3, 9), raced.EndDay);
            Assert.Equal(new TimeOnly(1, 0), raced.EndTime);
        }

        [Fact]
        public void StartsWithoutFinals_StaysASingleDay()
        {
            var events = EventInitializer.Normalize(new List<Event>
            {
                new Event { Name = "Solo Cup Starts", Day = new DateOnly(2026, 5, 1) },
                new Event { Name = "Something else", Day = new DateOnly(2026, 5, 2) }
            });

            Assert.Equal(2, events.Count);
            Assert.Equal("Solo Cup Starts", events[0].Name);
            Assert.Null(events[0].EndDay);
        }
    }
}
