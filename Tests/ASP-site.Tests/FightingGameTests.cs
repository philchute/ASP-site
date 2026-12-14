using ASP_site.Data.Initializers;
using ASP_site.Models;

namespace ASP_site.Tests
{
    public class FightingGameTests
    {
        [Fact]
        public void StreetFighterIiWorldWarrior_KeepsTheArcadeDateAndTheSnesPort()
        {
            var games = GameInitializer.GetGames().ToList();
            var game = games.Single(g => g.GameID == "sf2ww");
            Game.InitializeYear(game, games);

            var arcade = Assert.Single(game.ReleaseDates);
            Assert.Equal(1991, arcade.Year);
            Assert.Equal(2, arcade.Month);
            Assert.Equal(6, arcade.Day);
            Assert.Equal(Platform.Arcade, arcade.Platform);

            var snes = Assert.Single(arcade.Ports, port => port.Platform == Platform.SNES);
            Assert.Equal(1992, snes.Year);
            Assert.Equal("capcom", snes.PorterID);
            Assert.Contains(ReleaseDate.Flatten(game.ReleaseDates), date => date.Year is null);
            Assert.Equal(1991, game.Year);
        }

        [Fact]
        public void FightingReleaseCredits_MatchKnownDevelopers()
        {
            var developers = DeveloperInitializer.GetDevelopers()
                .Select(developer => developer.DeveloperID)
                .ToHashSet(StringComparer.Ordinal);
            var engines = EngineInitializer.GetEngines()
                .Select(engine => engine.EngineID)
                .ToHashSet(StringComparer.Ordinal);

            foreach (var game in FightingGameInitializer.GetGames())
            {
                Assert.NotEmpty(game.Platforms);
                Assert.False(string.IsNullOrEmpty(game.DeveloperID));
                Assert.Contains(game.DeveloperID!, developers);
                if (game.EngineID != null)
                {
                    Assert.Contains(game.EngineID, engines);
                }

                foreach (var date in ReleaseDate.Flatten(game.ReleaseDates))
                {
                    if (date.DeveloperID != null)
                    {
                        Assert.Contains(date.DeveloperID, developers);
                    }
                    if (date.PorterID != null)
                    {
                        Assert.Contains(date.PorterID, developers);
                    }
                }
            }
        }

        [Fact]
        public void GameIds_AreUnique()
        {
            var dupes = GameInitializer.GetGames()
                .GroupBy(game => game.GameID, StringComparer.OrdinalIgnoreCase)
                .Where(group => group.Count() > 1)
                .Select(group => group.Key)
                .ToList();
            Assert.Empty(dupes);
        }
    }
}
