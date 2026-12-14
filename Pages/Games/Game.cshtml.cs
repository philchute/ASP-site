using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ASP_site.Models;
using ASP_site.Data;
using ASP_site.Helpers;

namespace ASP_site.Pages.Games
{
  public class GamesModel : PageModel
  {
    private readonly GameContext _context;
    public GamesModel(GameContext context)
    {
      _context = context;
    }

    public Game? Game { get; set; }
    public string? DeveloperName { get; set; }
    public Dictionary<string, string> DeveloperNames { get; set; } = new();
    public List<Link> GameLinks { get; set; } = new List<Link>();
    public List<Franchise> Universes { get; set; } = [];

    public async Task OnGetAsync(string GameID)
    {
      ViewData["ActivePage"] = "Games";
      Game = await _context.Games
        .Include(g => g.AdaptedFromArcs)
        .FirstOrDefaultAsync(g => g.GameID == GameID);
      if (Game != null)
      {
        Game.Mods = await _context.Games.Where(g => g.ModForGameID == GameID).ToListAsync();
        GameLinks = await _context.Links.Where(l => l.GameID == GameID).ToListAsync();
        Game.Servers = await _context.Servers.Where(s => s.GameID == GameID).ToListAsync();
        Universes = await FranchiseLookup.ForGameAsync(_context, GameID);
        DeveloperNames = await _context.Developers.ToDictionaryAsync(d => d.DeveloperID, d => d.Name);
        if (!string.IsNullOrEmpty(Game.DeveloperID))
        {
          DeveloperName = DeveloperNames.GetValueOrDefault(Game.DeveloperID);
        }
      }
    }
  }
}