using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ASP_site.Models;
using ASP_site.Data;

namespace ASP_site.Pages.Games
{
    public class TeamFortressModel : PageModel
    {
        private readonly GameContext _context;

        public TeamFortressModel(GameContext context)
        {
            _context = context;
        }

        public class Family
        {
            public required Game Host { get; set; }
            public List<Game> Mods { get; set; } = new();
        }

        public List<Family> Families { get; set; } = new();
        public Family? SelectedFamily { get; set; }
        public Game? Selected { get; set; }
        public string? GameID { get; set; }
        public Dictionary<string, string> EngineNames { get; set; } = new();
        public Dictionary<string, string> DeveloperNames { get; set; } = new();

        public async Task OnGetAsync(string? gameID)
        {
            ViewData["ActivePage"] = "Games";
            GameID = gameID;

            var tfGames = await _context.Games.Where(g => g.IsTeamFortress).ToListAsync();
            var hostIds = tfGames
                .Select(g => g.ModForGameID)
                .Where(id => !string.IsNullOrEmpty(id))
                .Select(id => id!)
                .Distinct()
                .ToList();

            var hosts = await _context.Games
                .Where(g => hostIds.Contains(g.GameID))
                .ToListAsync();

            var hostById = hosts.ToDictionary(g => g.GameID, StringComparer.OrdinalIgnoreCase);
            foreach (var game in tfGames.Where(g => string.IsNullOrEmpty(g.ModForGameID)))
            {
                hostById.TryAdd(game.GameID, game);
            }

            var modsByHost = tfGames
                .Where(g => !string.IsNullOrEmpty(g.ModForGameID))
                .GroupBy(g => g.ModForGameID!, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderBy(x => x.Year ?? 9999).ThenBy(x => x.Name).ToList(),
                    StringComparer.OrdinalIgnoreCase);

            Families = hostById.Values
                .Select(host => new Family
                {
                    Host = host,
                    Mods = modsByHost.TryGetValue(host.GameID, out var mods) ? mods : new List<Game>()
                })
                .OrderBy(f => f.Host.Year ?? 9999)
                .ThenBy(f => f.Host.Name)
                .ToList();

            if (!string.IsNullOrEmpty(gameID))
            {
                SelectedFamily = Families.FirstOrDefault(f =>
                    string.Equals(f.Host.GameID, gameID, StringComparison.OrdinalIgnoreCase)
                    || f.Mods.Any(m => string.Equals(m.GameID, gameID, StringComparison.OrdinalIgnoreCase)));

                if (SelectedFamily != null)
                {
                    Selected = string.Equals(SelectedFamily.Host.GameID, gameID, StringComparison.OrdinalIgnoreCase)
                        ? SelectedFamily.Host
                        : SelectedFamily.Mods.First(m => string.Equals(m.GameID, gameID, StringComparison.OrdinalIgnoreCase));
                }
            }

            EngineNames = await _context.Engines.ToDictionaryAsync(e => e.EngineID, e => e.Name);
            DeveloperNames = await _context.Developers.ToDictionaryAsync(d => d.DeveloperID, d => d.Name);
            ViewData["DeveloperNames"] = DeveloperNames;
            ViewData["SelectedGameID"] = Selected?.GameID;
        }
    }
}
