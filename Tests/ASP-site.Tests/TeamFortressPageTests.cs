using ASP_site.Pages.Games;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace ASP_site.Tests
{
    public class TeamFortressPageTests : IClassFixture<SeedFixture>
    {
        private readonly SeedFixture _fixture;

        public TeamFortressPageTests(SeedFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task GroupsModsUnderTheirHosts()
        {
            var page = CreatePage();
            await page.OnGetAsync(null);

            var quake = page.Families.Single(f => f.Host.GameID == "quake1");
            Assert.False(quake.Host.IsTeamFortress);
            Assert.Contains(quake.Mods, m => m.GameID == "qwtf");
            Assert.All(quake.Mods, m => Assert.True(m.IsTeamFortress));

            var halfLife = page.Families.Single(f => f.Host.GameID == "halflife");
            Assert.Contains(halfLife.Mods, m => m.GameID == "tfc");

            var sdk = page.Families.Single(f => f.Host.GameID == "sdk2006");
            Assert.Contains(sdk.Mods, m => m.GameID == "ff");

            var tf2 = page.Families.Single(f => f.Host.GameID == "tf2");
            Assert.True(tf2.Host.IsTeamFortress);
            Assert.Contains(tf2.Mods, m => m.GameID == "tf2classic");
            Assert.Contains(tf2.Mods, m => m.GameID == "openfortress");
            Assert.DoesNotContain(tf2.Mods, m => m.GameID == "tf2");
        }

        [Fact]
        public async Task SelectingAMod_SetsTheHostFamily()
        {
            var page = CreatePage();
            await page.OnGetAsync("qwtf");

            Assert.Equal("qwtf", page.Selected?.GameID);
            Assert.Equal("quake1", page.SelectedFamily?.Host.GameID);
        }

        [Fact]
        public async Task UnknownId_LeavesSelectionEmpty()
        {
            var page = CreatePage();
            await page.OnGetAsync("not-a-tf-game");

            Assert.Equal("not-a-tf-game", page.GameID);
            Assert.Null(page.Selected);
            Assert.Null(page.SelectedFamily);
        }

        private TeamFortressModel CreatePage()
        {
            return new TeamFortressModel(_fixture.Context)
            {
                PageContext = new PageContext
                {
                    ViewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary())
                }
            };
        }
    }
}
