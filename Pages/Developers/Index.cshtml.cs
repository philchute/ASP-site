using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ASP_site.Models;
using ASP_site.Data;
using ASP_site.Helpers;

namespace ASP_site.Pages.Developers
{
    public class IndexModel : PageModel
    {
        private readonly GameContext _context;
        public IndexModel(GameContext context)
        {
            _context = context;
        }

        public DeveloperTimelineLayout.Chart Timeline { get; private set; } = new();
        public Developer? Developer { get; set; }
        public List<Developer> Ancestry { get; set; } = new();
        public Dictionary<string, string> DeveloperNames { get; set; } = new();
        public string? DeveloperID { get; set; }

        [BindProperty(SupportsGet = true)] public string? SearchString { get; set; }
        [BindProperty(SupportsGet = true)] public string SortField { get; set; } = "Year";

        public async Task OnGetAsync(string? developerID)
        {
            SearchString = SearchText.Normalize(SearchString);
            ViewData["ActivePage"] = "Developers";
            DeveloperID = developerID;

            var allDevelopers = await _context.Developers.ToListAsync();
            var allGames = await _context.Games.ToListAsync();
            DeveloperNames = allDevelopers.ToDictionary(d => d.DeveloperID, d => d.Name);

            var gamesByDeveloper = allGames
                .Where(g => !string.IsNullOrEmpty(g.DeveloperID))
                .GroupBy(g => g.DeveloperID!)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderBy(x => x.Year ?? 9999).ThenBy(x => x.Name).ToList());

            foreach (var developer in allDevelopers)
            {
                if (gamesByDeveloper.TryGetValue(developer.DeveloperID, out var games))
                    developer.Games = games;
            }

            var developerDict = allDevelopers.ToDictionary(d => d.DeveloperID);

            if (!string.IsNullOrEmpty(DeveloperID) && developerDict.TryGetValue(DeveloperID, out var selected))
            {
                Developer = selected;
                Ancestry = Models.Developer.GetAncestry(selected, developerDict);
            }

            var roots = new List<Developer>();
            foreach (var developer in allDevelopers)
            {
                if (!string.IsNullOrEmpty(developer.AcquiredByID) && developerDict.TryGetValue(developer.AcquiredByID, out var parent))
                {
                    if (!parent.Children.Any(c => c.DeveloperID == developer.DeveloperID))
                        parent.Children.Add(developer);
                }
                else
                {
                    roots.Add(developer);
                }
            }

            SortChildren(roots);
            Timeline = DeveloperTimelineLayout.Build(roots, DateTime.UtcNow.Year);
            Timeline.Prepare(SortField, SearchString);
        }

        static void SortChildren(List<Developer> nodes)
        {
            nodes.Sort((a, b) =>
            {
                var year = (a.AcquiredYear ?? int.MaxValue).CompareTo(b.AcquiredYear ?? int.MaxValue);
                if (year != 0)
                    return year;
                var name = string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
                return name != 0 ? name : string.Compare(a.DeveloperID, b.DeveloperID, StringComparison.Ordinal);
            });

            foreach (var node in nodes)
            {
                if (node.Children.Count > 0)
                    SortChildren(node.Children);
            }
        }
    }
}
