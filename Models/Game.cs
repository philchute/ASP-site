using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace ASP_site.Models {
  [JsonConverter(typeof(JsonStringEnumConverter<MasterServerType>))]
  public enum MasterServerType
  {
    GoldSource = 0,
    Source = 1,
    DarkMessiah = 2
  }

  public class Game {
    public required string GameID { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public string? EngineID { get; set; }
    public string? ModForGameID { get; set; }
    public string? DeveloperID { get; set; }
    public Genre? Genre { get; set; }
    public string? SeriesGroup { get; set; }
    public string? Series { get; set; }
    public int? SeriesOrder { get; set; }
    public int? SteamID { get; set; }
    public ServerBrowserConfig? ServerConfig { get; set; }
    public int? Year { get; set; }
    public int? SettingYear { get; set; }
    public SettingCalendar SettingCalendar { get; set; } = SettingCalendar.Gregorian;
    public AgeAppropriateness? Age { get; set; }
    public Platform[] Platforms { get; set; } = [];
    public ReleaseDate[] ReleaseDates { get; set; } = [];
    public bool IsReleased { get; set; } = true;
    public bool IsPlayable { get; set; } = true;
    public bool? IsFree { get; set; }
    public bool? IsPaid { get; set; }
    public bool IsOpenSource { get; set; } = false;
    public bool? IsDeveloperMaintained { get; set; }
    public bool? IsCommunityMaintained { get; set; }
    public bool RequiresCommunityPatch { get; set; } = false;
    public bool IsTeamFortress { get; set; } = false;
    public List<Game> Mods { get; set; } = new List<Game>();
    public List<Server> Servers { get; set; } = new List<Server>();
    public List<int> PlayWith { get; set; } = [];
    public ICollection<StoryArc> AdaptedFromArcs { get; set; } = new List<StoryArc>();
    
    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public List<string> AdaptedFromArcIDs { get; set; } = new List<string>();
    
    public static Game InitializeYear(Game g, List<Game> allGames) {
      var years = ReleaseDate.Flatten(g.ReleaseDates).Where(d => d.Year.HasValue).Select(d => d.Year!.Value).ToList();
      if (years.Count > 0) {
        g.Year = years.Min();
      } else if (!string.IsNullOrEmpty(g.ModForGameID)) {
        var parentGame = allGames.FirstOrDefault(x => x.GameID == g.ModForGameID);
        if (parentGame?.Year != null) {
          g.Year = parentGame.Year;
        }
      }
      return g;
    }
    
    public static List<Game> AddMods(Game g, List<Game> allGames) {
        g.Mods = allGames.Where(x => x.ModForGameID == g.GameID).ToList();
        return g.Mods;
    }
    
    public static List<Link> GetLinks(Game g, List<Link> allLinks) {
        return allLinks.Where(l => l.GameID == g.GameID).ToList();
    }
    
    public static List<Server> GetServers(Game g, List<Server> allServers) {
        return allServers.Where(s => s.GameID == g.GameID).ToList();
    }
    
    public static Game InitializeGenre(Game g, List<Game> allGames) {
        if (g.Genre == null && g.ModForGameID != null) {
            var parentGame = allGames.FirstOrDefault(x => x.GameID == g.ModForGameID);
            if (parentGame?.Genre != null) {
                g.Genre = parentGame.Genre;
            }
        }
        return g;
    }

    public static Game InitializeEngine(Game g, List<Game> allGames) {
        if (string.IsNullOrEmpty(g.EngineID) && !string.IsNullOrEmpty(g.ModForGameID)) {
            g.EngineID = allGames.FirstOrDefault(x => x.GameID == g.ModForGameID)?.EngineID;
        }
        return g;
    }
  }

  public enum Genre { FPS, TPS, RPG,RTS, TBS, MOBA, Sports, Fighting, Adventure, Lightgun, Puzzle, Racing }
  public enum Region { Worldwide, NA, SA, EU, UK, JP, AU, Asia }
  public enum Platform { PC, Arcade, NES, NintendoDS, Dreamcast, GameCube, Wii, WiiU, Switch, PS1, PS2, PS3, PS4, PS5, PSP, Xbox, Xbox360, Mobile, VR, SNES, Genesis, Saturn, GameBoy, GameBoyColor, GBA, N64, Nintendo3DS, PSVita, XboxOne, XboxSeries, Switch2, Amiga, AtariST, Commodore64, ZXSpectrum, AmstradCPC, MSDOS, PCEngine, TurboGrafx, X68000, FMTowns, MasterSystem, ThreeDO, NeoGeo, NeoGeoPocket, WonderSwan, IOS, Android, Stadia, GameCom, RZone }
  public enum ReleaseVersion { Alpha, Beta, Demo, FullGame, SteamRelease, ReRelease, LatestUpdate }
  
  public class ReleaseDate {
    public int? Year { get; set; }
    public int? Month { get; set; }
    public int? Day { get; set; }
    public Region Region { get; set; } = Region.Worldwide;
    public ReleaseVersion ReleaseVersion { get; set; } = ReleaseVersion.FullGame;
    public Platform? Platform { get; set; }
    public Platform[] LinePlatforms { get; set; } = [];
    public string? Name { get; set; }
    public string? Board { get; set; }
    public string? DeveloperID { get; set; }
    public string? PorterID { get; set; }
    public string? Collection { get; set; }
    public string? Note { get; set; }
    public bool Featured { get; set; }
    public ReleaseDate[] Ports { get; set; } = [];

    public static IEnumerable<ReleaseDate> Flatten(IEnumerable<ReleaseDate> dates) {
      foreach (var date in dates) {
        yield return date;
        foreach (var child in Flatten(date.Ports ?? [])) {
          yield return child;
        }
      }
    }

    public static string FormatReleaseType(ReleaseVersion version) => version.ToString()
        .Replace("FullGame", "Full Game")
        .Replace("SteamRelease", "Steam Release")
        .Replace("ReRelease", "Re-Release")
        .Replace("LatestUpdate", "Latest Update");

    public static string FormatPlatform(Platform platform) => platform switch
    {
        ASP_site.Models.Platform.PC => "PC",
        ASP_site.Models.Platform.NES => "NES",
        ASP_site.Models.Platform.NintendoDS => "Nintendo DS",
        ASP_site.Models.Platform.PS1 => "PlayStation",
        ASP_site.Models.Platform.PS2 => "PlayStation 2",
        ASP_site.Models.Platform.PS3 => "PlayStation 3",
        ASP_site.Models.Platform.PS4 => "PlayStation 4",
        ASP_site.Models.Platform.PS5 => "PlayStation 5",
        ASP_site.Models.Platform.PSP => "PSP",
        ASP_site.Models.Platform.Xbox360 => "Xbox 360",
        ASP_site.Models.Platform.WiiU => "Wii U",
        ASP_site.Models.Platform.GameCube => "GameCube",
        ASP_site.Models.Platform.SNES => "SNES",
        ASP_site.Models.Platform.Genesis => "Genesis",
        ASP_site.Models.Platform.Saturn => "Saturn",
        ASP_site.Models.Platform.GameBoy => "Game Boy",
        ASP_site.Models.Platform.GameBoyColor => "Game Boy Color",
        ASP_site.Models.Platform.GBA => "Game Boy Advance",
        ASP_site.Models.Platform.N64 => "Nintendo 64",
        ASP_site.Models.Platform.Nintendo3DS => "Nintendo 3DS",
        ASP_site.Models.Platform.PSVita => "PlayStation Vita",
        ASP_site.Models.Platform.XboxOne => "Xbox One",
        ASP_site.Models.Platform.XboxSeries => "Xbox Series",
        ASP_site.Models.Platform.Switch2 => "Switch 2",
        ASP_site.Models.Platform.Amiga => "Amiga",
        ASP_site.Models.Platform.AtariST => "Atari ST",
        ASP_site.Models.Platform.Commodore64 => "Commodore 64",
        ASP_site.Models.Platform.ZXSpectrum => "ZX Spectrum",
        ASP_site.Models.Platform.AmstradCPC => "Amstrad CPC",
        ASP_site.Models.Platform.MSDOS => "MS-DOS",
        ASP_site.Models.Platform.PCEngine => "PC Engine",
        ASP_site.Models.Platform.TurboGrafx => "TurboGrafx-CD",
        ASP_site.Models.Platform.X68000 => "X68000",
        ASP_site.Models.Platform.FMTowns => "FM Towns",
        ASP_site.Models.Platform.MasterSystem => "Master System",
        ASP_site.Models.Platform.ThreeDO => "3DO",
        ASP_site.Models.Platform.NeoGeo => "Neo Geo",
        ASP_site.Models.Platform.NeoGeoPocket => "Neo Geo Pocket Color",
        ASP_site.Models.Platform.WonderSwan => "WonderSwan",
        ASP_site.Models.Platform.IOS => "iOS",
        ASP_site.Models.Platform.Android => "Android",
        ASP_site.Models.Platform.Stadia => "Stadia",
        ASP_site.Models.Platform.GameCom => "Game.com",
        ASP_site.Models.Platform.RZone => "R-Zone",
        _ => platform.ToString()
    };
        
    public static string FormatRegion(Region region) => region.ToString()
        .Replace("NA", "North America")
        .Replace("SA", "South America")
        .Replace("EU", "Europe");

    public DateTime? GetDate() {
        if (Year is not int year) {
            return null;
        }
        return new DateTime(
            year,
            Month ?? 1,
            Day ?? 1
        );
    }
  }
}