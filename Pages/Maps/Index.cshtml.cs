using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ASP_site.Models;
using ASP_site.Data;
using ASP_site.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace ASP_site.Pages.Maps
{
    public class IndexModel : PageModel
    {
        public readonly record struct GameFilter(string Id, string Label, string Title, bool IsCounterStrike);

        public static readonly IReadOnlyList<GameFilter> GameFilters = new GameFilter[]
        {
            new("cs16", "CS 1.6", "Counter-Strike 1.6", true),
            new("csx", "CSX", "Counter-Strike Xbox Edition", true),
            new("cscz", "CS:CZ", "Counter-Strike: Condition Zero", true),
            new("css", "CSS", "Counter-Strike: Source", true),
            new("csgo", "CS:GO", "Counter-Strike: Global Offensive", true),
            new("cs2", "CS2", "Counter-Strike 2", true),
            new("qwtf", "QWTF", "QuakeWorld Team Fortress", false),
            new("tfc", "TFC", "Team Fortress Classic", false),
            new("ff", "FF", "Fortress Forever", false),
            new("tf2", "TF2", "Team Fortress 2", false)
        };

        private readonly GameContext _context;
        public IndexModel(GameContext context) { _context = context; }
        public List<Map> Maps { get; set; } = new();
        public IReadOnlyList<GameFilter> Games => GameFilters;
        public IReadOnlyList<GameFilter[]> CounterStrikeRows => Games.Where(g => g.IsCounterStrike).Chunk(3).ToArray();
        public IReadOnlyList<GameFilter[]> TeamFortressRows => Games.Where(g => !g.IsCounterStrike).Chunk(2).ToArray();
        public IReadOnlyList<MapType> MapTypes { get; } = Enum.GetValues<MapType>();
        public List<int> TeamSizeOptions { get; set; } = new();
        [BindProperty(SupportsGet = true)] public List<string> SelectedGames { get; set; } = new();
        [BindProperty(SupportsGet = true)] public List<string> SelectedCompetitive { get; set; } = new();
        [BindProperty(SupportsGet = true)] public List<string> SelectedMapTypes { get; set; } = new();
        [BindProperty(SupportsGet = true)] public List<string> SelectedTeamSizes { get; set; } = new();
        [BindProperty(SupportsGet = true)] public string? SearchString { get; set; }
        [BindProperty(SupportsGet = true)] public string SortField { get; set; } = "Name";

        public async Task OnGetAsync()
        {
            SearchString = SearchText.Normalize(SearchString);
            ViewData["ActivePage"] = "Maps";

            if (SelectedGames.Count == 0)
            {
                SelectedGames = GameFilters.Select(g => g.Id).ToList();
            }

            if (SelectedCompetitive.Count == 0)
            {
                SelectedCompetitive = new List<string> { "Yes", "No" };
            }

            var allTypeNames = Enum.GetNames<MapType>();
            if (SelectedMapTypes.Count == 0)
            {
                SelectedMapTypes = allTypeNames.ToList();
            }

            var maps = await _context.Maps.ToListAsync();
            TeamSizeOptions = maps.SelectMany(MapDisplay.TeamSizes).Distinct().OrderBy(size => size).ToList();
            if (SelectedTeamSizes.Count == 0)
            {
                SelectedTeamSizes = TeamSizeOptions.Select(size => size.ToString()).ToList();
            }

            if (!string.IsNullOrEmpty(SearchString))
            {
                maps = maps.Where(m =>
                    m.MapID.Contains(SearchString, StringComparison.OrdinalIgnoreCase) ||
                    (m.Description != null && m.Description.Contains(SearchString, StringComparison.OrdinalIgnoreCase)) ||
                    m.GameInfo.Any(g =>
                        (g.FileName != null && g.FileName.Contains(SearchString, StringComparison.OrdinalIgnoreCase)) ||
                        (g.Author != null && g.Author.Contains(SearchString, StringComparison.OrdinalIgnoreCase)) ||
                        (g.Description != null && g.Description.Contains(SearchString, StringComparison.OrdinalIgnoreCase)))).ToList();
            }

            var selectedGameIds = SelectedGames.ToHashSet(StringComparer.OrdinalIgnoreCase);
            maps = maps.Where(m => m.GameInfo.Any(g => g.GameID != null && selectedGameIds.Contains(g.GameID))).ToList();

            var wantCompetitive = SelectedCompetitive.Contains("Yes");
            var wantCasual = SelectedCompetitive.Contains("No");
            if (wantCompetitive != wantCasual)
            {
                maps = maps.Where(m => m.IsCompetitive == wantCompetitive).ToList();
            }

            var selectedTypes = SelectedMapTypes.ToHashSet(StringComparer.Ordinal);
            maps = maps.Where(m => selectedTypes.Contains((m.Type ?? MapType.Uncategorized).ToString())).ToList();

            var selectedSizes = SelectedTeamSizes
                .Select(size => int.TryParse(size, out var parsed) ? parsed : 0)
                .Where(size => size > 0)
                .ToHashSet();
            var allSizesSelected = TeamSizeOptions.All(selectedSizes.Contains);
            maps = maps.Where(m =>
            {
                var sizes = MapDisplay.TeamSizes(m);
                if (sizes.Count == 0)
                {
                    return allSizesSelected;
                }

                return sizes.Any(selectedSizes.Contains);
            }).ToList();

            switch (SortField)
            {
                case "Name":
                    maps = maps.OrderBy(m => m.MapID, StringComparer.OrdinalIgnoreCase).ToList();
                    break;
                case "Competitive":
                    maps = maps.OrderByDescending(m => m.IsCompetitive).ThenBy(m => m.MapID, StringComparer.OrdinalIgnoreCase).ToList();
                    break;
                case "Description":
                    maps = maps.OrderBy(m => m.Description, StringComparer.OrdinalIgnoreCase).ThenBy(m => m.MapID, StringComparer.OrdinalIgnoreCase).ToList();
                    break;
                case "Type":
                    maps = maps.OrderBy(m => MapDisplay.TypeLabel(m.Type ?? MapType.Uncategorized), StringComparer.OrdinalIgnoreCase)
                        .ThenBy(m => m.MapID, StringComparer.OrdinalIgnoreCase).ToList();
                    break;
                case "TeamSize":
                    maps = maps.OrderBy(m => MapDisplay.TeamSizes(m).Count == 0 ? int.MaxValue : MapDisplay.TeamSizes(m).Min())
                        .ThenBy(m => m.MapID, StringComparer.OrdinalIgnoreCase).ToList();
                    break;
            }

            Maps = maps;
        }
    }
}
