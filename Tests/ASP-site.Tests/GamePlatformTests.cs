using ASP_site.Data.Initializers;
using ASP_site.Models;

namespace ASP_site.Tests
{
    public class GamePlatformTests
    {
        [Fact]
        public void EveryGameListsAtLeastOnePlatform()
        {
            var missing = GameInitializer.GetGames()
                .Where(g => g.Platforms.Length == 0)
                .Select(g => g.GameID)
                .ToList();
            Assert.Empty(missing);
        }

        [Fact]
        public void PcGame_ListsPcWithoutDatingThePlatform()
        {
            var game = GameInitializer.GetGames().Single(g => g.GameID == "0ad");
            Assert.Equal([Platform.PC], game.Platforms);
            Assert.All(game.ReleaseDates, date => Assert.Null(date.Platform));
        }

        [Fact]
        public void HalfLife_KeepsReleaseKindsOnPc()
        {
            var game = GameInitializer.GetGames().Single(g => g.GameID == "halflife");
            Assert.Equal([Platform.PC], game.Platforms);
            Assert.Contains(game.ReleaseDates, date => date.ReleaseVersion == ReleaseVersion.FullGame && date.Platform == null);
            Assert.Contains(game.ReleaseDates, date => date.ReleaseVersion == ReleaseVersion.LatestUpdate && date.Platform == null);
        }

        [Fact]
        public void HouseOfTheDead2_RecordsEachPlatformOnTheRelease()
        {
            var game = GameInitializer.GetGames().Single(g => g.GameID == "houseofthedead2");
            Assert.Equal([Platform.Arcade, Platform.Dreamcast, Platform.PC, Platform.Wii], game.Platforms);
            Assert.Contains(game.ReleaseDates, date => date.Year == 2001 && date.Platform == Platform.PC && date.ReleaseVersion == ReleaseVersion.FullGame);
            Assert.Contains(game.ReleaseDates, date => date.Platform == Platform.Arcade);
            Assert.Contains(game.ReleaseDates, date => date.Platform == Platform.Dreamcast);
            Assert.Contains(game.ReleaseDates, date => date.Platform == Platform.Wii);
            Assert.All(game.ReleaseDates, date => Assert.Equal(ReleaseVersion.FullGame, date.ReleaseVersion));
        }

        [Fact]
        public void PowerStone_ListsArcadeDreamcastPspAndTheFightingCollection()
        {
            var game = GameInitializer.GetGames().Single(g => g.GameID == "powerstone");
            Assert.Equal(
                [Platform.Arcade, Platform.PS4, Platform.XboxOne, Platform.Switch, Platform.PC, Platform.Dreamcast, Platform.PSP],
                game.Platforms);
            Assert.Contains(game.ReleaseDates, date => date.Platform == Platform.Arcade);
            Assert.Contains(game.ReleaseDates, date => date.Platform == Platform.Dreamcast);
            Assert.Contains(game.ReleaseDates, date => date.Platform == Platform.PSP);
            Assert.Contains(
                ReleaseDate.Flatten(game.ReleaseDates),
                date => date.Year == 2025
                    && date.Collection == "Capcom Fighting Collection 2"
                    && date.PorterID == "capcom"
                    && date.LinePlatforms.SequenceEqual([Platform.PS4, Platform.XboxOne, Platform.Switch, Platform.PC]));
        }

        [Fact]
        public void CrazyTaxi_IsDreamcast()
        {
            var game = GameInitializer.GetGames().Single(g => g.GameID == "crazytaxi");
            Assert.Equal([Platform.Dreamcast], game.Platforms);
            Assert.All(game.ReleaseDates, date => Assert.Equal(Platform.Dreamcast, date.Platform));
        }

        [Theory]
        [InlineData("northandsouth", Platform.NES)]
        [InlineData("shadowofrome", Platform.PS2)]
        [InlineData("agkit", Platform.NintendoDS)]
        [InlineData("startrekbridgecrew", Platform.VR)]
        public void TimelineGames_UseThePlatformNamedInTheDescription(string gameId, Platform platform)
        {
            var game = GameInitializer.GetGames().Single(g => g.GameID == gameId);
            Assert.Equal([platform], game.Platforms);
        }
    }
}
