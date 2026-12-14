using ASP_site.Models;
using System.Linq;

namespace ASP_site.Data.Initializers {
  public static class GameInitializer {
    public static Game[] GetGames() =>
      GetListedGames().Concat(TimelineGameInitializer.GetGames()).ToArray();

    private static Game[] GetListedGames() {
      return new Game[] {
        new Game {
          GameID = "0ad",
          Platforms = [Platform.PC],
          Name = "0 A.D.",
          Description = "Free Open Source Real Time Strategy Game set between 500 BC and 500 AD.",
          DeveloperID = "wildfire-games",
          EngineID = "Pyrogenesis",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = true,
          IsCommunityMaintained = true,
          Genre = Genre.RTS,
          SettingYear = 0,
          Age = AgeAppropriateness.Middle,
          PlayWith = new List<int> { 0 , 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2010}
          ]
        },
        new Game {
          GameID = "3wavectf",
          Platforms = [Platform.PC],
          Name = "3 Wave CTF",
          Description = "A remake of the Quake 1 CTF mod 3wave in the GoldSource engine.",
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          SteamID = 70,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/hl",
            GameDirectory = "3wave",
          }
        },
        new Game {
          GameID = "actionhalflife",
          Platforms = [Platform.PC],
          Name = "Action Half-Life",
          Description = "A fast-paced action mod for Half-Life featuring new weapons and gameplay mechanics.",
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          SteamID = 70,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/hl",
            GameDirectory = "action",
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2000}
          ]
        },
        new Game {
          GameID = "actionhalflifesource",
          Platforms = [Platform.PC],
          Name = "Action Half-Life: Source",
          Description = "A fast-paced action mod for Half-Life: Source featuring new weapons and gameplay mechanics.",
          ModForGameID = "halflife2",
          EngineID = "source",
          SteamID = 977050,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/actionhls",
            GameDirectory = "action"
          }
        },
        new Game {
          GameID = "aoc",
          Platforms = [Platform.PC],
          Name = "Age of Chivalry",
          Description = "Age of Chivalry is a total conversion for Half-Life 2 from Team Chivalry.",
          ModForGameID = "halflife2",  
          EngineID = "source",
          SteamID = 17510,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2008, Month = 10, Day = 3}
          ],
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/aoc",
          }
        },
        new Game {
          GameID = "aoe",
          Platforms = [Platform.PC],
          Name = "Age of Empires",
          Description = "The original title in the Age of Empires series. The original title maintains a competitive scene in Vietnam, but most " +
            "players switched to AoE2. A Definitive Edition is available on Steam, but it does not receive regular updates anymore. " +
            "The AoE2:DE expansion \"Rise of Rome\" is a remake of AoE1 in the AoE2 engine, which received some additional balance updates.",
          DeveloperID = "ensemble-studios",
          EngineID = "genie",
          SteamID = 878380,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.RTS,
          PlayWith = new List<int> { 0, 1, 2, 3, 4 },
          ReleaseDates = [
            new ReleaseDate{Year = 1997, Month = 11, Day = 19},
            new ReleaseDate{Year = 2019, Month = 8, Day = 19, Region = Region.Worldwide, ReleaseVersion = ReleaseVersion.ReRelease}
          ]
        },
        new Game {
          GameID = "aoe2",
          Platforms = [Platform.PC],
          Name = "Age of Empires II",
          Description = "A classic real-time strategy game set in the Middle Ages. The Definitive Edition is available on Steam.",
          DeveloperID = "ensemble-studios",
          EngineID = "genie",
          SteamID = 813780,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.RTS,
          PlayWith = new List<int> { 0, 1, 2, 3, 4 },
          ReleaseDates = [
            new ReleaseDate{Year = 1999, Month = 9, Day = 30},
            new ReleaseDate{Year = 2019, Month = 11, Day = 14, Region = Region.Worldwide, ReleaseVersion = ReleaseVersion.ReRelease}
          ]
        },
        new Game {
          GameID = "aoe3",
          Platforms = [Platform.PC],
          Name = "Age of Empires III",
          Description = "The third entry in the Age of Empires series, which also received a Definitive Edition on Steam.",
          DeveloperID = "ensemble-studios",
          EngineID = "bang",
          SteamID = 933110,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.RTS,
          PlayWith = new List<int> { 0, 1, 2, 3, 4 },
          ReleaseDates = [
            new ReleaseDate{Year = 2005, Month = 10, Day = 25},
            new ReleaseDate{Year = 2020, Month = 10, Day = 15, Region = Region.Worldwide, ReleaseVersion = ReleaseVersion.ReRelease}
          ]
        },
        new Game {
          GameID = "aoe4",
          Platforms = [Platform.PC],
          Name = "Age of Empires IV",
          Description = "The latest entry in the Age of Empires series, featuring improved graphics and new civilizations.",
          DeveloperID = "relic-entertainment",
          EngineID = "essence",
          SteamID = 1466860,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.RTS,
          PlayWith = new List<int> { 0, 1, 2, 3, 4 },
          ReleaseDates = [
            new ReleaseDate{Year = 2021, Month = 10, Day = 28}
          ]
        },
        new Game {
          GameID = "aom",
          Platforms = [Platform.PC],
          Name = "Age of Mythology",
          Description = "A spin-off of the Age of Empires series, which received a \"Retold\" edition on Steam.",
          DeveloperID = "ensemble-studios",
          EngineID = "bang",
          SteamID = 1934680,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.RTS,
          PlayWith = new List<int> { 0, 1, 2, 3, 4 },
          ReleaseDates = [
            new ReleaseDate{Year = 2002, Month = 10, Day = 31, Region = Region.NA},
            new ReleaseDate{Year = 2002, Month = 11, Day = 14, Region = Region.EU},
            new ReleaseDate{Year = 2024, Month = 9, Day = 4, Region = Region.Worldwide, ReleaseVersion = ReleaseVersion.ReRelease}
          ]
        },
        new Game {
          GameID = "AvP(Arcade)",
          Platforms = [Platform.PC],
          Name = "Alien vs. Predator",
          Description = "Alien vs. Predator is a 1994 beat 'em up video game developed and released by Capcom for the CPS-2 arcade game system.",
          DeveloperID = "capcom",
          EngineID = "CPS-2",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Adventure,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1, 2, 3 },
          ReleaseDates = [
            new ReleaseDate{Year = 1994}
          ]
        },    
        new Game {
          GameID = "AvP(1994)",
          Platforms = [Platform.PC],
          Name = "Alien vs. Predator (1994)",
          Description = "Alien vs. Predator is a 1994 first-person shooter developed by Rebellion Developments and published by Atari Corporation for the Atari Jaguar.",
          DeveloperID = "rebellion-developments",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = true,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1994, Month = 10, Day = 20}
          ]
        },
        new Game {
          GameID = "AvP(1999)",
          Platforms = [Platform.PC],
          Name = "Alien vs. Predator (1999)",
          Description = "Aliens Versus Predator is a 1999 first-person shooter video game developed by Rebellion Developments and published by Fox Interactive for Microsoft Windows, Mac OS, and Mac OS X. Re-released as Aliens Versus Predator Classic 2000.",
          DeveloperID = "rebellion-developments",
          EngineID = "Asura Engine",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = true,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1999, Month = 5, Day = 13, Region = Region.NA},
            new ReleaseDate{Year = 1999, Month = 6, Day = 25, Region = Region.EU}
          ]
        },
        new Game {
          GameID = "AvP(2010)",
          Platforms = [Platform.PC],
          Name = "Alien vs. Predator (2010)",
          Description = "Aliens Versus Predator is a 2010 first-person shooter video game developed by Rebellion Developments and published by Sega for Microsoft Windows, PlayStation 3 and Xbox 360.",
          DeveloperID = "rebellion-developments",
          EngineID = "Asura Engine",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2010, Month = 2, Day = 16, Region = Region.NA},
            new ReleaseDate{Year = 2010, Month = 2, Day = 18, Region = Region.AU},
            new ReleaseDate{Year = 2010, Month = 2, Day = 19, Region = Region.EU}
          ]
        },
        new Game {
          GameID = "alienscolonialmarines",
          Platforms = [Platform.PC],
          Name = "Aliens: Colonial Marines",
          Description = "Aliens: Colonial Marines is a first-person shooter developed by Gearbox Software and published by Sega for PlayStation 3, Windows, and Xbox 360. Based on the Alien 20th Century Fox universe and set shortly after the 1986 film Aliens, the game follows the story of a squad of Marines sent to investigate a distress signal from a colony on the planet LV-426.",
          DeveloperID = "gearbox-software",
          EngineID = "unreal3",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          SettingYear = 2179,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2013, Month = 2, Day = 12}
          ]
        },

        new Game {
          GameID = "aliendescent",
          Platforms = [Platform.PC],
          Name = "Alien: Descent",
          Description = "Alien: Descent is a virtual reality game developed by Pure Imagination Studios and published by Pure Imagination Studios.",
          DeveloperID = "pure-imagination-studios",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2018}
          ]
        },
        new Game {
          GameID = "predatorvr",
          Platforms = [Platform.PC],
          Name = "Predator VR",
          Description = "Predator VR is a virtual reality game developed by 20th Century Fox and published by 20th Century Fox.",
          DeveloperID = "20th-century-fox",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2018}
          ]
        },
        new Game {
          GameID = "predatorhuntinggrounds",
          Platforms = [Platform.PC],
          Name = "Predator: Hunting Grounds",
          Description = "Predator: Hunting Grounds is a first-person shooter video game developed by Illfonic and published by Sony Interactive Entertainment for PlayStation 4, PlayStation 5, Windows, and Xbox Series X/S.",
          DeveloperID = "illfonic",
          EngineID = "unreal4",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0, 1, 4, 5 },
          ReleaseDates = [
            new ReleaseDate{Year = 2020, Month = 4, Day = 24}
          ]
        },
        new Game {
          GameID = "aliensrogueincursion",
          Platforms = [Platform.PC],
          Name = "Aliens: Rogue Incursion",
          Description = "Aliens: Rogue Incursion is a virtual reality game developed and published by Survios. It is based on the Alien franchise, taking place between the films Alien and Aliens. An action and survival horror game, it follows Zula Hendricks, a character from several Alien comics and novels, as she navigates a facility overrun by xenomorphs.",
          DeveloperID = "survios",
          EngineID = "unreal5",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2024, Month = 12, Day = 19}

          ]
        },
        new Game {
          GameID = "aliensdarkdescent",
          Platforms = [Platform.PC],
          Name = "Aliens: Dark Descent",
          Description = "Aliens: Dark Descent is a real-time tactics video game developed by Tindalos Interactive in collaboration with 20th Century Games and published by Focus Entertainment. Set in the Alien universe, the game was released for PlayStation 4, PlayStation 5, Windows, Xbox One, and Xbox Series X/S on June 20, 2023. It received generally positive reviews from critics.",
          DeveloperID = "tindalos-interactive",
          EngineID = "unreal5",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.RTS,
          SettingYear = 2198,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2023, Month = 6, Day = 20}
          ]
        },
        new Game {
          GameID = "aliensfireteamelite",
          Platforms = [Platform.PC],
          Name = "Aliens: Fireteam Elite",
          Description = "Aliens: Fireteam Elite is a 2021 first-person shooter video game developed by Cold Iron Studios and published by Sega for PlayStation 4, PlayStation 5, Windows, Xbox One, Xbox Series X/S, and Nintendo Switch.",
          DeveloperID = "cold-iron-studios",
          EngineID = "unreal4",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.TPS,
          SettingYear = 2202,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0, 1, 4 },
          ReleaseDates = [
            new ReleaseDate{Year = 2021, Month = 8, Day = 24}
          ]
        },
        new Game {
          GameID = "aliensfireteamelite2",
          Platforms = [Platform.PC],
          Name = "Aliens: Fireteam Elite 2",
          Description = "Aliens: Fireteam Elite 2 is an upcoming first-person shooter video game developed by Cold Iron Studios and published by Sega.",
          DeveloperID = "cold-iron-studios",
          EngineID = "unreal5",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.TPS,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0, 1, 4 },
          ReleaseDates = [
            new ReleaseDate{Year = 2026, Month = 8, Day = 25}
          ]
        },
        new Game {
          GameID = "alienisolation",
          Platforms = [Platform.PC],
          Name = "Alien: Isolation",
          Description = "A 2014 survival horror game set 15 years after Alien. Amanda Ripley investigates the disappearance of her mother aboard the Sevastopol space station while evading a single xenomorph.",
          DeveloperID = "creative-assembly",
          EngineID = "cathode",
          SteamID = 214490,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Adventure,
          SettingYear = 2137,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2014, Month = 10, Day = 7}
          ]
        },
        new Game {
          GameID = "alienisolation2",
          Platforms = [Platform.PC],
          Name = "Alien: Isolation 2",
          Description = "Alien: Isolation 2 is an upcoming survival horror video game developed by Creative Assembly and published by Sega.",
          DeveloperID = "creative-assembly",
          EngineID = "unreal5",
          SteamID = 4665290,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Adventure,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2027}
          ]
        },
        new Game {
          GameID = "americanmcgeesalice",
          Platforms = [Platform.PC],
          Name = "American McGee's Alice",
          Description = "American McGee's Alice is a 2000 action-adventure game developed by Rouge Entertainment and published by Electronic Arts.",
          DeveloperID = "rouge-entertainment",
          EngineID = "idtech3",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Age = AgeAppropriateness.Teen,
          Genre = Genre.Adventure,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2000, Month = 12, Day = 5}
          ]
        },
        new Game {
          GameID = "anno117",
          Platforms = [Platform.PC],
          Name = "Anno 117: Pax Romana",
          Description = "City-building game set in the Roman Empire.",
          DeveloperID = "ubisoft",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.TBS,
          SettingYear = 117,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2025, Month = 11, Day = 13}
          ]
        },
        new Game {
          GameID = "anno1404",
          Platforms = [Platform.PC],
          Name = "Anno 1404",
          Description = "Historical simulation game set in the 1400s. Also marketed as Dawn of Discovery.",
          DeveloperID = "related-designs",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.TBS,
          SettingYear = 1404,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2009, Month = 6, Day = 23}
          ]
        },
        new Game {
          GameID = "anno1503",
          Platforms = [Platform.PC],
          Name = "Anno 1503: The New World",
          Description = "Historical simulation game set in the 1500s. Also marketed as 1503 A.D.: The New World.",
          DeveloperID = "max-design",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.TBS,
          SettingYear = 1503,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2002, Month = 3, Day = 23}
          ]
        },
        new Game {
          GameID = "anno1602",
          Platforms = [Platform.PC],
          Name = "Anno 1602: Creation of a New World",
          Description = "Historical simulation game set in the 1600s. Also marketed as 1602 A.D.",
          DeveloperID = "max-design",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.TBS,
          SettingYear = 1602,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1998, Month = 9, Day = 24}
          ]
        },
        new Game {
          GameID = "anno1701",
          Platforms = [Platform.PC],
          Name = "Anno 1701",
          Description = "Historical simulation game set in the 1700s. Also marketed as 1701 A.D.",
          DeveloperID = "related-designs",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.TBS,
          SettingYear = 1701,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2006, Month = 10, Day = 26}
          ]
        },
        new Game {
          GameID = "anno1800",
          Platforms = [Platform.PC],
          Name = "Anno 1800",
          Description = "Historical simulation game set in the 1800s. First game in the main series to release on consoles.",
          DeveloperID = "ubisoft-blue-byte",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.TBS,
          SettingYear = 1800,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2019, Month = 4, Day = 16}
          ]
        },
        new Game {
          GameID = "anno2070",
          Platforms = [Platform.PC],
          Name = "Anno 2070",
          Description = "City-building game set in the 2070s.",
          DeveloperID = "related-designs",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.TBS,
          SettingYear = 2070,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2011, Month = 11, Day = 17}
          ]
        },
        new Game {
          GameID = "anno2205",
          Platforms = [Platform.PC],
          Name = "Anno 2205",
          Description = "City-building game set in the 2200s.",
          DeveloperID = "ubisoft-blue-byte",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.TBS,
          SettingYear = 2205,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2015, Month = 11, Day = 3}
          ]
        },
        new Game {
          GameID = "ac",
          Platforms = [Platform.PC],
          Name = "Assassin's Creed",
          Description = "First of the series, set in the Crusades.",
          DeveloperID = "ubisoft",
          EngineID = "scimitar",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Adventure,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          SettingYear = 1191,
          ReleaseDates = [
            new ReleaseDate{Year = 2007}
          ]
        },
        new Game {
          GameID = "ac2",
          Platforms = [Platform.PC],
          Name = "Assassin's Creed II",
          Description = "Action-adventure game set in Italy during the Renaissance.",
          DeveloperID = "ubisoft",
          EngineID = "anvil",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Adventure,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          SettingYear = 1476,
          ReleaseDates = [
            new ReleaseDate{Year = 2009}
          ]
        },
        new Game {
          GameID = "ac3",
          Platforms = [Platform.PC],
          Name = "Assassin's Creed III",
          Description = "Action-adventure game set in the American Revolutionary War.",
          DeveloperID = "ubisoft",
          EngineID = "anvilnext",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Adventure,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          SettingYear = 1754,
          ReleaseDates = [
            new ReleaseDate{Year = 2012}
          ]
        },
        new Game {
          GameID = "ac4",
          Platforms = [Platform.PC],
          Name = "Assassin's Creed IV: Black Flag",
          Description = "Action-adventure game set in the Caribbean during the Golden Age of Piracy.",
          DeveloperID = "ubisoft",
          EngineID = "anvilnext",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Adventure,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          SettingYear = 1715,
          ReleaseDates = [
            new ReleaseDate{Year = 2013}
          ]
        },
        new Game {
          GameID = "acbrotherhood",
          Platforms = [Platform.PC],
          Name = "Assassin's Creed Brotherhood",
          Description = "Action-adventure game set in Italy during the Renaissance.",
          DeveloperID = "ubisoft",
          EngineID = "scimitar",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Adventure,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          SettingYear = 1499,
          ReleaseDates = [
            new ReleaseDate{Year = 2010}
          ]
        },
        new Game {
          GameID = "acmirage",
          Platforms = [Platform.PC],
          Name = "Assassin's Creed Mirage",
          Description = "Action-adventure game set in Baghdad during the Abbasid Caliphate.",
          DeveloperID = "ubisoft",
          EngineID = "ubisoftanvil",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Adventure,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          SettingYear = 861,
          ReleaseDates = [
            new ReleaseDate{Year = 2023}
          ]
        },
        new Game {
          GameID = "acodyssey",
          Platforms = [Platform.PC],
          Name = "Assassin's Creed Odyssey",
          Description = "Historical action-adventure game set in Ancient Greece during the Peloponnesian War.",
          DeveloperID = "ubisoft",
          EngineID = "anvilnext2",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Adventure,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          SettingYear = 431,
          ReleaseDates = [
            new ReleaseDate{Year = 2018}
          ]
        },
        new Game {
          GameID = "acorigins",
          Platforms = [Platform.PC],
          Name = "Assassin's Creed Origins",
          Description = "Action-adventure game set in Ptolemaic Egypt.",
          DeveloperID = "ubisoft",
          EngineID = "anvilnext2",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Adventure,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          SettingYear = -49,
          ReleaseDates = [
            new ReleaseDate{Year = 2017}
          ]
        },
        new Game {
          GameID = "acrevelations",
          Platforms = [Platform.PC],
          Name = "Assassin's Creed Revelations",
          Description = "Action-adventure game set in Constantinople during the Renaissance.",
          DeveloperID = "ubisoft",
          EngineID = "anvil",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Adventure,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          SettingYear = 1511,
          ReleaseDates = [
            new ReleaseDate{Year = 2011}
          ]
        },
        new Game {
          GameID = "acrogue",
          Platforms = [Platform.PC],
          Name = "Assassin's Creed Rogue",
          Description = "Action-adventure game set during the Seven Years' War.",
          DeveloperID = "ubisoft",
          EngineID = "anvil",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Adventure,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          SettingYear = 1752,
          ReleaseDates = [
            new ReleaseDate{Year = 2014}
          ]
        },
        new Game {
          GameID = "acshadows",
          Platforms = [Platform.PC],
          Name = "Assassin's Creed Shadows",
          Description = "Action-adventure game set in Sengoku-period Japan.",
          DeveloperID = "ubisoft",
          EngineID = "ubisoftanvil",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Adventure,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          SettingYear = 1579,
          ReleaseDates = [
            new ReleaseDate{Year = 2025}
          ]
        },
        new Game {
          GameID = "acsyndicate",
          Platforms = [Platform.PC],
          Name = "Assassin's Creed Syndicate",
          Description = "Action-adventure game set in Victorian London.",
          DeveloperID = "ubisoft",
          EngineID = "anvilnext2",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Adventure,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          SettingYear = 1868,
          ReleaseDates = [
            new ReleaseDate{Year = 2015}
          ]
        },
        new Game {
          GameID = "acunity",
          Platforms = [Platform.PC],
          Name = "Assassin's Creed Unity",
          Description = "Action-adventure game set in the French Revolution.",
          DeveloperID = "ubisoft",
          EngineID = "anvilnext2",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Adventure,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          SettingYear = 1789,
          ReleaseDates = [
            new ReleaseDate{Year = 2014}
          ]
        },
        new Game {
          GameID = "acvalhalla",
          Platforms = [Platform.PC],
          Name = "Assassin's Creed Valhalla",
          Description = "Action-adventure game set in the Viking Age in England.",
          DeveloperID = "ubisoft",
          EngineID = "ubisoftanvil",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Adventure,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          SettingYear = 872,
          ReleaseDates = [
            new ReleaseDate{Year = 2020}
          ]
        },
        new Game {
          GameID = "attackersgored",
          Platforms = [Platform.PC],
          Name = "Attackers Go Red",
          IsTeamFortress = true,
          Description = "A team-based multiplayer mod for Quake.",
          ModForGameID = "quake1",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2000}
          ]
        },
        new Game {
          GameID = "bangbangpewpew",
          Platforms = [Platform.PC],
          Name = "Bang Bang Pew Pew",
          Description = "Bang Bang Pew Pew is a lightgun game available on Steam featuring online multiplayer minigames.",
          SteamID = 1818880,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Lightgun,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2022, Month = 4, Day = 8}
          ]
        },
        new Game {
          GameID = "basedefense",
          Platforms = [Platform.PC],
          Name = "Base Defense",
          Description = "Base Defense is a solo or co-op hoarde survival mod for half-life 1, available on Steam.",
          SteamID = 632730,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          EngineID = "goldsrc",
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/bd"
          }
        },
        new Game {
          GameID = "battlebit",
          Platforms = [Platform.PC],
          Name = "BattleBit Remastered",
          Description = "A low-poly multiplayer FPS featuring large-scale battles and modern combat mechanics.",
          DeveloperID = "sgtokidoki",
          EngineID = "unity",
          SteamID = 671860,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2023, Month = 6, Day = 15}
          ]
        },
        new Game {
          GameID = "battlecryoffreedom",
          Platforms = [Platform.PC],
          Name = "Battle Cry of Freedom",
          Description = "A first-person shooter game set during the American Civil War.",
          DeveloperID = "flying-squirrel-entertainment",
          EngineID = "unity",
          SteamID = 1358710,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2022, Month = 3, Day = 1}
          ]
        },
        new Game {
          GameID = "bfield1942",
          Platforms = [Platform.PC],
          Name = "Battlefield 1942",
          Description = "A first-person shooter game set during World War II.",
          DeveloperID = "electronic-arts",
          EngineID = "refractor1",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2002, Month = 9, Day = 10, Region = Region.NA},
            new ReleaseDate{Year = 2002, Month = 9, Day = 20, Region = Region.EU}
          ],
        },
        new Game {
          GameID = "bfvietnam",
          Platforms = [Platform.PC],
          Name = "Battlefield Vietnam",
          Description = "A first-person shooter game set during the Vietnam War.",
          DeveloperID = "electronic-arts",
          EngineID = "refractor1",
          IsFree = false,
          IsPaid = true,  
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [  
            new ReleaseDate{Year = 2004 }
          ]
        },
        new Game {
          GameID = "battlefield2",
          Platforms = [Platform.PC],
          Name = "Battlefield 2",
          Description = "A first-person shooter game set during the Vietnam War.",
          DeveloperID = "electronic-arts",
          EngineID = "refractor2",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2005}
          ]
        },
        new Game {
          GameID = "bf2142",
          Platforms = [Platform.PC],
          Name = "Battlefield 2142",
          Description = "A first-person shooter game set during the Vietnam War.",
          DeveloperID = "electronic-arts",
          EngineID = "refractor2",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 }, 
          ReleaseDates = [
            new ReleaseDate{Year = 2006}
          ]
        },
        new Game {
          GameID = "battlefieldbadcompany", 
          Platforms = [Platform.PC],
          Name = "Battlefield: Bad Company",
          Description = "A first-person shooter game set during the Vietnam War.",
          DeveloperID = "electronic-arts",
          EngineID = "frostbite1",
          IsFree = false,
          IsPaid = true,  
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [  
            new ReleaseDate{Year = 2008}
          ]
        },
        new Game {
          GameID = "battlefieldheroes",
          Platforms = [Platform.PC],
          Name = "Battlefield Heroes",  
          Description = "A first-person shooter game set during the Vietnam War.",
          DeveloperID = "electronic-arts",
          EngineID = "refractor2",
          IsFree = false,
          IsPaid = true,  
          IsOpenSource = false, 
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2009}
          ]
        },
        new Game {
          GameID = "battlefield1943",
          Platforms = [Platform.PC],
          Name = "Battlefield 1943",
          Description = "A first-person shooter game set during World War II.",
          DeveloperID = "electronic-arts",
          EngineID = "frostbite15",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2009}
          ]
        },
        new Game {
          GameID = "battlefieldbadcompany2",
          Platforms = [Platform.PC],
          Name = "Battlefield: Bad Company 2",
          Description = "A first-person shooter game set during the Vietnam War.",
          DeveloperID = "electronic-arts",
          EngineID = "frostbite15",
          IsFree = false,
          IsPaid = true,  
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2010}
          ]
        },
        new Game {
          GameID = "battlefieldonline",
          Platforms = [Platform.PC],
          Name = "Battlefield Online",
          Description = "A first-person shooter game set during the Vietnam War.",
          DeveloperID = "electronic-arts",
          EngineID = "refractor2",
          IsFree = false,
          IsPaid = true,  
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2010}
          ]
        },
        new Game {
          GameID = "battlefieldplay4free",
          Platforms = [Platform.PC],
          Name = "Battlefield Play4Free",
          Description = "A first-person shooter game set during the Vietnam War.",
          DeveloperID = "electronic-arts",
          EngineID = "refractor2",
          IsFree = true,
          IsPaid = false,  
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2011}
          ]
        },
        new Game {
          GameID = "battlefield3",
          Platforms = [Platform.PC],
          Name = "Battlefield 3",
          Description = "A first-person shooter game set during the Vietnam War.",
          DeveloperID = "electronic-arts",
          EngineID = "frostbite2",
          IsFree = false,
          IsPaid = true,  
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2011}
          ]
        },
        new Game {
          GameID = "battlefield4",
          Platforms = [Platform.PC],
          Name = "Battlefield 4",
          Description = "A first-person shooter game set during the Vietnam War.",
          DeveloperID = "electronic-arts",
          EngineID = "frostbite3",
          IsFree = false,
          IsPaid = true,  
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2013}
          ]
        },
        new Game {
          GameID = "battlefieldhardline",
          Platforms = [Platform.PC],
          Name = "Battlefield Hardline",
          Description = "A first-person shooter game set during the Vietnam War.",
          DeveloperID = "electronic-arts",
          EngineID = "frostbite3",
          IsFree = false,
          IsPaid = true,  
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2013}
          ]
        },
        new Game {
          GameID = "battlefield1",
          Platforms = [Platform.PC],
          Name = "Battlefield 1",
          Description = "A first-person shooter game set during World War I.",
          DeveloperID = "electronic-arts",
          EngineID = "frostbite3",
          IsFree = false,
          IsPaid = true,  
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2016}    
          ]
        },
        new Game {
          GameID = "battlefieldv",
          Platforms = [Platform.PC],
          Name = "Battlefield V",
          Description = "A first-person shooter game set during World War II.", 
          DeveloperID = "electronic-arts",
          EngineID = "frostbite3",
          IsFree = false,
          IsPaid = true,  
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2018}
          ]
        },
        new Game {
          GameID = "battlefield2042",
          Platforms = [Platform.PC],
          Name = "Battlefield 2042",
          Description = "A first-person shooter game set during the future.",
          DeveloperID = "electronic-arts",
          EngineID = "frostbite3",
          IsFree = false,
          IsPaid = true,  
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2021}
          ]
        },
        new Game {
          GameID = "battlegrounds",
          Platforms = [Platform.PC],
          Name = "Battle Grounds",
          Description = "A multiplayer mod for Half-Life featuring muskets and other early firearms.",
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          SteamID = 70,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/hl",
            GameDirectory = "bg",
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2000}
          ]
        },
        new Game {
          GameID = "battlegrounds2",
          Platforms = [Platform.PC],
          Name = "Battle Grounds II",
          Description = "",
          EngineID = "source", 
          SteamID = 218,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/bg2"
          }
        },
        new Game {
          GameID = "battlegrounds3",
          Platforms = [Platform.PC],
          Name = "Battle Grounds III",
          Description = "", 
          EngineID = "source",
          SteamID = 1057700,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/bg3"
          }
        },
        new Game {
          GameID = "beyondthewire",
          Platforms = [Platform.PC],
          Name = "Beyond The Wire",
          Description = "A large scale WW1 shooter allowing up to 100 players on a server.",
          DeveloperID = "redstone-interactive",
          EngineID = "unreal4",
          SteamID = 1058650,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 100 },
          ReleaseDates = [
            new ReleaseDate{Year = 2022, Month = 8, Day = 31}
          ]
        },
        new Game {
          GameID = "bigbuckhunter",
          Platforms = [Platform.PC],
          Name = "Big Buck Hunter Arcade",
          Description = "Big Buck Hunter Arcade is a lightgun hunting game available on Steam.",
          SteamID = 455700,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Lightgun,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2008, Month = 10, Day = 25}
          ]
        },
        new Game {
          GameID = "biocrisis",
          Platforms = [Platform.PC],
          Name = "BioCrisis",
          Description = "BioCrisis is a retro lightgun game available on Steam.",
          SteamID = 1448800,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Lightgun,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2020, Month = 11, Day = 9}
          ]
        },
        new Game {
          GameID = "biocrisisreturn2thelab",
          Platforms = [Platform.PC],
          Name = "BioCrisis: Return 2 the Lab",
          Description = "BioCrisis: Return 2 the Lab is a lightgun game to be released on Steam.",
          SteamID = 1835570,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Lightgun,
          PlayWith = new List<int> { 1 },
          IsPlayable = false,
          ReleaseDates = [
            new ReleaseDate{Year = 2025}
          ]
        },
          new Game {
          GameID = "blackmesa",
          Platforms = [Platform.PC],
          Name = "Black Mesa",
          Description = "A fan-made remake of the original Half-Life using the Source engine, featuring updated graphics and some new music and game mechanics.",
          ModForGameID = "halflife2",
          EngineID = "source",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          SteamID = 362890,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/bms"
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2020, Month = 3, Day = 6},
          ]
        },
        new Game {
          GameID = "blueestate",
          Platforms = [Platform.PC],
          Name = "Blue Estate The Game",
          Description = "Blue Estate is a rail shooter available on Steam.",
          SteamID = 305380,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Lightgun,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2015, Month = 4, Day = 8}
          ]
        },
        new Game {
          GameID = "brainbread",
          Platforms = [Platform.PC],
          Name = "BrainBread",
          Description = "A multiplayer mod for Half-Life featuring zombies and other horror elements.",
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          SteamID = 70,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/bb",
            GameDirectory = "brainbread",
          }
        },
        new Game {
          GameID = "brainbread2",
          Platforms = [Platform.PC],
          Name = "BrainBread 2",
          Description = "A multiplayer mod for Half-Life 2 featuring zombies and other horror elements.",
          ModForGameID = "sdk2013",
          EngineID = "source",
          SteamID = 346330,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/bb2"
          }
        },
        new Game {
          GameID = "bridge",
          Platforms = [Platform.PC],
          Name = "Bridge",
          Description = "Bridge is a card game that is played by four players in partners of two, although varients exist for 3 or 5 players.",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.TBS,
          PlayWith = new List<int> { 2, 4 },
          ReleaseDates = [
            new ReleaseDate{Year = 1925}
          ]
        },
        new Game {
          GameID = "bumpercars",
          Platforms = [Platform.PC],
          Name = "Bumpercars",
          Description = "A multiplayer mod for Half-Life featuring vehicle-based combat.",
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          SteamID = 70,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/hl",
            GameDirectory = "BumperCars",
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2000}
          ]
        },
        new Game {
          GameID = "buzzybots",
          Platforms = [Platform.PC],
          Name = "BuzzyBots",
          Description = "",
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          SteamID = 70,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/buzzybots",
            GameDirectory = "buzzybots"
          }
        },
        new Game {
          GameID = "caged",
          Platforms = [Platform.PC],
          Name = "Half-Life: C.A.G.E.D.",
          Description = "C.A.G.E.D. is an explosive prison escape adventure! Break-out and battle your way to freedom in this electrifying modification for Half-Life.",
          EngineID = "goldsrc",
          SteamID = 679990,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/caged"
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2017, Month = 9, Day = 21}
          ]
        },
        new Game {
          GameID = "cvssnk",
          Platforms = [Platform.PC],
          Name = "Capcom vs. SNK: Millennium Fight 2000",
          Description = "Capcom vs. SNK: Millennium Fight 2000 is a crossover fighting game developed by Capcom.",
          EngineID = "NAOMI",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2000, Month = 8}
          ]
        },
        new Game {
          GameID = "cvssnk2",
          Platforms = [Platform.PC],
          Name = "Capcom vs. SNK 2: Mark of the Millennium 2001",
          Description = "Capcom vs. SNK 2: Mark of the Millennium 2001 is a crossover fighting game developed by Capcom.",
          EngineID = "NAOMI",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2001, Month = 8}
          ]
        },
        new Game {
          GameID = "catacomb3d",
          Platforms = [Platform.PC],
          Name = "Catacomb 3-D",
          Description = "Catacomb 3-D is a first-person shooter video game, the third in the Catacomb series, the first of which to feature 3D computer graphics. It was developed by id Software and originally published by Softdisk under the Gamer's Edge label, released in November 1991.",
          EngineID = "idtech0",
          DeveloperID = "id-software",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1991, Month = 11}
          ]
        },
        new Game {
          GameID = "chess",
          Platforms = [Platform.PC],
          Name = "Chess",
          Description = "A classic board game available on various platforms.",
          DeveloperID = "various",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = true,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.TBS,
          PlayWith = new List<int> { 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 600}
          ]
        },
        new Game {
          GameID = "civ6",
          Platforms = [Platform.PC],
          Name = "Civilization VI",
          Description = "The latest entry in the Civilization series, featuring turn-based strategy gameplay.",
          DeveloperID = "firaxis-games",
          SteamID = 289070,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.TBS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2016, Month = 10, Day = 21}
          ]
        },
        new Game {
          GameID = "classicfortress2",
          Platforms = [Platform.PC],
          Name = "Classic Fortress 2",
          IsTeamFortress = true,
          Description = "A Source engine mod that brings Team Fortress Classic gameplay to the Source engine.",
          ModForGameID = "tf2",
          EngineID = "source",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2007},
          ]
        },
        new Game {
          GameID = "cnc",
          Platforms = [Platform.PC],
          Name = "C&C: Tiberian Dawn",
          Description = "The original Command & Conquer game, a groundbreaking real-time strategy title.",
          DeveloperID = "westwood-studios",
          SteamID = 2229830,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.RTS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1995, Month = 8, Day = 31}
          ]
        },
        new Game {
          GameID = "cncgenerals",
          Platforms = [Platform.PC],
          Name = "C&C: Generals",
          Description = "A modern take on the Command & Conquer series featuring contemporary warfare.",
          DeveloperID = "ea-pacific",
          EngineID = "sage",
          SteamID = 2229870,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.RTS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2003, Month = 2, Day = 11}
          ]
        },
        new Game {
          GameID = "cncra2",
          Platforms = [Platform.PC],
          Name = "C&C: Red Alert 2",
          Description = "A classic entry in the Red Alert series featuring alternate history and unique factions.",
          DeveloperID = "westwood-studios",
          SteamID = 2229850,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.RTS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2000, Month = 10, Day = 23}
          ]
        },
        new Game {
          GameID = "cncrenegade",
          Platforms = [Platform.PC],
          Name = "C&C: Renegade",
          Description = "A first-person shooter spin-off of the Command & Conquer series.",
          DeveloperID = "westwood-studios",
          EngineID = "w3d",
          SteamID = 2229890,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2002, Month = 2, Day = 26}
          ]
        },
        new Game {
          GameID = "cncts",
          Platforms = [Platform.PC],
          Name = "C&C: Tiberian Sun",
          Description = "A sequel to Tiberian Dawn, featuring new factions and improved graphics.",
          DeveloperID = "westwood-studios",
          SteamID = 2229880,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.RTS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1999, Month = 8, Day = 27}
          ]
        },
        new Game {
          GameID = "callofduty",
          Platforms = [Platform.PC],
          Name = "Call of Duty",
          Description = "The original Call of Duty, set during World War II, featuring campaigns from American, British, and Soviet perspectives.",
          EngineID = "idtech3",
          DeveloperID = "infinity-ward",
          SteamID = 2620,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          SettingYear = 1942,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2003, Month = 10, Day = 29},
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "CallOfDuty",
            QueryProtocol = "IdTech3",
            MasterProtocols = "1,6"
          }
        },
        new Game {
          GameID = "cod2",
          Platforms = [Platform.PC],
          Name = "Call of Duty 2",
          Description = "The sequel to Call of Duty, featuring improved graphics and gameplay mechanics while maintaining the World War II setting."
            + " There was a standalone expansion called Call of Duty: United Offensive, which was released in 2004."
            + " Call of Duty 3 was not released on the PC.",
          EngineID = "iw2",
          DeveloperID = "infinity-ward",
          SteamID = 2630,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          SettingYear = 1941,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2005, Month = 10, Day = 25},
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "CallOfDuty2",
            QueryProtocol = "IdTech3",
            MasterProtocols = "115,117"
          }
        },
        new Game {
          GameID = "coduo",
          Platforms = [Platform.PC],
          Name = "Call of Duty: United Offensive",
          Description = "A standalone expansion for Call of Duty, featuring new maps and modes.",
          EngineID = "iw2",
          DeveloperID = "infinity-ward",
          SteamID = 2640,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          SettingYear = 1941,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2004, Month = 9, Day = 15},
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "CallOfDutyUO",
            QueryProtocol = "IdTech3",
            MasterProtocols = "21"
          }
        },
        new Game {
          GameID = "cod3",
          Platforms = [Platform.PC],
          Name = "Call of Duty 3",
          Description = "Call of Duty 3 is set during World War II. It was console-only and not released on PC.",
          EngineID = "treyarch",
          DeveloperID = "treyarch",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          SettingYear = 1944,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2006, Month = 11, Day = 7},
          ]
        },
        new Game {
          GameID = "cod4",
          Platforms = [Platform.PC],
          Name = "Call of Duty 4: Modern Warfare",
          Description = "A groundbreaking entry that moved the series to modern combat, introducing iconic characters and multiplayer features.",
          EngineID = "iw3",
          DeveloperID = "infinity-ward",
          SteamID = 7940,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2007, Month = 11, Day = 5},
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "CallOfDuty4",
            QueryProtocol = "IdTech3",
            MasterProtocols = "6,1"
          }
        },
        new Game {
          GameID = "codaw",
          Platforms = [Platform.PC],
          Name = "Call of Duty: Advanced Warfare",
          Description = "A futuristic entry introducing exoskeleton movement and advanced technology.",
          EngineID = "sledgehammer",
          DeveloperID = "sledgehammer-games",
          SteamID = 209660,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.FPS,
          SettingYear = 2054,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0, 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2014, Month = 11, Day = 4},
          ]
        },
        new Game {
          GameID = "codbo1",
          Platforms = [Platform.PC],
          Name = "Call of Duty: Black Ops",
          Description = "The first Black Ops game, featuring a Cold War-era campaign and expanding the Zombies mode.",
          EngineID = "treyarch",
          DeveloperID = "treyarch",
          SteamID = 42700,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          SettingYear = 1961,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0, 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2010, Month = 11, Day = 9},
          ]
        },
        new Game {
          GameID = "codbo2",
          Platforms = [Platform.PC],
          Name = "Call of Duty: Black Ops II",
          Description = "A futuristic entry in the Black Ops series, featuring branching storylines and new multiplayer features.",
          EngineID = "treyarch",
          DeveloperID = "treyarch",
          SteamID = 202970,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          SettingYear = 1986,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0, 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2012, Month = 11, Day = 13},
          ]
        },
        new Game {
          GameID = "codbo3",
          Platforms = [Platform.PC],
          Name = "Call of Duty: Black Ops III",
          Description = "A far-future entry featuring advanced movement systems and a complex campaign.",
          EngineID = "treyarch2",
          DeveloperID = "treyarch",
          SteamID = 311210,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          SettingYear = 2065,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0, 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2015, Month = 11, Day = 6},
          ]
        },
        new Game {
          GameID = "codbo4",
          Platforms = [Platform.PC],
          Name = "Call of Duty: Black Ops 4",
          Description = "The first main series entry without a traditional campaign, focusing on multiplayer and battle royale.",
          EngineID = "treyarch2",
          DeveloperID = "treyarch",
          SteamID = 581320,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          SettingYear = 2043,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0, 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2018, Month = 10, Day = 12},
          ]
        },
        new Game {
          GameID = "codbo6",
          Platforms = [Platform.PC],
          Name = "Call of Duty: Black Ops 6",
          Description = "The sixth entry in the Black Ops series, featuring a new story and characters.",
          EngineID = "iw9",
          DeveloperID = "treyarch",
          SteamID = 2933620,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.FPS,
          SettingYear = 1991,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0, 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2024, Month = 10, Day = 25},
          ]
        },
        new Game {
          GameID = "codbocw",
          Platforms = [Platform.PC],
          Name = "Call of Duty: Black Ops Cold War",
          Description = "A return to the Cold War era, featuring a campaign that connects to the original Black Ops.",
          EngineID = "treyarch2",
          DeveloperID = "treyarch",
          SteamID = 1985810,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.FPS,
          SettingYear = 1981,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0, 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2020, Month = 11, Day = 13},
          ]
        },
        new Game {
          GameID = "codghosts",
          Platforms = [Platform.PC],
          Name = "Call of Duty: Ghosts",
          Description = "A standalone entry featuring a new story and characters, introducing dynamic map events.",
          EngineID = "iw6",
          DeveloperID = "infinity-ward",
          SteamID = 209160,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2013, Month = 11, Day = 5},
          ]
        },
        new Game {
          GameID = "codiw",
          Platforms = [Platform.PC],
          Name = "Call of Duty: Infinite Warfare",
          Description = "A space combat entry featuring space battles and zero-gravity combat.",
          EngineID = "iw7",
          DeveloperID = "infinity-ward",
          SteamID = 292730,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.FPS,
          SettingYear = 2187,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0, 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2016, Month = 11, Day = 4},
          ]
        },
        new Game {
          GameID = "codmw2",
          Platforms = [Platform.PC],
          Name = "Call of Duty: Modern Warfare 2",
          Description = "The sequel to Modern Warfare, featuring an intense campaign and revolutionary multiplayer mechanics.",
          EngineID = "iw4",
          DeveloperID = "infinity-ward",
          SteamID = 10180,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2009, Month = 11, Day = 10},
          ]
        },
        new Game {
          GameID = "codmw2019",
          Platforms = [Platform.PC],
          Name = "Call of Duty: Modern Warfare",
          Description = "A reboot of the Modern Warfare series, featuring realistic combat and a new engine.",
          EngineID = "iw8",
          DeveloperID = "infinity-ward",
          SteamID = 2000950,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2019, Month = 10, Day = 25},
          ]
        },
        new Game {
          GameID = "codmw2r",
          Platforms = [Platform.PC],
          Name = "Call of Duty: Modern Warfare II",
          Description = "The sequel to the Modern Warfare reboot, featuring new multiplayer mechanics and a continuation of the story.",
          EngineID = "iw9",
          DeveloperID = "infinity-ward",
          SteamID = 1938090,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2022, Month = 10, Day = 28},
          ]
        },
        new Game {
          GameID = "codmw3",
          Platforms = [Platform.PC],
          Name = "Call of Duty: Modern Warfare 3",
          Description = "The conclusion to the Modern Warfare trilogy, featuring the final confrontation between Task Force 141 and Makarov.",
          EngineID = "iw5",
          DeveloperID = "infinity-ward",
          SteamID = 42690,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2011, Month = 11, Day = 8},
          ]
        },
        new Game {
          GameID = "codmw3r",
          Platforms = [Platform.PC],
          Name = "Call of Duty: Modern Warfare III",
          Description = "The latest entry in the Modern Warfare series, featuring a continuation of the reboot storyline.",
          EngineID = "iw9",
          DeveloperID = "sledgehammer-games",
          SteamID = 2018100,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2023, Month = 11, Day = 10},
          ]
        },
        new Game {
          GameID = "codv",
          Platforms = [Platform.PC],
          Name = "Call of Duty: Vanguard",
          Description = "Another World War II entry, focusing on special forces operations across different theaters of war.",
          EngineID = "iw8",
          DeveloperID = "sledgehammer-games",
          SteamID = 1985820,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.FPS,
          SettingYear = 1941,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0, 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2021, Month = 11, Day = 5},
          ]
        },
        new Game {
          GameID = "codwaw",
          Platforms = [Platform.PC],
          Name = "Call of Duty: World at War",
          Description = "A return to World War II, featuring the Pacific Theater and the introduction of the Zombies mode.",
          EngineID = "treyarch",
          DeveloperID = "treyarch",
          SteamID = 10090,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          SettingYear = 1942,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0, 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2008, Month = 11, Day = 11},
          ]
        },
        new Game {
          GameID = "codwwii",
          Platforms = [Platform.PC],
          Name = "Call of Duty: WWII",
          Description = "A return to World War II, featuring the European Theater and a new social space called Headquarters.",
          EngineID = "sledgehammer",
          DeveloperID = "sledgehammer-games",
          SteamID = 476600,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.FPS,
          SettingYear = 1940,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0, 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2017, Month = 11, Day = 3},
          ]
        },
        new Game {
          GameID = "codwz",
          Platforms = [Platform.PC],
          Name = "Call of Duty: Warzone",
          Description = "A battle royale game that was released in 2020, replaced by Call of Duty: Warzone 2.",
          EngineID = "iw8",
          DeveloperID = "sledgehammer-games",
          SteamID = 1128920,
          IsFree = true,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsReleased = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2020, Month = 3, Day = 10},
          ]
        },
        new Game {
          GameID = "codwz2",
          Platforms = [Platform.PC],
          Name = "Call of Duty: Warzone 2",
          Description = "The sequel to Call of Duty: Warzone, released in 2022.",
          EngineID = "iw9",
          DeveloperID = "sledgehammer-games",
          SteamID = 1966263,
          IsFree = true,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          Genre = Genre.FPS,  
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2022, Month = 11, Day = 16},
          ]
        },
        new Game {
          GameID = "codenamecure",
          Platforms = [Platform.PC],
          Name = "Codename CURE",
          Description = "A psychological horror game that puts the player in the shoes of Simon, a paraplegic who writes a book for therapy, and in the process faces the inner demons that plague his thoughts. Features a co-op mode.",
          EngineID = "source",
          SteamID = 355180,
          Genre = Genre.FPS,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/cure"
          }
        },
        new Game {
          GameID = "coldice",
          Platforms = [Platform.PC],
          Name = "Cold Ice Remastered (beta 5)",
          Description = "A remastered version of the Cold Ice mod for Half-Life.",
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          SteamID = 70,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/hl",
            GameDirectory = "ice",
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2020}
          ]
        },
        new Game {
          GameID = "contagion",
          Platforms = [Platform.PC],
          Name = "Contagion",
          Description = "A horror game that puts the player in the shoes of a survivor of a zombie apocalypse.",
          SteamID = 238430,
          EngineID = "source",
          Genre = Genre.FPS,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/contagion"
          }
        },
        new Game {
          GameID = "corpsekiller",
          Platforms = [Platform.PC],
          Name = "Corpse Killer",
          Description = "Corpse Killer is a full motion video lightgun game now available on Steam.",
          SteamID = 1087700,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2019, Month = 7, Day = 30}
          ]
        },
        new Game {
          GameID = "cryoffearmod",
          Platforms = [Platform.PC],
          Name = "Cry of Fear (Mod Version)",
          Description = "A psychological horror game that puts the player in the shoes of Simon, a paraplegic who writes a book for therapy, and in the process faces the inner demons that plague his thoughts. Features a co-op mode.",
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          SteamID = 70,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/cof",
            GameDirectory = "cof",
          }
        },
        new Game {
          GameID = "cryoffear",
          Platforms = [Platform.PC],
          Name = "Cry of Fear (Standalone)",
          Description = "Cry of Fear is a psychological horror game that puts the player in the shoes of Simon, a paraplegic who writes a book for therapy, and in the process faces the inner demons that plague his thoughts. Features a co-op mode.",
          SteamID = 223710,
          EngineID = "goldsrc",
          Genre = Genre.FPS,
          ReleaseDates = [
            new ReleaseDate{Year = 2013, Month = 4, Day = 25}
          ],
          PlayWith = new List<int> { 1 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/cof",
          }
        },
        new Game {
          GameID = "crysis",
          Platforms = [Platform.PC],
          Name = "Crysis",
          Description = "Crysis is a first-person shooter game developed by Crytek.",
          EngineID = "CryEngine2",
          DeveloperID = "crytek",
          SteamID = 1715130,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2007, Month = 11, Day = 13}
          ]
        },
        new Game {
          GameID = "crysis2",
          Platforms = [Platform.PC],
          Name = "Crysis 2",
          Description = "Crysis 2 is a first-person shooter video game developed by Crytek, published by Electronic Arts and released in North America, Australia and Europe in March 2011 for Microsoft Windows, PlayStation 3, and Xbox 360.",
          EngineID = "CryEngine3",
          DeveloperID = "crytek",
          SteamID = 108800,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2011, Month = 3, Day = 22}
          ]
        },
        new Game {
          GameID = "cs16",
          Platforms = [Platform.PC],
          Name = "Counter-Strike 1.6",
          Description = "The classic version of Counter-Strike that defined competitive FPS gaming. Features tactical gameplay between terrorists and counter-terrorists.",
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          DeveloperID = "valve-software",
          SteamID = 10,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 5 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/cs",
            GameDirectory = "cstrike"
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2000, Month = 11, Day = 8},
            new ReleaseDate{Year = 2003, Month = 9, Day = 12, Region = Region.Worldwide, ReleaseVersion = ReleaseVersion.SteamRelease},
          ]
        },
        new Game {
          GameID = "csx",
          Platforms = [Platform.PC],
          Name = "Counter-Strike: Xbox",
          Description = "Counter-Strike was released on Xbox in 2005.",
          EngineID = "goldsrc",
          DeveloperID = "valve-software",
          IsPlayable = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1, 5 },
          ReleaseDates = [
            new ReleaseDate{Year = 2003, Month = 11, Day = 18, Region = Region.NA},
            new ReleaseDate{Year = 2003, Month = 12, Day = 5, Region = Region.EU},
          ]
        },
        new Game {
          GameID = "cscz",
          Platforms = [Platform.PC],
          Name = "Counter-Strike: CZ",
          Description = "Counter-Strike: Condition Zero is a spin-off of goldsrc Counter-Strike, featuring single-player missions and additional multiplayer content.",
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          DeveloperID = "valve-software",
          SteamID = 80,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1, 5 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/cscz",
            GameDirectory = "czero"
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2004, Month = 3, Day = 23},
          ]
        },
        new Game {
          GameID = "css",
          Platforms = [Platform.PC],
          Name = "Counter-Strike: Source",
          Description = "Counter-Strike: Source was released in 2004 as a paid title and converted to free to play, then replaced by CS2.",
          EngineID = "source",
          DeveloperID = "valve-software",
          SteamID = 240,
          IsPlayable = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 5 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/css",
            GameDirectory = "cstrike"
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2004, Month = 11, Day = 18},
          ]
        },
        new Game {
          GameID = "csgo",
          Platforms = [Platform.PC],
          Name = "Counter-Strike: GO",
          Description = "Counter-Strike: Global Offensive was released in 2012 as a paid title and converted to free to play, then replaced by CS2.", 
          EngineID = "source",
          DeveloperID = "valve-software",
          SteamID = 4465480,
          IsPlayable = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 2, 5 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/csgo",
            GameDirectory = "csgo"
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2012, Month = 8, Day = 21},
          ]
        },
        new Game {
          GameID = "cs2",
          Platforms = [Platform.PC],
          Name = "Counter-Strike 2",
          Description = "Counter-Strike: Global Offensive was released in 2012 as a paid title and converted to free to play, then replaced by CS2." + 
            " Counter-Strike 2 is the latest iteration of the Counter-Strike series, built on the Source 2 engine.",
          EngineID = "source2",
          DeveloperID = "valve-software",
          SteamID = 730,
          IsFree = true,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 2, 5 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/cs2"
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2023, Month = 9, Day = 27, Region = Region.Worldwide, ReleaseVersion = ReleaseVersion.ReRelease},
            new ReleaseDate{Year = 2025, Region = Region.Worldwide, ReleaseVersion = ReleaseVersion.LatestUpdate}
          ]
        },
        new Game {
          GameID = "crazytaxi",
          Platforms = [Platform.Dreamcast],
          Name = "Crazy Taxi",
          Description = "Crazy Taxi is a racing game developed by Sega.",
          DeveloperID = "sega",
          EngineID = "NAOMI",
          PlayWith = new List<int> { 1 },
          Genre = Genre.Racing,
          ReleaseDates = [
            new ReleaseDate{Year = 1999, Month = 2, Platform = Platform.Dreamcast, Region = Region.Worldwide},
          ]
        },
        new Game {
          GameID = "crazytaxi2",
          Platforms = [Platform.Dreamcast],
          Name = "Crazy Taxi 2",
          Description = "Crazy Taxi 2 is a racing game developed by Sega.",
          DeveloperID = "sega",
          EngineID = "NAOMI",
          PlayWith = new List<int> { 1 },
          Genre = Genre.Racing,
          ReleaseDates = [
            new ReleaseDate{Year = 2002, Month = 2, Platform = Platform.Dreamcast, Region = Region.Worldwide},
          ]
        },
        new Game {
          GameID = "crazytaxi3",
          Platforms = [Platform.Dreamcast],
          Name = "Crazy Taxi 3: High Roller",
          Description = "Crazy Taxi 3: High Roller is a racing game developed by Sega.",
          DeveloperID = "sega",
          EngineID = "Chihiro",
          PlayWith = new List<int> { 1 },
          Genre = Genre.Racing,
          ReleaseDates = [
            new ReleaseDate{Year = 2004, Month = 2, Platform = Platform.Dreamcast, Region = Region.Worldwide},
          ]
        },
        new Game {
          GameID = "customtf",
          Platforms = [Platform.PC],
          Name = "CustomTF",
          IsTeamFortress = true,
          Description = "CustomTF allows for co-op and pub gameplay with customizable classes which you choose within a budget of money for equipment. CustomTF is played in a weekly pub game every Saturday at 7 pm EST on gamehost2.tastyspleen.net:27507",
          ModForGameID = "quake1",
          EngineID = "idtech2",
          IsOpenSource = true,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 1996},
          ]
        },
        new Game {
          GameID = "darkmessiah",
          Platforms = [Platform.PC],
          Name = "Dark Messiah of Might & Magic",
          Description = "A fantasy action-RPG, the Xbox version used SDK2007.",
          SteamID = 2130,
          ModForGameID = "sdk2006",
          EngineID = "source",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/messiah",
            GameDirectory = "mm",
            MasterServerKey = "DarkMessiah",
            NoBackgroundService = true
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2006, Month = 10, Day = 25}
          ]
        },
        new Game {
          GameID = "ds",
          Platforms = [Platform.PC],
          Name = "Darkstalkers",
          Description = "Darkstalkers is a fighting game developed by Capcom.",
          DeveloperID = "capcom",
          EngineID = "CPS-2",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 1994, Month = 7, Day = 5}
          ]
        },
        new Game {
          GameID = "deadlock",
          Platforms = [Platform.PC],
          Name = "Deadlock",
          Description = "Valve's latest title, still in development, is a MOBA with hero shooter mechanics.",
          DeveloperID = "valve-software",
          SteamID = 1422450,
          EngineID = "source2",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          IsReleased = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 6 },
          ReleaseDates = []
        },
        new Game {
          GameID = "deusex",
          Platforms = [Platform.PC],
          Name = "Deus Ex",
          Description = "Deus Ex is a first-person shooter game developed by Ion Storm.",
          EngineID = "unreal",
          DeveloperID = "ion-storm",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2000, Month = 6, Day = 23, Region = Region.Worldwide}
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "333networks",
            QueryProtocol = "GameSpy",
          }
        },
        new Game {
          GameID = "deusexcoop",
          Platforms = [Platform.PC],
          Name = "Deus Ex (Hans Coop mod)",
          Description = "Coop mod supported on 333networks.",
          ModForGameID = "deusex",
          EngineID = "unreal",
          DeveloperID = "hans",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = true,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "333networks",
            QueryProtocol = "GameSpy",
            MasterGameName = "hx"
          }
        },
        new Game {
          GameID = "deusexinvisiblewar",
          Platforms = [Platform.PC],
          Name = "Deus Ex: Invisible War",
          Description = "Deus Ex: Invisible War is a first-person shooter game developed by Ion Storm.",
          EngineID = "unreal2",
          DeveloperID = "ion-storm",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2003, Month = 12, Day = 2, Region = Region.NA},
            new ReleaseDate{Year = 2004, Month = 3, Day = 5, Region = Region.EU},
          ]
        },
        new Game {
          GameID = "diabotical",
          Platforms = [Platform.PC],
          Name = "Diabotical",
          Description = "Diabotical is an original arena shooter using mechanics from Quake 3 and Unreal Tournament.",
          DeveloperID = "the-gd-studio",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2020, Month = 9, Day = 3}
          ]
        },
        new Game {
          GameID = "diprip",
          Platforms = [Platform.PC],
          Name = "D.I.P.R.I.P. Warm Up",
          Description = "",
          SteamID = 17530,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/diprip"
          }
        },
        new Game {
          GameID = "dirtybomb",
          Platforms = [Platform.PC],
          Name = "Dirty Bomb",
          Description = "Dirty Bomb is an original IP from Splash Damage Studios, the creators of Enemy Territory."
            + " The game features modern class-based gameplay on progressive mixed-objective maps with 23 playable 'mercs' filling five roles: medic, engineer, assault, fire support, and recon."
            + " No longer actively developed, the game is now completely free on Steam and as of 2025 still has consistently full 8v8 pubs.",
          DeveloperID = "splash-damage",
          EngineID = "unreal3",
          SteamID = 333930,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2015, Month = 6, Day = 1},
            new ReleaseDate{Year = 2022, Region = Region.Worldwide, ReleaseVersion = ReleaseVersion.LatestUpdate}
          ]
        },
        new Game {
          GameID = "dmc",
          Platforms = [Platform.PC],
          Name = "Deathmatch Classic",
          Description = "Deathmatch Classic was Valve's port of QuakeWorld Deathmatch to the goldsrc engine.",
          SteamID = 40,
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/dmc",
            GameDirectory = "dmc"
          }
        },
        new Game {
          GameID = "dmcr",
          Platforms = [Platform.PC],
          Name = "Deathmatch Classic: Refragged",
          Description = "Deathmatch Classic was Valve's port of QuakeWorld Deathmatch to the goldsrc engine."
            + "Deathmatch Classic: Refragged is a source mod which extends this legacy to the the Half-Life 2 engine.",
          ModForGameID = "halflife2",
          EngineID = "source",
          DeveloperID = "coaxion",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsReleased = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = []
        },
        new Game {
          GameID = "dod",
          Platforms = [Platform.PC],
          Name = "Day of Defeat",
          Description = "A World War II first-person shooter that was originally a mod and later became a commercially released game.",
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          DeveloperID = "valve-software",
          SteamID = 30,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 6 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/dod",
            GameDirectory = "dod"
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2003, Month = 5, Day = 1, Region = Region.Worldwide, ReleaseVersion = ReleaseVersion.SteamRelease},
          ]
        },
        new Game {
          GameID = "dods",
          Platforms = [Platform.PC],
          Name = "Day of Defeat: Source",
          Description = "Day of Defeat: Source is a source mod which extends the legacy of Day of Defeat to the Half-Life 2 engine.",
          ModForGameID = "halflife2",
          EngineID = "source",
          DeveloperID = "valve-software",
          SteamID = 300,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 6 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/dods",
            GameDirectory = "dod"
          }
        },
        new Game {
          GameID = "dcop",
          Platforms = [Platform.PC],
          Name = "DCOP",
          Description = "DCOP is a full motion video lightgun game available on Steam.",
          SteamID = 2542320,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Lightgun,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2023, Month = 10, Day = 20}
          ]
        },
        new Game {
          GameID = "deadcontainment",
          Platforms = [Platform.PC],
          Name = "Dead Containment",
          Description = "Dead Containment is an on-rails lightgun game available on Steam with online play.",
          SteamID = 1302230,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.Lightgun,
          PlayWith = new List<int> { 0, 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2022, Month = 10, Day = 21}
          ]
        },
        new Game {
          GameID = "dinod-day",
          Platforms = [Platform.PC],
          Name = "Dino D-Day",
          Description = "",
          EngineID = "source",
          SteamID = 70000,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/dino"
          }
        },
        new Game {
          GameID = "doom",
          Platforms = [Platform.PC],
          Name = "Doom and Doom 2",
          Description = "Doom and Doom 2 are now sold as a combined package on Steam including the original expansions and new episodes.",
          EngineID = "idtech1",
          DeveloperID = "id-software",
          SteamID = 2280,
          IsFree = true,
          IsPaid = true,
          IsOpenSource = true,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1993, Month = 12, Day = 10},
            new ReleaseDate{Year = 2024, Month = 8, Day = 8, Region = Region.Worldwide, ReleaseVersion = ReleaseVersion.ReRelease},
            new ReleaseDate{Year = 2025, Region = Region.Worldwide, ReleaseVersion = ReleaseVersion.LatestUpdate}
          ]
        },
        new Game {
          GameID = "doom2016",
          Platforms = [Platform.PC],
          Name = "Doom 2016",
          Description = "Doom 2016 is a first-person shooter game developed by id Software.",
          EngineID = "idtech6",
          DeveloperID = "id-software",
          SteamID = 379720,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2016, Month = 5, Day = 13},
          ]
        },
        new Game {
          GameID = "doom3",
          Platforms = [Platform.PC],
          Name = "Doom 3",
          Description = "2004's Doom 3, the Resurrection of Evil expansion, and the 2012 remaster Doom 3: BFG Edition are now sold as a combined package"
            + " on Steam. This game holds up well as a horror FPS classic and is playable on VR headsets.",
          EngineID = "idtech4",
          DeveloperID = "id-software",
          SteamID = 208200,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = true,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2004, Month = 9, Day = 30},
            new ReleaseDate{Year = 2012, Region = Region.Worldwide, ReleaseVersion = ReleaseVersion.ReRelease},
            new ReleaseDate{Year = 2025, Region = Region.Worldwide, ReleaseVersion = ReleaseVersion.LatestUpdate}
          ]
        },
        new Game {
          GameID = "doomdarkages",
          Platforms = [Platform.PC],
          Name = "Doom: The Dark Ages",
          Description = "Doom: The Dark Ages is a first-person shooter game developed by id Software and is the most recent installment in the Doom series.",
          EngineID = "idtech8",
          DeveloperID = "id-software",
          SteamID = 3017860,
          IsReleased = false,
          IsPlayable = true,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2025, Month = 5, Day = 15},
          ]
        },
        new Game {
          GameID = "doometernal",
          Platforms = [Platform.PC],
          Name = "Doom Eternal",
          Description = "Doom Eternal is a first-person shooter game developed by id Software.",
          EngineID = "idtech7",
          DeveloperID = "id-software",
          SteamID = 782330,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2020, Month = 3, Day = 20},
          ]
        },
        new Game {
          GameID = "dab",
          Platforms = [Platform.PC],
          Name = "Double Action: Boogaloo",
          Description = "",
          EngineID = "source",
          SteamID = 317360,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/dab",
            GameDirectory = "dab"
          }
        },
        new Game {
          GameID = "duke3d",
          Platforms = [Platform.PC],
          Name = "Duke Nukem 3D",
          Description = "Duke Nukem 3D is a first-person shooter set in a post-apocalyptic 2007.",
          EngineID = "build",
          DeveloperID = "apogee-software",
          IsFree = true,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          SettingYear = 2007,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1996, Month = 1, Day = 29}
          ]
        },
        new Game {
          GameID = "dnf",
          Platforms = [Platform.PC],
          Name = "Duke Nukem Forever",
          Description = "Duke Nukem Forever is a first-person shooter game developed by 3D Realms.",
          EngineID = "unreal",
          DeveloperID = "3d-realms",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2011, Month = 6, Day = 10, Region = Region.EU},
            new ReleaseDate{Year = 2011, Month = 6, Day = 14, Region = Region.NA},
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "333networks",
            QueryProtocol = "GameSpy",
          }
        },
        new Game {
          GameID = "dusk",
          Platforms = [Platform.PC],
          Name = "Dusk",
          Description = "Dusk is a modern 'Boomer Shooter' emulating classic 90s Build Engine titles.",
          EngineID = "unity",
          DeveloperID = "david-szymanski",
          SteamID = 519860,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2018, Month = 12, Day = 10, Region = Region.Worldwide},
          ]
        },
        new Game {
          GameID = "dystopia",
          Platforms = [Platform.PC],
          Name = "Dystopia",
          Description = "",
          EngineID = "source",
          SteamID = 17580,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/dys",
            GameDirectory = "dys"
          }
        },
       new Game {
          GameID = "dota2",
          Platforms = [Platform.PC],
          Name = "Dota 2",
          Description = "Dota 2 is a free-to-play multiplayer online battle arena (MOBA) game that evolved from the Warcraft III mod Defense of the Ancients.",
          EngineID = "source2",
          DeveloperID = "valve-software",
          SteamID = 570,
          IsFree = true,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.MOBA,
          PlayWith = new List<int> { 0,5 },
          ReleaseDates = [
            new ReleaseDate{Year = 2013, Month = 7, Day = 9},
          ]
        },
        new Game {
          GameID = "drakan",
          Platforms = [Platform.PC],
          Name = "Drakan: Order of the Flame",
          Description = "Drakan: Order of the Flame is an action-adventure video game developed by Surreal Software and published by Psygnosis in 1999.",
          EngineID = "riot",
          DeveloperID = "surreal-software",
          IsFree = true,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.TPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1999, Month = 8, Day = 20}
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "333networks",
            QueryProtocol = "GameSpy",
          }
        },
        new Game {
          GameID = "drakan2",
          Platforms = [Platform.PC],
          Name = "Drakan: The Ancients' Gates",
          Description = "Drakan: The Ancients' Gates is a 2002 action-adventure video game developed by Surreal Software and published by Sony Computer Entertainment for the PlayStation 2. It is the sequel to Surreal Software's 1999 Windows game Drakan: Order of the Flame.",
          EngineID = "riot",
          DeveloperID = "surreal-software",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.TPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2002, Month = 1, Day = 29}
          ]
        },
        new Game {
          GameID = "eleven",
          Platforms = [Platform.PC],
          Name = "Eleven",
          Description = "Eleven is an accurate and competitive table tennis game for VR hardware.",
          IsFree = false,
          IsPaid = true,
          SteamID = 488310,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.Sports,
          PlayWith = new List<int> { 0, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2016, Month = 6, Day = 20},
          ]
        },
        new Game {
          GameID = "esf",
          Platforms = [Platform.PC],
          Name = "Earth's Special Forces",
          Description = "A Dragon Ball Z mod for Half-Life featuring unique combat mechanics.",
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          SteamID = 70,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/esf",
            GameDirectory = "esf",
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2000}
          ]
        },
        new Game {
            GameID = "ee",
            Platforms = [Platform.PC],
            Name = "Empire Earth",
            Description = "Real-time strategy game whose campaigns run from the Stone Age to a fictional future. The Art of Conquest expansion adds the Roman and Pacific campaigns. Dated scenarios are on the years timeline.",
            DeveloperID = "stainless-steel-studios",
            Genre = Genre.RTS,
            Age = AgeAppropriateness.Middle,
            IsFree = false,
            IsPaid = true,
            IsOpenSource = false,
            PlayWith = new List<int> { 1 },
            ReleaseDates = [ new ReleaseDate { Year = 2001, Month = 11, Day = 12 } ]
        },
        new Game {
            GameID = "ee2",
            Platforms = [Platform.PC],
            Name = "Empire Earth II",
            Description = "Real-time strategy sequel. Campaigns cover Korea, Germany, and the United States, with Egyptian, Russian, and Maasai campaigns in The Art of Supremacy. Dated scenarios are on the years timeline.",
            DeveloperID = "mad-doc-software",
            Genre = Genre.RTS,
            Age = AgeAppropriateness.Middle,
            IsFree = false,
            IsPaid = true,
            IsOpenSource = false,
            PlayWith = new List<int> { 1 },
            ReleaseDates = [ new ReleaseDate { Year = 2005, Month = 4, Day = 26 } ]
        },
        new Game {
          GameID = "empires",
          Platforms = [Platform.PC],
          Name = "Empires",
          Description = "FPS and RTS hybrid source mod.",
          ModForGameID = "sdk2013",
          EngineID = "source",
          SteamID = 17740,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/empires"
          }
        },
        new Game {
          GameID = "et",
          Platforms = [Platform.PC],
          Name = "Enemy Territory",
          Description = "Wolfenstein: Enemy Territory is a free multiplayer first-person shooter game developed by Splash Damage and"
            + " published by Activision. Originally intended as an expansion pack for Return to Castle Wolfenstein, it was released as a standalone game"
            + " in 2003. The game features objective-based gameplay with two teams: Axis and Allies, each with unique classes and abilities."
            + " The game is now open source and maintained by the community through ET: Legacy.",
          EngineID = "idtech3",
          DeveloperID = "splash-damage",
          SteamID = 1873030,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = true,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "ETLegacy",
            QueryProtocol = "IdTech3",
            MasterProtocols = "84"
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2003, Month = 5, Day = 29},
            new ReleaseDate{Year = 2022, Month = 5, Day = 19, Region = Region.Worldwide, ReleaseVersion = ReleaseVersion.SteamRelease}
          ]
        },
        new Game {
          GameID = "etf",
          Platforms = [Platform.PC],
          Name = "Enemy Territory Fortress",
          IsTeamFortress = true,
          Description = "ETF is a port of Q3F to Enemy Territory. This game is currently playable though no one is playing that I know of.",
          ModForGameID = "et",
          EngineID = "idtech3",
          IsOpenSource = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2003},
          ]
        },
        new Game {
          GameID = "entropyzero",
          Platforms = [Platform.PC],
          Name = "Entropy : Zero",
          Description = "Be the bad guy in this modification for Half-Life 2 : Episode 2 and step into the boots of a stranded Metrocop, left for dead in the abandoned City 10.",
          SteamID = 714070,
          EngineID = "source",
          DeveloperID = "breadman",
          IsOpenSource = true,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2017, Month = 10, Day = 10}
          ],
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/ez",
          }
        },
        new Game {
          GameID = "epoch",
          Platforms = [Platform.PC],
          Name = "Epoch",
          Description = "Epoch is a cover-based lightgun game developed by Epoch Games.",
          SteamID = 270510,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Lightgun,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2014, Month = 6, Day = 5}
          ]
        },
        new Game {
          GameID = "eternalsilence",
          Platforms = [Platform.PC],
          Name = "Eternal Silence",
          Description = "FPS and space combat mod for Half-Life 2.",
          ModForGameID = "sdk2006",
          EngineID = "source",
          SteamID = 215,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/es",
            GameDirectory = "Eternal-Silence"
          }
        },
        new Game {
          GameID = "eye",
          Platforms = [Platform.PC],
          Name = "E.Y.E: Divine Cybermancy",
          Description = "",
          EngineID = "source",
          SteamID = 91700,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/eye"
          }
        },
        new Game {
          GameID = "farCry",
          Platforms = [Platform.PC],
          Name = "Far Cry",
          Description = "Far Cry is a first-person shooter game developed by Crytek for PC.",
          EngineID = "CryEngine1",
          DeveloperID = "crytek",
          SteamID = 2004,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2004, Month = 3, Day = 3}
          ]
        },
        new Game {
          GameID = "farCryInstincts",
          Platforms = [Platform.PC],
          Name = "Far Cry Instincts",
          Description = "Far Cry Instincts is a first-person shooter game for the XBox.",
          EngineID = "CryEngine1",
          DeveloperID = "crytek",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2005, Month = 3, Day = 3}
          ]
        },
        new Game {
          GameID = "farCryInstinctsEvolution",
          Platforms = [Platform.PC],
          Name = "Far Cry Instincts: Evolution",
          Description = "Far Cry Instincts: Evolution is a first-person shooter game for the XBox.",
          EngineID = "CryEngine1",
          DeveloperID = "crytek",
          SteamID = 2006,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2006, Month = 3, Day = 3}
          ]
        },
        new Game {
          GameID = "farCryInstinctsPredator",
          Platforms = [Platform.PC],
          Name = "Far Cry Instincts: Predator",
          Description = "Far Cry Instincts: Predator is a first-person shooter game for the XBox 360.",
          EngineID = "CryEngine1",
          DeveloperID = "crytek",
          SteamID = 2007,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2007, Month = 3, Day = 3}
          ]
        },
        new Game {
          GameID = "farCryVengeance",
          Platforms = [Platform.PC],
          Name = "Far Cry Vengeance",
          Description = "Far Cry Vengeance is a first-person shooter game for the Wii.",
          EngineID = "CryEngine1",
          DeveloperID = "crytek",
          SteamID = 2008,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2008, Month = 3, Day = 3}
          ]
        },
        new Game {
          GameID = "paradiseLost",
          Platforms = [Platform.PC],
          Name = "Paradise Lost",
          Description = "Paradise Lost is a rail shooter arcade game port of Far Cry: Instincts.",
          EngineID = "CryEngine1",
          DeveloperID = "crytek",
          SteamID = 2009,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Lightgun,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2009, Month = 3, Day = 3}
          ]
        },
        new Game {
          GameID = "farCry2",
          Platforms = [Platform.PC],
          Name = "Far Cry 2",
          Description = "Far Cry 2 is a first-person shooter game developed by Ubisoft.",
          EngineID = "Dunia",
          DeveloperID = "ubisoft",
          SteamID = 2010,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2008, Month = 3, Day = 3}
          ]
        },
        new Game {
          GameID = "farCry3",
          Platforms = [Platform.PC],
          Name = "Far Cry 3",
          Description = "Far Cry 3 is a first-person shooter game developed by Ubisoft.",
          EngineID = "Dunia2",
          DeveloperID = "ubisoft",
          SteamID = 2011,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2012, Month = 3, Day = 3}
          ]
        },
        new Game {
          GameID = "farCry3BloodDragon",
          Platforms = [Platform.PC],
          Name = "Far Cry 3: Blood Dragon",
          Description = "Far Cry 3: Blood Dragon is a first-person shooter game developed by Ubisoft.",
          EngineID = "Dunia2",
          DeveloperID = "ubisoft",
          SteamID = 2012,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2013, Month = 3, Day = 3}
          ]
        },
        new Game {
          GameID = "farCry4",
          Platforms = [Platform.PC],
          Name = "Far Cry 4",
          Description = "Far Cry 4 is a first-person shooter game developed by Ubisoft.",
          EngineID = "Dunia2",
          DeveloperID = "ubisoft",
          SteamID = 2013,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2014, Month = 3, Day = 3}
          ]
        },
        new Game {
          GameID = "farCryPrimal",
          Platforms = [Platform.PC],
          Name = "Far Cry Primal",
          Description = "Far Cry Primal is set in the Stone Age, around 10,000 BC.",
          EngineID = "Dunia2",
          DeveloperID = "ubisoft",
          SteamID = 2015,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          SettingYear = -10000,
          Age = AgeAppropriateness.Middle,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2016, Month = 3, Day = 3}
          ]
        },
        new Game {
          GameID = "farCry5",
          Platforms = [Platform.PC],
          Name = "Far Cry 5",
          Description = "Far Cry 5 is a first-person shooter game developed by Ubisoft.",
          EngineID = "Dunia2",
          DeveloperID = "ubisoft",
          SteamID = 2017,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2018, Month = 3, Day = 3}
          ]
        },
        new Game {
          GameID = "farCryNewDawn",
          Platforms = [Platform.PC],
          Name = "Far Cry New Dawn",
          Description = "Far Cry New Dawn is a first-person shooter game developed by Ubisoft.",
          EngineID = "Dunia2",
          DeveloperID = "ubisoft",
          SteamID = 2019,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          ReleaseDates = [
            new ReleaseDate{Year = 2020, Month = 3, Day = 3}
          ]
        },
        new Game {
          GameID = "farCryVR",
          Platforms = [Platform.PC],
          Name = "Far Cry VR: Dive Into Insanity",
          Description = "Far Cry VR: Dive Into Insanity is a first-person shooter game developed by Ubisoft.",
          EngineID = "Dunia2",
          DeveloperID = "ubisoft",
          SteamID = 2021,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          ReleaseDates = [
            new ReleaseDate{Year = 2021, Month = 3, Day = 3}
          ]
        },
        new Game {
          GameID = "farCry6",
          Platforms = [Platform.PC],
          Name = "Far Cry 6",
          Description = "Far Cry 6 is a first-person shooter game developed by Ubisoft.",
          EngineID = "Dunia2",
          DeveloperID = "ubisoft",
          SteamID = 2022,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          ReleaseDates = [
            new ReleaseDate{Year = 2022, Month = 3, Day = 3}
          ]
        },
        new Game {
          GameID = "fightingforce",
          Platforms = [Platform.PC],
          Name = "Fighting Force",
          Description = "Fighting Force is a Third Person adventure game developed by Core Design on the Tomb Raider Engine and released for Windows and PlayStation 1, soon releasing on Steam.",
          DeveloperID = "core-design",
          EngineID = "tombraider",
          SteamID = 3504580,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          Genre = Genre.Adventure,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1997, Month = 11, Day = 5}
          ]
        },
        new Game {
          GameID = "firearms",
          Platforms = [Platform.PC],
          Name = "Firearms",
          ModForGameID = "halflife",
          Description = "Western-themed half-life mod.",
          EngineID = "goldsrc",
          SteamID = 70,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/hl",
            GameDirectory = "firearms"
          }
        },
        new Game {
          GameID = "firearmssource",
          Platforms = [Platform.PC],
          Name = "Firearms: Source",
          Description = "Source engine sequel to Firearms.",
          ModForGameID = "halflife2",
          EngineID = "source",
          SteamID = 218,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/fas",
            GameDirectory = "fas"
          }
        },
        new Game {
          GameID = "fistfuloffrags",
          Platforms = [Platform.PC],
          Name = "Fistful of Frags",
          Description = "",
          ModForGameID = "sdk2013",
          EngineID = "source",
          SteamID = 265630,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/fof"
          }
        },
        new Game {
          GameID = "fortnite",
          Platforms = [Platform.PC],
          Name = "Fortnite",
          Description = "Fortnite is a 2017 online video game and game platform developed and released by Epic Games originally on Unreal Engine 3.",
          EngineID = "unreal5",
          DeveloperID = "epic-games",
          SteamID = 1203400,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2017, Month = 7, Day = 25}
          ]
        },
        new Game {
          GameID = "ff",
          Platforms = [Platform.PC],
          Name = "Fortress Forever",
          IsTeamFortress = true,
          Description = "Fortress Forever is a mod for the Source engine that iterated the Team Fortress Classic style gameplay.",
          ModForGameID = "sdk2006",
          EngineID = "source",
          DeveloperID = "fortress-forever-team",
          SteamID = 253530,
          IsOpenSource = true,
          IsFree = true,
          IsPaid = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 4 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/ff"
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2007}
          ]
        },
        new Game {
          GameID = "fortressone",
          Platforms = [Platform.PC],
          Name = "FortressOne",
          IsTeamFortress = true,
          Description = "FortressOne is a free and open source mod for QuakeWorld that brings Team Fortress to the modern era.",
          ModForGameID = "quake1",
          EngineID = "idtech2",
          IsOpenSource = true,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 4 },
          ReleaseDates = [
            new ReleaseDate{Year = 2019},
            new ReleaseDate{Year = 2024, Region = Region.Worldwide, ReleaseVersion = ReleaseVersion.LatestUpdate}
          ]
        },
        new Game {
          GameID = "flf",
          Platforms = [Platform.PC],
          Name = "Frontline Force",
          Description = "A team-oriented first person shooter mod in which players are divided into 2 teams: Attackers and Defenders.",
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          SteamID = 70,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/flf",
            GameDirectory = "frontline",
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2001}
          ]
        },
        new Game {
          GameID = "ganggarrison2",
          Platforms = [Platform.PC],
          Name = "Gang Garrison 2",
          IsTeamFortress = true,
          Description = "A free 2D demake of Team Fortress 2, with the nine classes and team modes in an 8-bit multiplayer game.",
          DeveloperID = "faucet-software",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = true,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2008},
          ]
        },
        new Game {
          GameID = "gmod",
          Platforms = [Platform.PC],
          Name = "Garry's Mod",
          Description = "Source engine sandbox game.",
          DeveloperID = "facepunch-studios",
          EngineID = "source",
          IsFree = false,
          IsPaid = true,
          SteamID = 4000,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/gmod",
            GameDirectory = "garrysmod"
          }
        },
        new Game {
          GameID = "gmod9",
          Platforms = [Platform.PC],
          Name = "Garry's Mod v9",
          Description = "",
          ModForGameID = "halflife2",
          EngineID = "source",
          SteamID = 215,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/gmod",
            GameDirectory = "gmod9",
            NoBackgroundService = true
          }
        },
        new Game {
          GameID = "gladius",
          Platforms = [Platform.PC],
          Name = "Gladius",
          Description = "PS2, Xbox, Gamecube tactical role-playing game about gladiators.",
          DeveloperID = "lucasarts", 
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          SettingYear = 180,
          Genre = Genre.RPG,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2003, Month = 10, Day = 28, Region = Region.NA},
            new ReleaseDate{Year = 2003, Month = 11, Day = 28, Region = Region.EU},
          ]
        },

        new Game {
          GameID = "globalops",
          Platforms = [Platform.PC],
          Name = "Global Operations",
          Description = "Global Operations is a first-person shooter game developed by Barking Dog Studios.",
          EngineID = "unreal",
          DeveloperID = "barking-dog-studios",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2002, Month = 3, Day = 25, Region = Region.NA},
            new ReleaseDate{Year = 2002, Month = 5, Day = 10, Region = Region.EU},
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "333networks",
            QueryProtocol = "GameSpy",
          }
        },
        new Game {
          GameID = "goldeneyesource",
          Platforms = [Platform.PC],
          Name = "Golden Eye: Source",
          Description = "A source mod that recreates the original GoldenEye 007 game.",
          SteamID = 218,
          ModForGameID = "sdk2007",
          EngineID = "source",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/ges",
            GameDirectory = "gesource"
          }
        },
        new Game {
          GameID = "gunmanchronicles",
          Platforms = [Platform.PC],
          Name = "Gunman Chronicles",
          Description = "",
          ModForGameID = "halflife2",
          SteamID = 220,
          EngineID = "source",
          Genre = Genre.FPS,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/gunman"
          }
        },
        new Game {
          GameID = "halflife",
          Platforms = [Platform.PC],
          Name = "Half-Life",
          Description = "Half-Life set the bar for action adventure first person shooters.",
          EngineID = "goldsrc",
          DeveloperID = "valve-software",
          SteamID = 70,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/hl",
            GameDirectory = "valve",
          },
          ReleaseDates = [
            new ReleaseDate{Year = 1998, Month = 11, Day = 19, Region = Region.NA, ReleaseVersion = ReleaseVersion.FullGame},
            new ReleaseDate{Year = 1998, Month = 11, Day = 27, Region = Region.EU, ReleaseVersion = ReleaseVersion.FullGame}, 
            new ReleaseDate{Year = 2000, Month = 7, Day = 14, Region = Region.Asia, ReleaseVersion = ReleaseVersion.FullGame},
            new ReleaseDate{Year = 2024, Region = Region.Worldwide, ReleaseVersion = ReleaseVersion.LatestUpdate}
          ]
        },
        new Game {
          GameID = "halflife2",
          Platforms = [Platform.PC],
          Name = "Half-Life 2",
          Description = "Half-Life 2 raised the bar for action adventure first person shooters. At the time of its release it was considered"
            + " one of the best games ever made. It still holds up well today although the remaster 'Black Mesa' offers a more modern experience."
            + " Half-life 2 on Steam now includes the original expansions Episode 1 and Episode 2, as well as the deleted scene 'Lost Coast'."
            + " This is an absolute must play title and can be purchased as a standalone title, part of the Orange Box, The Half-Life Collection,"
            + " or as part of the Valve Complete Pack, which includes all of Valve's early titles. These bundles go on sale during most Steam sales."
            + " Watch steamDB for sales.",
          EngineID = "source",
          DeveloperID = "valve-software",
          SteamID = 220,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2004, Month = 11, Day = 16},
          ]
        },
        new Game {
          GameID = "halflife2deathmatch",
          Platforms = [Platform.PC],
          Name = "Half-Life 2: Deathmatch",
          Description = "The multiplayer mode of Half-Life 2 has always been a separate title on Steam and is included with the purchase of Half-Life 2.",
          SteamID = 320,
          ModForGameID = "halflife2",
          EngineID = "source",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/hl2"
          }
        },
        new Game {
          GameID = "halflifeadrenalinegamer",
          Platforms = [Platform.PC],
          Name = "Half-Life: Adrenaline Gamer",
          Description = "Fan made pro-mod for Half-Life deathmatch.",
          SteamID = 70,
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/ag",
            GameDirectory = "ag"
          }
        },
        new Game {
          GameID = "halflifeopposingforce",
          Platforms = [Platform.PC],
          Name = "Half-Life: Opposing Force",
          Description = "Multiplayer deathmatch component of the Half-Life expansion pack Opposing Force.",
          SteamID = 50,
          ModForGameID = "halflife",
          EngineID = "goldsrc", 
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/op4",
            GameDirectory = "gearbox"
          }
        },
        new Game {
          GameID = "halflifeopposingforcectf",
          Platforms = [Platform.PC],
          Name = "Half-Life: Opposing Force CTF",
          Description = "The CTF mode of Half-Life: Opposing Force expansion.",
          SteamID = 70,
          ModForGameID = "halflife",  
          EngineID = "goldsrc",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/op4ctf",
            GameDirectory = "OpForCTF"
          }
        },
        new Game {
          GameID = "halfliferally",
          Platforms = [Platform.PC],
          Name = "Half-Life: Rally",
          Description = "Half-Life: Rally is a first-person shooter game developed by Valve Software.",
          EngineID = "goldsrc",
          ModForGameID = "halflife",
          SteamID = 70,
          IsOpenSource = true,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Sports,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/hl",
            GameDirectory = "hlrally",
          }
        },
        new Game {
          GameID = "halflifealyx",
          Platforms = [Platform.PC],
          Name = "Half-Life: Alyx",
          Description = "Half-Life: Alyx is a virtual reality first-person shooter set between Half-Life and Half-Life 2.",
          EngineID = "source2",
          DeveloperID = "valve-software",
          SteamID = 546560,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2020, Month = 3, Day = 23},
          ]
        },
        new Game {
          GameID = "halflifeabsolutezero",
          Platforms = [Platform.PC],
          Name = "Half-Life: Absolute Zero",
          Description = "Half-Life: Absolute Zero is a fan-made modification that re-creates the original ideas and plans from the award-winning classic: Half-Life.",
          SteamID = 812440,
          EngineID = "goldsrc",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/hlaz"
          },
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2020, Month = 7, Day = 10}
          ]
        },
        new Game {
          GameID = "halflifearena",
          Platforms = [Platform.PC],
          Name = "Half-Life Arena",
          Description = "Welcome to Half-Life Arena, a mod that revamps Deathmatch of the original game into a small-scale, high intensity madness",
          SteamID = 3771220,
          EngineID = "goldsrc",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/hla"
          },
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2025, Month = 12, Day = 12}
          ]
        },
        new Game {
          GameID = "halfliferestored",
          Platforms = [Platform.PC],
          Name = "Half-Life: Restored",
          Description = "Previously known as Restore-Life, Half-Life: Restored is a fan made modification for Half-Life. This modification will stretch your Half-Life experience with unused, cut and retail version content from original game.",
          SteamID = 1283930,
          EngineID = "goldsrc",
          Genre = Genre.FPS,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          ReleaseDates = [
            new ReleaseDate{Year = 2020, Month = 7, Day = 1}
          ],
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/hlr",
            GameDirectory = "hlrestored",
          }
        },
        new Game {
          GameID = "halogoldsrc",
          Platforms = [Platform.PC],
          Name = "Halo: GoldSrc",
          Description = "Halo themed mod for Half-Life.",
          SteamID = 70,
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          Genre = Genre.FPS,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/halogs",
            GameDirectory = "halogs",
          }
        },
        new Game {
          GameID = "hatintime",
          Platforms = [Platform.PC],
          Name = "Hat in Time",
          Description = "Hat in Time is a 3D platformer with a unique hat-wearing mechanic.",
          DeveloperID = "gears-for-breakfast",
          Genre = Genre.Adventure,
          PlayWith = new List<int> { 1 , 2 },
          EngineID = "unreal3",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = true,
          ReleaseDates = [
            new ReleaseDate{Year = 2017, Month = 10, Day = 5}
          ]
        },

        new Game {
          GameID = "headcrabfrenzy",
          Platforms = [Platform.PC],
          Name = "Headcrab Frenzy!",
          Description = "",
          SteamID = 354900,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1, 2, 3, 4 },
          ReleaseDates = [
            new ReleaseDate{Year = 2015, Month = 8, Day = 20}
          ],
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/hc"
          }
        },
        new Game {
          GameID = "heavyfireafghanistan",
          Platforms = [Platform.PC],
          Name = "Heavy Fire: Afghanistan",
          Description = "Heavy Fire: Afghanistan is a lightgun game available on Steam.",
          SteamID = 305980,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1, 2, 3, 4 },
          ReleaseDates = [
            new ReleaseDate{Year = 2014, Month = 8, Day = 15}
          ]
        },
        new Game {
          GameID = "heavyfireshatteredspear",
          Platforms = [Platform.PC],
          Name = "Heavy Fire: Shattered Spear",
          Description = "Heavy Fire: Shattered Spear is a lightgun game available on Steam. It is a sequel to Heavy Fire: Afghanistan.",
          SteamID = 385600,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1, 2, 3, 4 },
          ReleaseDates = [
            new ReleaseDate{Year = 2015, Month = 10, Day = 23}
          ]
        },
        new Game {
          GameID = "hellletloose",
          Platforms = [Platform.PC],
          Name = "Hell Let Loose",
          Description = "A realistic World War II first-person shooter featuring large-scale battles.",
          DeveloperID = "black-matter",
          EngineID = "unreal4",
          SteamID = 686810,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2021, Month = 7, Day = 27}
          ]
        },
        new Game {
          GameID = "hellletloosevietnam",
          Platforms = [Platform.PC],
          Name = "Hell Let Loose: Vietnam",
          Description = "Hell Let Loose: Vietnam is an upcoming Vietnam War first-person shooter game.",
          DeveloperID = "black-matter",
          EngineID = "unreal5",
          SteamID = 3079210,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          IsPlayable = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2026 }
          ]
        },
        new Game {
          GameID = "heretic",
          Platforms = [Platform.PC],
          Name = "Heretic",
          Description = "Heretic is a first-person shooter game developed by Raven Software.",
          EngineID = "idtech1",
          DeveloperID = "raven-software",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1994, Month = 12, Day = 29, Region = Region.NA},
            new ReleaseDate{Year = 1996, Month = 3, Day = 22, Region = Region.NA},
            new ReleaseDate{Year = 1996, Month = 3, Day = 31, Region = Region.EU},
          ]
        },
        new Game {
          GameID = "heretic2",
          Platforms = [Platform.PC],
          Name = "Heretic 2",
          Description = "Heretic 2 is a first-person shooter game developed by Raven Software.",
          EngineID = "idtech3",
          DeveloperID = "raven-software",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1998, Month = 11, Day = 24, Region = Region.NA},
            new ReleaseDate{Year = 1998, Month = 12, Day = 4, Region = Region.EU},
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "333networks",
            QueryProtocol = "GameSpy",
          }
        },
        new Game {
          GameID = "hexen",
          Platforms = [Platform.PC],
          Name = "Hexen",
          Description = "Hexen is a first-person shooter game developed by Raven Software.",
          EngineID = "idtech1",
          DeveloperID = "raven-software",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1995, Month = 10, Day = 30, Region = Region.NA},
            new ReleaseDate{Year = 1996, Month = 3, Day = 22, Region = Region.EU},
          ]
        },
        new Game {
          GameID = "hiddensource",
          Platforms = [Platform.PC],
          Name = "Hidden: Source",
          Description = "",
          ModForGameID = "halflife2",
          EngineID = "source",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          SteamID = 215,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/hidden",
            GameDirectory = "hidden",
            NoBackgroundService = true
          }
        },
        new Game {
          GameID = "holdfast",
          Platforms = [Platform.PC],
          Name = "Holdfast: Nations at War",
          Description = "A multiplayer first-person shooter set during the Napoleonic Wars.",
          DeveloperID = "anvil-game-studios",
          EngineID = "unity",
          SteamID = 589290,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          SettingYear = 1805,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2017, Month = 12, Day = 19}
          ]
        },
        new Game {
          GameID = "homefront",
          Platforms = [Platform.PC],
          Name = "Homefront",
          Description = "A first-person shooter set in an alternate history where North Korea invades the United States.",
          DeveloperID = "kaos-studios",
          EngineID = "unreal3",
          SteamID = 55100,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          SettingYear = 2027,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2011, Month = 3, Day = 15}
          ]
        },
        new Game {
          GameID = "hostileintent",
          Platforms = [Platform.PC],
          Name = "Hostile Intent",
          Description = "Hostile Intent is a goldsrc mod featuring tactical round based gameplay similar to Counterstrike with some hardcore mechanics.",
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          SteamID = 70,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,  
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/hl",
            GameDirectory = "hi",
          }
        },
        new Game {
          GameID = "houseofthedeadremake",
          Platforms = [Platform.PC],
          Name = "The House of the Dead Remake",
          Description = "The House of the Dead Remake is a lightgun game available on Steam.",
          SteamID = 1694600,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Lightgun,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2022, Month = 4, Day = 28}
          ]
        },
        new Game {
          GameID = "houseofthedead2",
          Platforms = [Platform.Arcade, Platform.Dreamcast, Platform.PC, Platform.Wii],
          Name = "House of the Dead 2",
          Description = "House of the Dead 2 is a shooting game developed by Sega.",
          DeveloperID = "sega",
          Genre = Genre.Lightgun,
          EngineID = "NAOMI",
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 1998, Month = 11, Day = 20, Platform = Platform.Arcade, Region = Region.JP},
            new ReleaseDate{Year = 1998, Month = 12, Day = 19, Platform = Platform.Arcade, Region = Region.NA},
            new ReleaseDate{Year = 1999, Month = 3, Day = 25, Platform = Platform.Dreamcast, Region = Region.JP},
            new ReleaseDate{Year = 1999, Month = 9, Day = 9, Platform = Platform.Dreamcast, Region = Region.NA},
            new ReleaseDate{Year = 1999, Month = 11, Day = 5, Platform = Platform.Dreamcast, Region = Region.EU},
            new ReleaseDate{Year = 2001, Month = 7, Day = 6, Platform = Platform.PC, Region = Region.NA},
            new ReleaseDate{Year = 2008, Month = 3, Day = 27, Platform = Platform.Wii, Region = Region.AU},
            new ReleaseDate{Year = 2008, Month = 3, Day = 28, Platform = Platform.Wii, Region = Region.EU},
          ]
        },
        new Game {
          GameID = "houseofthedead3",
          Platforms = [Platform.PC],
          Name = "House of the Dead 3",
          Description = "House of the Dead 3 is abandonware and playable with a lightgun with community patches.",
          DeveloperID = "sega",
          SteamID = 1087700,
          IsFree = false,
          IsPaid = false,
          EngineID = "Chihiro",
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Lightgun,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2002}
          ]
        },
        new Game {
          GameID = "go",
          Platforms = [Platform.PC],
          Name = "Go",
          Description = "Go is a board game for two players.",
          IsFree = true,
          IsPaid = false,
          Genre = Genre.TBS,
          PlayWith = new List<int> { 2 },
          ReleaseDates = [
            new ReleaseDate{Year = -548}
          ]
        },
        new Game {
          GameID = "industria",
          Platforms = [Platform.PC],
          Name = "Industria",
          Description = "Half-like set in Cold War era Berlin",
          EngineID = "unreal4",
          DeveloperID = "bleakmill",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          SteamID = 1172650,
          ReleaseDates = [
            new ReleaseDate{Year = 2021, Month = 9, Day = 30}
          ]
        },
        new Game {
          GameID = "industria2",
          Platforms = [Platform.PC],
          Name = "Industria 2",
          Description = "Industria 2 is a sequel to Industria.",
          EngineID = "unreal5",
          DeveloperID = "bleakmill",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          SteamID = 2154070,
          ReleaseDates = [
            new ReleaseDate{Year = 2026, Month = 4, Day = 29}
          ]
        },
        new Game {
          GameID = "infestus",
          Platforms = [Platform.PC],
          Name = "Infestus",
          Description = "",
          EngineID = "source",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          SteamID = 656800,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/infestus"
          }
        },
        new Game {
          GameID = "insurgency",
          Platforms = [Platform.PC],
          Name = "Insurgency",
          Description = "",
          DeveloperID = "new-world-interactive",
          EngineID = "source",
          SteamID = 222880,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/ins2"
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2014, Month = 1, Day = 22}
          ]
        },
        new Game {
          GameID = "insurgencymoderninfantrycombat",
          Platforms = [Platform.PC],
          Name = "Insurgency: Modern Infantry Combat",
          Description = "Insurgency: Modern Infantry Combat is a source mod that features modern warfare.",
          ModForGameID = "sdk2006",
          EngineID = "source",
          IsFree = true,  
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          SteamID = 17700,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/ins",
            NoBackgroundService = true
          }
        },
        new Game {
          GameID = "intake",
          Platforms = [Platform.PC],
          Name = "Intake",
          Description = "Intake is a lightgun game available on Steam inspired by Dr. Mario.",
          SteamID = 237760,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Lightgun,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2013, Month = 11, Day = 5}
          ]
        },
          new Game {
          GameID = "iosoccer",
          Platforms = [Platform.PC],
          Name = "IOSoccer",
          Description = "",
          EngineID = "source",
          Genre = Genre.Sports,
          PlayWith = new List<int> { 0 },
          SteamID = 673560,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/soccer"
          }
        },
        new Game {
          GameID = "isonzo",
          Platforms = [Platform.PC],
          Name = "Isonzo",
          Description = "A World War I first-person shooter focusing on the Italian Front.",
          DeveloperID = "blackmill-games",
          EngineID = "unity",
          SteamID = 1556790,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          SettingYear = 1915,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2022, Month = 9, Day = 13}
          ]
        },
        new Game {
          GameID = "jabronibrawlepisode3",
          Platforms = [Platform.PC],
          Name = "Jabroni Brawl: Episode 3",
          Description = "The modern complete instanity that is Jabroni Brawl.",
          EngineID = "source",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          SteamID = 869480,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/jb3"
          }
        },
        new Game {
          GameID = "jbmod",
          Platforms = [Platform.PC],
          Name = "JBMod",
          Description = "The original Jabroni Brawl mod.",
          EngineID = "source",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          SteamID = 2158860,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/jbmod"
          }
        },
        new Game {
          GameID = "jakinbacon",
          Platforms = [Platform.PC],
          Name = "Jakin' Bacon",
          Description = "Despite the name, 'Half-Life 2 Jakin' Bacon: Source' is a goldsource mod for Half-Life 1 with a large number of weapons, which inspired the later Jabroni Brawl mods.",
          ModForGameID = "halflife",
          SteamID = 70,
          EngineID = "goldsrc",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/jbmod",
            GameDirectory = "jb",
          }
        },
        new Game {
          GameID = "jojo",
          Platforms = [Platform.PC],
          Name = "JoJo's Bizarre Adventure",
          Description = "JoJo's Bizarre Adventure (ジョジョの奇妙な冒険) is a fighting game developed by Capcom.",
          EngineID = "CPS-3",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 1998, Month = 12, Day = 2}
          ]
        },  
        new Game {
          GameID = "jojo:heritage",
          Platforms = [Platform.PC],
          Name = "JoJo's Bizarre Adventure: Heritage for the Future",
          Description = "JoJo's Bizarre Adventure: Heritage for the Future (ジョジョの奇妙な冒険 未来への遺産) is a fighting game developed by Capcom.",
          EngineID = "CPS-3",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 1999, Month = 9, Day = 13}
          ]
        },
        new Game {
          GameID = "kingdomscollide",
          Platforms = [Platform.PC],
          Name = "Kingdoms Collide",
          Description = "",
          SteamID = 218,
          EngineID = "source",
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/kc",
            GameDirectory = "KingdomsCollide"
          }
        },
        new Game {
          GameID = "kingpin",
          Platforms = [Platform.PC],
          Name = "Kingpin: Life of Crime",
          Description = "Kingpin: Life of Crime is a first-person shooter game developed by Xatrix Entertainment.",
          EngineID = "idtech3",
          DeveloperID = "xatrix-entertainment",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1999, Month = 6, Day = 28, Region = Region.NA},
            new ReleaseDate{Year = 1999, Month = 7, Day = 9, Region = Region.EU},
            new ReleaseDate{Year = 1999, Month = 1, Day = 1, Region = Region.AU},
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "333networks",
            QueryProtocol = "GameSpy",
          }
        },
        new Game {
          GameID = "kof",
          Platforms = [Platform.PC],
          Name = "King of Fighters",
          Description = "King of Fighters is a fighting game seriesdeveloped by SNK.",
          DeveloperID = "snk",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 1994, Month = 8, Day = 25}  	
          ]
        },
        new Game {
          GameID = "lambdafortress",
          Platforms = [Platform.PC],
          Name = "Lambda Fortress",
          IsTeamFortress = true,
          Description = "A Source engine mod that allows for co-op gameplay of Half-Life 2 with the mercenaries from Team Fortress 2.",
          ModForGameID = "tf2",
          EngineID = "source",
          DeveloperID = "coaxion",
          IsOpenSource = true,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2025},
          ]
        },
        new Game {
          GameID = "lambdawars",
          Platforms = [Platform.PC],
          Name = "Lambda Wars",
          Description = "Lambda Wars is a free standalone multiplayer Source Engine modification set in the Half-Life 2 universe that brings the war between mankind and their brutal Combine overlords to a traditional real-time strategy (RTS) setting.",
          SteamID = 270370,
          EngineID = "source",
          DeveloperID = "vortal-storm",
          IsOpenSource = true,
          IsCommunityMaintained = true,
          Genre = Genre.RTS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2014, Month = 12, Day = 5}
          ],
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/lw",
          }
        },
        new Game {
          GameID = "left4dead",
          Platforms = [Platform.PC],
          Name = "Left 4 Dead",
          Description = "Left 4 Dead is a 4 player cooperative first-person shooter where players work together to survive against hordes of zombies."
            + " Valve invented the co-op zombie survival genre with this title, and it's still a lot of fun to play today. Left 4 Dead can be purchased as a standalone title,"
            + " part of the Valve Complete Pack, which includes all of Valve's early titles. Watch steamDB for sales.",
          EngineID = "source",
          DeveloperID = "valve-software",
          SteamID = 500,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1, 4 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/l4d",
            GameDirectory = "left4dead",
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2008, Month = 11, Day = 17},
          ]
        },
        new Game {
          GameID = "left4dead2",
          Platforms = [Platform.PC],
          Name = "Left 4 Dead 2",
          Description = "Left 4 Dead 2 is a cooperative first-person shooter that expands on the original with new weapons, enemies, and campaigns."
          + " Left 4 Dead 2 is still played 4v4 online, and is a great 4 player survival game. This is available as part of the Valve Complete Pack,"
          + " which includes all of Valve's early titles. Watch steamDB for sales.",
          EngineID = "source",
          DeveloperID = "valve-software",
          SteamID = 550,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1, 4 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/l4d2",
            GameDirectory = "left4dead2"
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2009, Month = 11, Day = 17},
          ]
        },
        new Game {
          GameID = "legionsoverdrive",
          Platforms = [Platform.PC],
          Name = "Legions Overdrive",
          Description = "Legions Overdrive is a spiritual successor to Tribes, originally a browser based game, now has a standalone client.",
          EngineID = "torque",
          DeveloperID = "garagegames",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = true,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
        },
        new Game {  
          GameID = "madbullets",
          Platforms = [Platform.PC],
          Name = "Mad Bullets",
          Description = "Mad Bullets is a lightgun game available on Steam, inspired by classic range games like Hogan's Alley.",
          SteamID = 452860,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Lightgun,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2016, Month = 6, Day = 10}
          ]
        },
        new Game {
          GameID = "majormayhem",
          Platforms = [Platform.PC],
          Name = "Major Mayhem",
          Description = "Major Mayhem is a cover-based lightgun game available on Steam, inspired by classic arcade games like Time Crisis.",
          SteamID = 264340,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Lightgun,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2014, Month = 2, Day = 24}
          ]
        },
        new Game {
          GameID = "mvsf",
          Platforms = [Platform.PC],
          Name = "Marvel vs. Street Fighter",
          Description = "Marvel vs. Street Fighter is a fighting game developed by Capcom.",
          EngineID = "CPS-2",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 1997, Month = 6, Day = 20}
          ]
        },
        new Game {  
          GameID = "mvc",
          Platforms = [Platform.PC],
          Name = "Marvel vs. Capcom",
          Description = "Marvel vs. Capcom is a fighting game developed by Capcom.",
          EngineID = "CPS-2",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 1998, Month = 1, Day = 12}
          ]
        },
        new Game {
          GameID = "mvc2",
          Platforms = [Platform.PC],
          Name = "Marvel vs. Capcom 2",
          Description = "Marvel vs. Capcom 2: New Age of Heroes is a crossover fighting game developed and published by Capcom.",
          EngineID = "NAOMI",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2000, Month = 3, Day = 23}
          ]
        },
        new Game {
          GameID = "mvc3",
          Platforms = [Platform.PC],
          Name = "Marvel vs. Capcom 3: Fate of Two Worlds",
          Description = "Marvel vs. Capcom 3: Fate of Two Worlds is a crossover fighting game developed by Capcom.",
          EngineID = "MT-Framework",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2011, Month = 2, Day = 15}
          ]
        },
        new Game {
          GameID = "masterswordcontinued",
          Platforms = [Platform.PC],
          Name = "Master Sword: Continued",
          Description = "Master Sword: Continued is a mod for Half-Life that adds a new campaign and new weapons.",
          SteamID = 70,
          EngineID = "goldsrc",
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/msr",
            GameDirectory = "msc",
          }
        },
        new Game {
          GameID = "masterswordrebirth",
          Platforms = [Platform.PC],
          Name = "Master Sword: Rebirth",
          Genre = Genre.FPS,
          EngineID = "source",
          Description = "",
          SteamID = 1961680,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/msr",
            GameDirectory = "msc"
          }
        },
        new Game {
          GameID = "megatf",
          Platforms = [Platform.PC],
          Name = "Mega Team Fortress",
          IsTeamFortress = true,
          Description = "Mega Team Fortress features expanded and extended abilities for the nine classes, and was the most widely played form of QWTF until replaced by the streamlined FortressOne. MegaTF is still played on a weekly Friday night game at 7pm EST on gamehost2.tastyspleen.net:27502",
          ModForGameID = "quake1",
          EngineID = "idtech2",
          Genre = Genre.FPS,
          IsOpenSource = true,
          IsCommunityMaintained = true,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 1996},
          ]
        },
        new Game {
          GameID = "midair2",
          Platforms = [Platform.PC],
          Name = "Midair 2",
          Description = "A modern arena shooter featuring jetpack-based combat.",
          DeveloperID = "archetype-studios",
          EngineID = "unreal4",
          SteamID = 1234567,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2023}
          ]
        },
        new Game {
          GameID = "mcvietnam",
          Platforms = [Platform.PC],
          Name = "Military Conflict: Vietnam",
          Description = "A first-person shooter set during the Vietnam War, featuring arcade-style deathmatch, gun game, and other modes.",
          DeveloperID = "antimatter-games",
          EngineID = "source",
          SteamID = 1234568,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/mcv",
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2023}
          ]
        },
        new Game {
          GameID = "mohaa",
          Platforms = [Platform.PC],
          Name = "Medal of Honor: Allied Assault",
          Description = "Developed by 2015 Inc and published by Electronic Arts, Medal of Honor: Allied Assault was the first Medal of Honor title available on PC. Two Expansion Packs were released, Spearhead and Breakthrough. Default game port is 12203.",
          EngineID = "idtech3",
          DeveloperID = "ea-los-angeles",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2002, Month = 1, Day = 22, Region = Region.NA},
            new ReleaseDate{Year = 2002, Month = 2, Day = 15, Region = Region.EU},
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "333networks",
            QueryProtocol = "GameSpy",
          }
        },
        new Game {
          GameID = "mohaas",
          Platforms = [Platform.PC],
          Name = "Medal of Honor: Allied Assault Spearhead",
          Description = "Standalone expansion pack for Medal of Honor: Allied Assault.",
          EngineID = "idtech3",
          DeveloperID = "ea-los-angeles",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2002, Month = 1, Day = 22, Region = Region.NA},
            new ReleaseDate{Year = 2002, Month = 2, Day = 15, Region = Region.EU},
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "333networks",
            QueryProtocol = "GameSpy",
          }
        },
        new Game {
          GameID = "mohaab",
          Platforms = [Platform.PC],
          Name = "Medal of Honor: Allied Assault Breakthrough",
          Description = "Standalone expansion pack for Medal of Honor: Allied Assault.",
          EngineID = "idtech3",
          DeveloperID = "ea-los-angeles",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2002, Month = 1, Day = 22, Region = Region.NA},
            new ReleaseDate{Year = 2002, Month = 2, Day = 15, Region = Region.EU},
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "333networks",
            QueryProtocol = "GameSpy",
          }
        },
        new Game {
          GameID = "mohaareborn",
          Platforms = [Platform.PC],
          Name = "Medal of Honor: Allied Assault Reborn",
          Description = "Developed by 2015 Inc and published by Electronic Arts, Medal of Honor: Allied Assault was the first Medal of Honor title available on PC. Two Expansion Packs were released, Spearhead and Breakthrough. Default game port is 12203.",
          EngineID = "idtech3",
          DeveloperID = "ea-los-angeles",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2002, Month = 1, Day = 22, Region = Region.NA},
            new ReleaseDate{Year = 2002, Month = 2, Day = 15, Region = Region.EU},
          ],
          //ServerConfig = new ServerBrowserConfig {
          //  MasterServerKey = "Reborn",
          //  QueryProtocol = "GameSpy"
          //}
        },
        new Game {
          GameID = "medalofhonorpacificassault",
          Platforms = [Platform.PC],
          Name = "Medal of Honor: Pacific Assault",
          Description = "Medal of Honor: Pacific Assault is a first-person shooter game set during the Pacific War.",
          EngineID = "idtech3",
          DeveloperID = "ea-los-angeles",
          IsFree = false, 
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2004, Month = 11, Day = 4, Region = Region.NA},
            new ReleaseDate{Year = 2004, Month = 11, Day = 19, Region = Region.EU}
          ]
        },
        new Game {
          GameID = "medalofhonorairborne",
          Platforms = [Platform.PC],
          Name = "Medal of Honor: Airborne",
          Description = "Medal of Honor: Airborne is a first-person shooter game set during the Pacific War.",
          EngineID = "unreal3",
          DeveloperID = "ea-los-angeles",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2007, Month = 8, Day = 28 },
          ]
        },
        new Game {
          GameID = "medalofhonor2010",
          Platforms = [Platform.PC],
          Name = "Medal of Honor (2010)",
          Description = "Medal of Honor (2010) is a first-person shooter game set during World War II. Multiplayer was developed by DICE on Frostbite 1.5.",
          EngineID = "unreal3",
          DeveloperID = "ea-los-angeles",
          IsFree = false,
          SteamID = 47790,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2010, Month = 10, Day = 12, Region = Region.NA},
            new ReleaseDate{Year = 2010, Month = 10, Day = 14, Region = Region.AU},
            new ReleaseDate{Year = 2010, Month = 10, Day = 15, Region = Region.EU}
          ]
        },
        new Game {
          GameID = "medalofhonorwartfighter",
          Platforms = [Platform.PC],
          Name = "Medal of Honor: Warfighter",
          Description = "Medal of Honor: Warfighter is a first-person shooter game set during the Pacific War.",
          EngineID = "frostbite2",
          DeveloperID = "danger-close-games",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2012, Month = 10, Day = 23, Region = Region.NA},
            new ReleaseDate{Year = 2012, Month = 10, Day = 25, Region = Region.AU},
            new ReleaseDate{Year = 2012, Month = 10, Day = 26, Region = Region.EU}
          ]
        },
        new Game {
          GameID = "missilecommandrecharged",
          Platforms = [Platform.PC],
          Name = "Missile Command Recharged",
          Description = "Missile Command Recharged is a remake of the classic 1980s arcade game Missile Command and is playable with a lightgun.",
          SteamID = 2114990,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Lightgun,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2022, Month = 11, Day = 1}
          ]
        },
        new Game {
          GameID = "mobileforces",
          Platforms = [Platform.PC],
          Name = "Mobile Forces",
          Description = "Mobile Forces is a first-person shooter game developed by Rage Games.",
          EngineID = "unreal",
          DeveloperID = "rage-games",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2002, Month = 5, Day = 31, Region = Region.EU},
            new ReleaseDate{Year = 2002, Month = 8, Day = 16, Region = Region.NA},
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "333networks",
            QueryProtocol = "GameSpy",
          }
        },
        new Game {
          GameID = "modularcombat",
          Platforms = [Platform.PC],
          Name = "Modular Combat",
          Description = "",
          EngineID = "source",
          SteamID = 218,
          Genre = Genre.FPS,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/modcom",
            GameDirectory = "ModularCombat"
          }
        },
        new Game {
          GameID = "momentummod",
          Platforms = [Platform.PC],
          Name = "Momentum Mod",
          Description = "Momentum Mod is a movement mode platform with several different modes available. Currently in open beta testing.",
          ModForGameID = "halflife2",
          EngineID = "source",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 }
        },
        new Game {
          GameID = "naturalselection",
          Platforms = [Platform.PC],
          Name = "Natural Selection",
          Description = "A unique blend of first-person shooter and real-time strategy where two teams (humans and aliens) fight against each other.",
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 6 },
          SteamID = 70,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/ns",
            GameDirectory = "ns"
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2002},
          ]
        },
        new Game {
          GameID = "neotokyo",
          Platforms = [Platform.PC],
          Name = "NEOTOKYO",
          Description = "Source mod with unqiue movement and gameplay mechanics.",
          SteamID = 218,
          ModForGameID = "sdk2006",
          EngineID = "source",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/nt",
            GameDirectory = "NeotokyoSource"
          }
        },
        new Game {
          GameID = "nerfarena",
          Platforms = [Platform.PC],
          Name = "Nerf Arena",
          Description = "Nerf Arena is a first-person shooter game developed by Visionary Media Inc.",
          EngineID = "unreal",
          DeveloperID = "visionary-media-inc",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1999, Month = 11, Day = 2, Region = Region.NA},
            new ReleaseDate{Year = 2000, Month = 3, Day = 10, Region = Region.UK},
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "333networks",
            QueryProtocol = "GameSpy",
          }
        },
        new Game {
          GameID = "nomoreroominhell",
          Platforms = [Platform.PC],
          Name = "No More Room in Hell",
          Description = "",
          ModForGameID = "sdk2013",
          EngineID = "source",
          SteamID = 224260,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/nmrih"
          }
        },
        new Game {
          GameID = "nucleardawn",
          Platforms = [Platform.PC],
          Name = "Nuclear Dawn",
          Description = "A first-person shooter set in a post-apocalyptic world where players must fight against hordes of mutants and other enemies.",
          EngineID = "source",
          SteamID = 17710,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/nd"
          }
        },
        new Game {
          GameID = "obsidianconflict",
          Platforms = [Platform.PC],
          Name = "Obsidian Conflict",
          Description = "",
          EngineID = "source",
          SteamID = 382110,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/oc"
          }
        },
        new Game {
          GameID = "obsidianconflictmod",
          Platforms = [Platform.PC],
          Name = "Obsidian Conflict (MOD)",
          Description = "",
          ModForGameID = "sdk2007",
          EngineID = "source",
          SteamID = 218,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/oc",
            GameDirectory = "obsidian"
          }
        },
        new Game {
          GameID = "occupationcs",
          Platforms = [Platform.PC],
          Name = "OccupationCS",
          Description = "",
          EngineID = "source",
          SteamID = 218,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/occupationcs",
            GameDirectory = "OccupationCS"
          }
        },  
        new Game {
          GameID = "openarena",
          Platforms = [Platform.PC],
          Name = "OpenArena",
          Description = "OpenArena is a free and open-source first-person shooter game that is a fork of the Quake III Arena engine.",
          EngineID = "idtech3",
          DeveloperID = "openarena-team",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = true,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2004, Month = 9, Day = 15},
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "DPMaster",
            QueryProtocol = "IdTech3",
            MasterProtocols = "71"
          }
        },
        new Game {
          GameID = "openfortress",
          Platforms = [Platform.PC],
          Name = "Open Fortress",
          Description = "",
          IsTeamFortress = true,
          ModForGameID = "tf2",
          EngineID = "source",
          SteamID = 243750,
          Genre = Genre.FPS,  
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/tf2",
            GameDirectory = "open_fortress"
          }
        },
        new Game {
          GameID = "orion: source",
          Platforms = [Platform.PC],
          Name = "Orion: Source",
          Description = "",
          EngineID = "source",
          SteamID = 218,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/hl2",
            GameDirectory = "orion"
          }
        },
        new Game {
          GameID = "outlaws",
          Platforms = [Platform.PC],
          Name = "Outlaws",
          Description = "Outlaws is a first-person shooter game developed by LucasArts set in the Wild West.",
          EngineID = "jedi",
          DeveloperID = "lucasarts",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1997, Month = 4, Day = 7}
          ]
        },
        new Game {
          GameID = "overthetopwwi",
          Platforms = [Platform.PC],
          Name = "Over the Top: WWI",
          Description = "A large scale WW1 shooter allowing up to 200 players on a server.",
          DeveloperID = "flying-squirrel-entertainment",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          EngineID = "unity",
          SteamID = 2778610,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 200 },
          ReleaseDates = [
            new ReleaseDate{Year = 2026, Month = 3, Day = 6}
          ]
        },
        new Game {
          GameID = "pavlovvr",
          Platforms = [Platform.PC],
          Name = "Pavlov VR",
          Description = "A virtual reality first-person shooter featuring realistic weapon handling and multiplayer modes.",
          DeveloperID = "vankrupt-games",
          EngineID = "unreal5",
          SteamID = 622970,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2017, Month = 2, Day = 27}
          ]
        },

        new Game {
          GameID = "portal",
          Platforms = [Platform.PC],
          Name = "Portal",
          Description = "Portal is a puzzle-platform game that introduced innovative gameplay mechanics and dark humor."
            + " Portal can be purchased as a standalone title, part of the Orange Box, or as part of the Valve Complete Pack,"
            + " which includes all of Valve's early titles. These bundles go on sale during most Steam sales. Watch steamDB for sales.",
          EngineID = "source",
          DeveloperID = "valve-software",
          SteamID = 400,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2007, Month = 10, Day = 10},
          ]
        },
        new Game {
          GameID = "portal2",
          Platforms = [Platform.PC],
          Name = "Portal 2",
          Description = "Portal 2 is a puzzle-platform game that expanded on the original Portal's mechanics with new features and a longer campaign."
            + " Portal 2 is one of Valve's best titles, and one of the best games of all time. It can be purchased as a standalone title,"
            + " part of the Orange Box, or as part of the Valve Complete Pack, which includes all of Valve's early titles."
            + " These bundles go on sale during most Steam sales. Watch steamDB for sales.",
          EngineID = "source",
          DeveloperID = "valve-software",
          SteamID = 620,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2011, Month = 4, Day = 19},
          ]
        },
        new Game {
          GameID = "postal",
          Platforms = [Platform.PC],
          Name = "Postal",
          Description = "Postal is a first-person shooter game developed by Running With Scissors.",
          DeveloperID = "running-with-scissors",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1997, Month = 9, Day = 24, Region = Region.Worldwide}
          ]
        },
        new Game {
          GameID = "postal2",
          Platforms = [Platform.PC],
          Name = "Postal 2",
          Description = "Postal 2 is a first-person shooter game developed by Running With Scissors.",
          EngineID = "unreal2",
          DeveloperID = "running-with-scissors",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2003, Month = 4, Day = 14, Region = Region.NA},
            new ReleaseDate{Year = 2003, Month = 4, Day = 17, Region = Region.EU},
            new ReleaseDate{Year = 2003, Month = 4, Day = 17, Region = Region.JP},
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "333networks",
            QueryProtocol = "GameSpy",
          }
        },
        new Game {
          GameID = "postal3",
          Platforms = [Platform.PC],
          Name = "Postal 3",
          Description = "Postal 3 is a first-person shooter game developed by Running With Scissors.",
          EngineID = "source",
          DeveloperID = "running-with-scissors",
          SteamID = 10220,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2005, Month = 10, Day = 11, Region = Region.NA},
            new ReleaseDate{Year = 2005, Month = 10, Day = 14, Region = Region.EU},
          ],
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/p3",
          }
        },
        new Game {
          GameID = "postal4",
          Platforms = [Platform.PC],
          Name = "Postal 4",
          Description = "Postal 4 is a first-person shooter game developed by Running With Scissors.",
          EngineID = "unreal4",
          DeveloperID = "running-with-scissors",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2022, Month = 4, Day = 20, Region = Region.Worldwide}
          ]
        },
        new Game {
          GameID = "powerstone",
          Platforms = [Platform.Arcade, Platform.Dreamcast, Platform.PSP],
          Name = "Power Stone",
          Description = "Power Stone is a fighting game developed by Capcom.",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          EngineID = "NAOMI",
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 1999, Month = 2, Platform = Platform.Arcade, Region = Region.JP},
            new ReleaseDate{Year = 1999, Month = 3, Platform = Platform.Arcade, Region = Region.NA},
            new ReleaseDate{Year = 1999, Month = 2, Day = 25, Platform = Platform.Dreamcast, Region = Region.JP},
            new ReleaseDate{Year = 1999, Month = 9, Day = 9, Platform = Platform.Dreamcast, Region = Region.NA},
            new ReleaseDate{Year = 1999, Month = 10, Day = 14, Platform = Platform.Dreamcast, Region = Region.EU},
            new ReleaseDate{Year = 2006, Month = 10, Day = 20, Platform = Platform.PSP, Region = Region.EU},
            new ReleaseDate{Year = 2006, Month = 10, Day = 25, Platform = Platform.PSP, Region = Region.AU},
            new ReleaseDate{Year = 2006, Month = 10, Day = 31, Platform = Platform.PSP, Region = Region.NA},
            new ReleaseDate{Year = 2006, Month = 11, Day = 30, Platform = Platform.PSP, Region = Region.JP},
          ]
        },
        new Game {
          GameID = "powerstone2",
          Platforms = [Platform.Arcade, Platform.Dreamcast, Platform.PSP],
          Name = "Power Stone 2",
          Description = "Power Stone 2 is a fighting game developed by Capcom.",
          EngineID = "NAOMI",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2000, Month = 4, Day = 20, Platform = Platform.Arcade, Region = Region.Worldwide},
            new ReleaseDate{Year = 2000, Month = 4, Day = 27, Platform = Platform.Arcade, Region = Region.JP},
            new ReleaseDate{Year = 2000, Month = 8, Day = 23, Platform = Platform.Dreamcast, Region = Region.NA},
            new ReleaseDate{Year = 2000, Month = 8, Day = 24, Platform = Platform.Dreamcast, Region = Region.EU},
            new ReleaseDate{Year = 2000, Month = 9, Day = 15, Platform = Platform.Dreamcast, Region = Region.UK},
            new ReleaseDate{Year = 2006, Month = 10, Day = 20, Platform = Platform.PSP, Region = Region.EU},
            new ReleaseDate{Year = 2006, Month = 10, Day = 25, Platform = Platform.PSP, Region = Region.AU},
            new ReleaseDate{Year = 2006, Month = 10, Day = 31, Platform = Platform.PSP, Region = Region.NA},
            new ReleaseDate{Year = 2006, Month = 11, Day = 30, Platform = Platform.PSP, Region = Region.JP},
          ]
        },
        new Game {
          GameID = "prefortress2",
          Platforms = [Platform.PC],
          Name = "Pre-Fortress 2",
          IsTeamFortress = true,
          Description = "A Source engine mod that recreates the beta era of Team Fortress 2.",
          ModForGameID = "tf2",
          EngineID = "source",
          IsOpenSource = true,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2007},
          ]
        },
        new Game {
          GameID = "prey",
          Platforms = [Platform.PC],
          Name = "Prey",
          Description = "Prey is a first-person shooter game developed by Arkane Studios.",
          EngineID = "CryEngineV",
          DeveloperID = "arkane-studios",
          SteamID = 480490,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2017, Month = 5, Day = 4},
          ]
        },
        new Game {
          GameID = "pvk",
          Platforms = [Platform.PC],
          Name = "Pirates, Vikings and Knights",
          Description = "A unique team-based combat game where three factions battle each other with period-appropriate weapons and abilities.",
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          SteamID = 70,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/pvk",
            GameDirectory = "pvk"
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2003},
          ]
        },
        new Game {
          GameID = "pvkii",
          Platforms = [Platform.PC],
          Name = "Pirates, Vikings and Knights II",
          Description = "Source mod sequel to Pirates, Vikings and Knights.",
          SteamID = 17570,
          ModForGameID = "halflife2",
          EngineID = "source",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/pvkii",
          }
        },
        new Game {
          GameID = "projectastrid",
          Platforms = [Platform.PC],
          Name = "Project Astrid",
          Description = "Project Astrid upcomging title from Splash Damage Studios.",
          EngineID = "unreal5",
          DeveloperID = "splash-damage",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2027},
          ]
        },
        new Game {
          GameID = "penemy",
          Platforms = [Platform.PC],
          Name = "Public Enemy",
          Description = "",
          SteamID = 70,
          ModForGameID = "halflife2",
          EngineID = "source",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/penemy",
            GameDirectory = "penemy"
          }
        },
        new Game {
          GameID = "q2customtf",
          Platforms = [Platform.PC],
          Name = "Quake 2 CustomTF",
          IsTeamFortress = true,
          Description = "A Quake 2 port of CustomTF by Clan Prozac. It is in beta, with weekly playtests, and is the first playable Fortress mod for Quake 2.",
          ModForGameID = "quake2",
          EngineID = "idtech2",
          DeveloperID = "clan-prozac",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsReleased = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
        },
        new Game {
          GameID = "q3f",
          Platforms = [Platform.PC],
          Name = "Quake 3 Fortress",
          IsTeamFortress = true,
          Description = "Q3F was created in 2000 by the team that would become Splash Damage Studios. It was last updated in 2003 and to my knowledge there are no servers and the mod is not currently playable.",
          ModForGameID = "quake3",
          EngineID = "idtech3",
          IsOpenSource = true,
          IsCommunityMaintained = false,
          IsDeveloperMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 4 },
          ReleaseDates = [
            new ReleaseDate{Year = 2000},
          ]
        },
        new Game {
          GameID = "quake1",
          Platforms = [Platform.PC],
          Name = "Quake",
          Description = "Quake remaster is available on Steam which includes the original game, original expansions and new content, along with the Trent Reznor soundtrack. " +
                        "Free open source versions of the game are also available. Community source ports are used for speed running and competitive deathmatching.",
          EngineID = "idtech2",
          DeveloperID = "id-software",
          SteamID = 2310,
          IsFree = true,
          IsPaid = true,
          IsOpenSource = true,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1, 2, 4 },
          ReleaseDates = [
            new ReleaseDate{Year = 1996, Month = 6, Day = 22},
            new ReleaseDate{Year = 2007, Month = 8, Day = 3, Region = Region.Worldwide, ReleaseVersion = ReleaseVersion.SteamRelease},
            new ReleaseDate{Year = 2021, Month = 8, Day = 19, Region = Region.Worldwide, ReleaseVersion = ReleaseVersion.ReRelease},
            new ReleaseDate{Year = 2025, Region = Region.Worldwide, ReleaseVersion = ReleaseVersion.LatestUpdate}
          ]
        },
        new Game {
          GameID = "quake2",
          Platforms = [Platform.PC],
          Name = "Quake 2",
          Description = "Quake 2 remaster is available on Steam which includes the original game, original expansions and new content.",
          EngineID = "idtech2",
          DeveloperID = "id-software",
          SteamID = 2320,
          IsPaid = true,
          IsOpenSource = true,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1997, Month = 12, Day = 9},
            new ReleaseDate{Year = 2007, Month = 8, Day = 3, Region = Region.Worldwide, ReleaseVersion = ReleaseVersion.SteamRelease},
            new ReleaseDate{Year = 2023, Month = 8, Day = 10, Region = Region.Worldwide, ReleaseVersion = ReleaseVersion.ReRelease},
            new ReleaseDate{Year = 2023, Region = Region.Worldwide, ReleaseVersion = ReleaseVersion.LatestUpdate}
          ]
        },
        new Game {
          GameID = "quake3",
          Platforms = [Platform.PC],
          Name = "Quake 3 Arena",
          Description = "Quake 3 Arena was released in 1999 and the expansion Quake 3: Team Arena was released in 2000. "
            + "Quake 3 Arena has largely been replaced by the Quake Live Remake but maintains a small player base, particularly in DeFrag movement servers.",
          EngineID = "idtech3",
          DeveloperID = "id-software",
          SteamID = 2200,
          IsFree = true,
          IsPaid = true,
          IsOpenSource = true,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1999, Month = 12, Day = 2},
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "DPMaster",
            QueryProtocol = "IdTech3",
            MasterProtocols = "66,67,68"
          }
        },
        new Game {
          GameID = "quake4",
          Platforms = [Platform.PC],
          Name = "Quake 4",
          Description = "Quake 4 is a first-person shooter game developed by id Software.",
          EngineID = "idtech4",
          DeveloperID = "id-software",
          SteamID = 2210,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = true,
          IsDeveloperMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2005, Month = 10, Day = 18},
          ]
        },
        new Game {
          GameID = "qc",
          Platforms = [Platform.PC],
          Name = "Quake Champions",
          Description = "A free-to-play arena shooter that brings the classic Quake gameplay to the modern era with unique champion abilities.",
          EngineID = "idtech6",
          DeveloperID = "id-software",
          SteamID = 611500,
          IsFree = true,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2017, Month = 8, Day = 22},
          ]
        },
        new Game {
          GameID = "quakelive",
          Platforms = [Platform.PC],
          Name = "Quake Live",
          Description = "Quake Live is a first-person shooter game developed by id Software. It was originally a free to play game but converted to a paid title in 2015.",
          EngineID = "idtech3",
          DeveloperID = "id-software",
          SteamID = 282440,
          IsFree = false, 
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2010, Month = 8, Day = 6},
            new ReleaseDate{Year = 2014, Month = 9, Day = 14, Region = Region.Worldwide, ReleaseVersion = ReleaseVersion.SteamRelease},
          ]
        },
        new Game {
          GameID = "qwtf",
          Platforms = [Platform.PC],
          Name = "QuakeWorld Team Fortress",
          IsTeamFortress = true,
          Description = "The original Team Fortress, released as a mod in 1996. This team was hired by Valve to make TFC.",
          ModForGameID = "quake1",
          EngineID = "idtech2",
          IsOpenSource = true,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 4 },
          ReleaseDates = [
            new ReleaseDate{Year = 1996},
          ]
        },
        new Game {
          GameID = "rage",
          Platforms = [Platform.PC],
          Name = "Rage",
          Description = "Rage is a first-person shooter game developed by id Software.",
          EngineID = "idtech5",
          DeveloperID = "id-software",
          SteamID = 9200,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2011, Month = 10, Day = 4},
          ]
        },
        new Game {
          GameID = "railbreak",
          Platforms = [Platform.PC],
          Name = "Reload",
          Description = "Reload is a lightgun game available on Steam with a classic 90s Area 51 style.",
          SteamID = 330370,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1, 2, 3, 4 },
          ReleaseDates = [
            new ReleaseDate{Year = 2015, Month = 2, Day = 13}
          ]
        },
        new Game {
          GameID = "residentevilcoldblood",
          Platforms = [Platform.PC],
          Name = "Resident Evil: Cold Blood",
          Description = "",
          EngineID = "goldsrc",
          SteamID = 70,
          Genre = Genre.FPS,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/recb",
            GameDirectory = "recb"
          }
        },
        new Game {
          GameID = "resistanceandliberation",
          Platforms = [Platform.PC],
          Name = "Resistance and Liberation",
          Description = "",
          EngineID = "goldsrc",
          SteamID = 218,
          Genre = Genre.FPS,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/rnl",
            GameDirectory = "RnLBeta"
          }
        },
        new Game {
          GameID = "rezinfinite",
          Platforms = [Platform.PC],
          Name = "Rez Infinite",
          Description = "Rez Infinite is a remake of the original Rez game available on Steam and is playable with a lightgun.",
          SteamID = 636450,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Lightgun,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2017, Month = 8, Day = 9}
          ]
        },
        new Game {
          GameID = "ricochet",
          Platforms = [Platform.PC],
          Name = "Ricochet",
          Description = "Ricochet is a fast-paced first-person shooter with a unique focus on precision and accuracy.",
          EngineID = "goldsrc",
          DeveloperID = "valve-software",
          SteamID = 60,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 }, 
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/ricochet",
            GameDirectory = "ricochet"
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2000},
          ]
        },
        new Game {
          GameID = "rocketleague",
          Platforms = [Platform.PC],
          Name = "Rocket League",
          Description = "Rocket League is a vehicular soccer game developed by Psyonix.",
          DeveloperID = "psyonix",
          Genre = Genre.Sports,
          PlayWith = new List<int> { 3 },
          EngineID = "unreal3",
          ReleaseDates = [	
            new ReleaseDate{Year = 2015, Month = 7, Day = 7}
          ]
        },
        new Game {
          GameID = "rtcw",
          Platforms = [Platform.PC],
          Name = "Return to Castle Wolfenstein",
          Description = "A World War II first-person shooter featuring supernatural elements.",
          DeveloperID = "id-software",
          EngineID = "idtech3",
          SteamID = 9010,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2001, Month = 11, Day = 20}
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "DPMaster",
            QueryProtocol = "IdTech3",
            MasterProtocols = "50,57,60"
          }
        },
        new Game {
          GameID = "rune",
          Platforms = [Platform.PC],
          Name = "Rune",
          Description = "Rune is a first-person shooter game developed by Human Head Studios.",
          EngineID = "unreal",
          DeveloperID = "human-head-studios",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2000, Month = 10, Day = 27, Region = Region.NA},
            new ReleaseDate{Year = 2000, Month = 11, Day = 3, Region = Region.EU},
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "333networks",
            QueryProtocol = "GameSpy",
          }
        },
        new Game {
          GameID = "sandi",
          Platforms = [Platform.PC],
          Name = "Science and Industry",
          Description = "A team-based multiplayer mod in which players take the roles of security guards at two competing research firms. Features a weapons research system.",
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 6 },
          SteamID = 70,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/sai",
            GameDirectory = "sai",
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2002},
          ]
        },
        new Game {
          GameID = "scientisthunt",
          Platforms = [Platform.PC],
          Name = "Scientist Hunt",
          ModForGameID = "halflife",
          Description = "",
          EngineID = "goldsrc",
          SteamID = 70,
          Genre = Genre.FPS,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/sh",
            GameDirectory = "scihunt",
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2002},
          ]
        },
        new Game {
          GameID = "serioussam",
          Platforms = [Platform.PC],
          Name = "Serious Sam: The First Encounter",
          Description = "Serious Sam: The First Encounter is a first-person shooter game developed by Croteam.",
          EngineID = "seriousengine",
          DeveloperID = "croteam",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2001, Month = 3, Day = 21 }
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "333networks",
            QueryProtocol = "GameSpy",
          }
        },
        new Game {
          GameID = "serioussamse",
          Platforms = [Platform.PC],
          Name = "Serious Sam: The Second Encounter",
          Description = "Serious Sam: The Second Encounter is a first-person shooter game developed by Croteam.",
          EngineID = "seriousengine",
          DeveloperID = "croteam",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2002, Month = 2, Day = 5, Region = Region.Worldwide}
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "333networks",
            QueryProtocol = "GameSpy",
          }
        },
        new Game {
          GameID = "serioussam2",
          Platforms = [Platform.PC],
          Name = "Serious Sam 2",
          Description = "Serious Sam 2 is a first-person shooter game developed by Croteam.",
          EngineID = "seriousengine2",
          DeveloperID = "croteam",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2005, Month = 10, Day = 11, Region = Region.NA},
            new ReleaseDate{Year = 2005, Month = 10, Day = 14, Region = Region.EU},
          ]
        },
        new Game {
          GameID = "serioussam3",
          Platforms = [Platform.PC],
          Name = "Serious Sam 3: BFE",
          Description = "Serious Sam 3: BFE is a first-person shooter game developed by Croteam.",
          EngineID = "seriousengine3",
          DeveloperID = "croteam",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [	
            new ReleaseDate{Year = 2011, Month = 11, Day = 22, Region = Region.Worldwide}
          ]
        },
        new Game {
          GameID = "serioussam4",
          Platforms = [Platform.PC],
          Name = "Serious Sam 4",
          Description = "Serious Sam 4 is a first-person shooter game developed by Croteam.",
          EngineID = "seriousengine4",
          DeveloperID = "croteam",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2020, Month = 9, Day = 24, Region = Region.Worldwide}
          ]
        },
        new Game {
          GameID = "skullandbones",
          Platforms = [Platform.PC],
          Name = "Skull and Bones",
          Description = "Skull and Bones is a 2024 action-adventure game developed by Ubisoft Singapore and published by Ubisoft. The game revolves around piracy and naval warfare with a fantastical setting in East Africa and Southeast Asia during the late 17th century, the peak of the historical Golden Age of Piracy. It was released for PlayStation 5, Windows, and Xbox Series X/S on February 16, 2024,",
          EngineID = "ubisoftanvil",
          DeveloperID = "ubisoft-singapore",
          SteamID = 2853730,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.TPS,
          Age = AgeAppropriateness.Teen,
          SettingYear = 1695,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2024, Month = 2, Day = 16}
          ]
        },
        new Game {
          GameID = "situationoutbreak",
          Platforms = [Platform.PC],
          Name = "Situation Outbreak",
          Description = "",
          SteamID = 218,
          EngineID = "goldsrc",
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/so",
            GameDirectory = "so"
          }
        },
        new Game {
          GameID = "situationoutbreak2",
          Platforms = [Platform.PC],
          Name = "Situation Outbreak 2",
          Description = "",
          SteamID = 218,
          EngineID = "goldsrc",
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/so",
            GameDirectory = "so2"
          }
        },
        new Game {
          GameID = "smashball",
          Platforms = [Platform.PC],
          Name = "Smashball",
          Description = "",
          SteamID = 17730,
          EngineID = "source",
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/smashball",
          }
        },
        new Game {
          GameID = "smodtroopers",
          Platforms = [Platform.PC],
          Name = "SMOD Troopers",
          Description = "",
          SteamID = 215,
          EngineID = "goldsrc",
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/hl2",
            GameDirectory = "SmodTroopers",
            NoBackgroundService = true
          }
        },
        new Game {
          GameID = "sofretail",
          Platforms = [Platform.PC],
          Name = "Soldier of Fortune",
          Description = "",
          DeveloperID = "raven-software",
          EngineID = "idtech2",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2000, Month = 3, Day = 28, Region = Region.NA},
            new ReleaseDate{Year = 2000, Month = 4, Day = 1, Region = Region.EU},
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "333networks",
            QueryProtocol = "GameSpy",
          }
        },
        new Game {
          GameID = "sof2",
          Platforms = [Platform.PC],
          Name = "Soldier of Fortune 2",
          Description = "",
          DeveloperID = "raven-software",
          EngineID = "idtech3",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2002, Month = 5, Day = 21, Region = Region.NA},
            new ReleaseDate{Year = 2002, Month = 5, Day = 31, Region = Region.EU},
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "DPMaster",
            QueryProtocol = "IdTech3",
            MasterProtocols = "2003,2004"
          }
        },
        new Game {
          GameID = "sdk2006",
          Platforms = [Platform.PC],
          Name = "Source SDK Base 2006",
          Description = "",
          SteamID = 215,
          EngineID = "source",
          Genre = Genre.FPS,
          DeveloperID = "valve-software",
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/sdk",
            GameDirectory = "hl2mp"
          }
        },
        new Game {
          GameID = "sdk2007",
          Platforms = [Platform.PC],
          Name = "Source SDK Base 2007",
          Description = "",
          SteamID = 218,
          EngineID = "source",
          Genre = Genre.FPS,
          DeveloperID = "valve-software",
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/sdk",
            GameDirectory = "sourcetest"
          }
        },
        new Game {
          GameID = "sdk2013",
          Platforms = [Platform.PC],
          Name = "Source SDK Base 2013 Multiplayer",
          Description = "",
          SteamID = 243750,
          EngineID = "source",
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          DeveloperID = "valve-software",
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/sdk"
          }
        },
        new Game {
          GameID = "southpark",
          Platforms = [Platform.PC],
          Name = "South Park",
          Description = "South Park is a first-person shooter game developed by Iguana Entertainment.",
          DeveloperID = "iguana-entertainment",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1999, Month = 3, Day = 1, Region = Region.NA},
            new ReleaseDate{Year = 1999, Month = 3, Day = 5, Region = Region.EU},
          ],
        },
        new Game {
          GameID = "starcraft",
          Platforms = [Platform.PC],
          Name = "Starcraft",
          Description = "Starcraft is a real-time strategy game developed by Blizzard Entertainment.",
          Genre = Genre.RTS,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          PlayWith = new List<int> { 1, 2, 3, 4 },
          DeveloperID = "blizzard-entertainment",
          ReleaseDates = [
            new ReleaseDate{Year = 1998, Month = 3, Day = 31}
          ]
        },
        new Game {
          GameID = "starcraft2",
          Platforms = [Platform.PC],
          Name = "Starcraft 2",
          Description = "Starcraft 2 is a real-time strategy game developed by Blizzard Entertainment.",
          DeveloperID = "blizzard-entertainment",
          SteamID = 1180620,
          IsFree = true,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.RTS,
          PlayWith = new List<int> { 1, 2, 3, 4 },
          ReleaseDates = [
            new ReleaseDate{Year = 2010, Month = 7, Day = 27},
          ]
        },
        new Game {
          GameID = "starshiptroopers",
          Platforms = [Platform.PC],
          Name = "Starship Troopers",
          Description = "Starship Troopers is a 2005 first-person shooter game developed by Strangelite.",
          EngineID = "SWARM",
          DeveloperID = "strangelite",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2005}
          ]
        },
        new Game {
          GameID = "starshiptroopersextermination",
          Platforms = [Platform.PC],
          Name = "Starship Troopers: Extermination",
          Description = "Starship Troopers: Extermination is a 2024 first-person shooter game developed by Offworld.",
          EngineID = "unreal5",
          DeveloperID = "offworld",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1, 16 },
          ReleaseDates = [
            new ReleaseDate{Year = 2024}
          ]
        },
        new Game {
          GameID = "starshiptroopersultimatebugwar",
          Platforms = [Platform.PC],
          Name = "Starship Troopers: Ultimate Bug War",
          Description = "Starship Troopers: Ultimate Bug War is a first-person shooter game developed by Strangelite.",
          EngineID = "unreal5",
          DeveloperID = "auroch-digital",
          SteamID = 2321780,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2026, Month = 3, Day = 15}
          ]
        },
        new Game {
          GameID = "startrekeliteforce",
          Platforms = [Platform.PC],
          Name = "Star Trek: Voyager - Elite Force",
          Description = "Star Trek: Voyager - Elite Force is a first-person shooter game developed by Raven Software. It follows the Hazard Team aboard Voyager.",
          EngineID = "idtech3",
          DeveloperID = "raven-software",
          Age = AgeAppropriateness.Middle,
          SettingYear = 2376,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2000, Month = 9, Day = 20}
          ]
        },
        new Game {
          GameID = "startrekeliteforce2",
          Platforms = [Platform.PC],
          Name = "Star Trek: Elite Force II",
          Description = "Star Trek: Elite Force II is a first-person shooter game developed by Ritual Entertainment. It is the sequel to Star Trek: Voyager - Elite Force.",
          EngineID = "idtech3",
          DeveloperID = "ritual-entertainment",
          Age = AgeAppropriateness.Middle,
          SettingYear = 2379,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2003, Month = 6, Day = 18}
          ]
        },
        new Game {
          GameID = "startrekinfinite",
          Platforms = [Platform.PC],
          Name = "Star Trek: Infinite",
          Description = "Star Trek: Infinite is a grand strategy 4X game developed by Nimble Giant Entertainment and Published by Paradox Interactive. It is set during The Next Generation.",
          EngineID = "clausewitz",
          DeveloperID = "nimble-giant-entertainment",
          SettingYear = 2360,
          Age = AgeAppropriateness.Middle,
          SteamID = 1622900,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.TBS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2023, Month = 10, Day = 12}
          ]
        },
        new Game {
          GameID = "starwarsdarkforces",
          Platforms = [Platform.PC],
          Name = "Star Wars: Dark Forces",
          Description = "Star Wars: Dark Forces is a first-person shooter game developed by LucasArts. A remaster was released by Aspyer in 2024.",
          EngineID = "jedi",
          DeveloperID = "lucasarts",
          SteamID = 32400,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1995, Month = 3, Day = 8}
          ]
        },
        new Game {
          GameID = "starwarsjediknight",
          Platforms = [Platform.PC],
          Name = "Star Wars: Jedi Knight: Dark Forces II",
          Description = "Star Wars: Jedi Knight: Dark Forces II is the sequel to Star Wars: Dark Forces.",
          EngineID = "sith",
          DeveloperID = "lucasarts",
          SteamID = 32380,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1997, Month = 10, Day = 9, Region = Region.NA},
            new ReleaseDate{Year = 1997, Month = 10, Day = 17, Region = Region.EU}
          ]
        },
        new Game {
          GameID = "starwarsjediknight2",
          Platforms = [Platform.PC],
          Name = "Star Wars: Jedi Knight 2: Jedi Outcast",
          Description = "Star Wars: Jedi Knight 2: Jedi Outcast is the sequel to Star Wars: Jedi Knight.",
          EngineID = "idtech3",
          DeveloperID = "lucasarts",
          SteamID = 6030,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2002, Month = 3, Day = 28},
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "JKHub",
            QueryProtocol = "IdTech3",
            MasterProtocols = "15,16"
          }
        },
        new Game {
          GameID = "starwarsjediknightacademy",
          Platforms = [Platform.PC],
          Name = "Star Wars: Jedi Knight: Jedi Academy",
          Description = "Star Wars: Jedi Knight: Jedi Academy is the sequel to Star Wars: Jedi Knight 2: Jedi Outcast.",
          EngineID = "Jedi",
          DeveloperID = "lucasarts",
          SteamID = 6020,
          IsFree = false,
          IsPaid = true,
          IsCommunityMaintained = true,
          IsOpenSource = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2003, Month = 9, Day = 16}
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "JKHub",
            QueryProtocol = "IdTech3",
            MasterProtocols = "26"
          }
        },
        new Game {
          GameID = "sf2ww",
          Platforms = [Platform.PC],
          Name = "Street Fighter 2: The World Warrior",
          Description = "Capcom's sequel to Street Fighter, this game launched the fighting game genre.",
          EngineID = "CPS-1",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 1991, Month = 2, Day = 6}
          ]
        },
        new Game {
          GameID = "sf2ce",
          Platforms = [Platform.PC],
          Name = "Street Fighter 2: Champion Edition",
          Description = "'Street Fighter Dash' in Japan, the first update to The World Warrior, this version added the 4 bosses as playable characters and allowed for mirror matches.",
          EngineID = "CPS-1",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 1992, Month = 3, Day = 13}
          ]
        },
        new Game {
          GameID = "sf2hf",
          Platforms = [Platform.PC],
          Name = "Street Fighter 2: Hyper Fighting Edition",
          Description = "The second update to The World Warrior, this version added faster gameplay and some new moves.",
          EngineID = "CPS-1",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 1992, Month = 12, Day = 9}
          ]
        },
        new Game {
          GameID = "ssf2nc",
          Platforms = [Platform.PC],
          Name = "Super Street Fighter 2: The New Challengers",
          Description = "The third update to The World Warrior, this version was a graphics overhaul and added four new characters: Cammy, Fei Long, Dee Jay, and T. Hawk.",
          EngineID = "CPS-2",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 1993, Month = 9, Day = 10}
          ]
        },
        new Game {
          GameID = "ssf2t",
          Platforms = [Platform.PC],
          Name = "Super Street Fighter 2: Turbo",
          Description = "The fourth update to The World Warrior, this version added super moves and Akuma as a playable character.",
          EngineID = "CPS-2",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 1994, Month = 2, Day = 23}
          ]
        },
        new Game {
          GameID = "sfalpha",
          Platforms = [Platform.PC],
          Name = "Street Fighter Alpha",
          Description = "Street Fighter Alpha (ストリートファイターZERO) is a fighting game developed by Capcom.",
          EngineID = "CPS-2",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 1995, Month = 6, Day = 5}
          ]
        },
        new Game {
          GameID = "sfalpha2",
          Platforms = [Platform.PC],
          Name = "Street Fighter Alpha 2",
          Description = "Street Fighter Alpha 2 (ストリートファイターZERO2) is a fighting game developed by Capcom.",
          EngineID = "CPS-2",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 1996, Month = 2, Day = 27}
          ]
        },
        new Game {
          GameID = "spf2t",
          Platforms = [Platform.PC],
          Name = "Super Puzzle Fighter II Turbo",
          Description = "Super Puzzle Fighter II Turbo (スーパーパズルファイターIIX) is a fighting game developed by Capcom.",
          EngineID = "CPS-2",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 1996, Month = 5, Day = 29}
          ]
        },
        new Game {
          GameID = "sfalpha3",
          Platforms = [Platform.PC],
          Name = "Street Fighter Alpha 3",
          Description = "Street Fighter Alpha 3 (ストリートファイターZERO3) is a fighting game developed by Capcom.",
          EngineID = "CPS-2",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 1998, Month = 6, Day = 29}
          ]
        },
        new Game {
          GameID = "sf3",
          Platforms = [Platform.PC],
          Name = "Street Fighter 3",
          Description = "Street Fighter 3 (ストリートファイターIII) is a fighting game developed by Capcom.",
          EngineID = "CPS-3",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 1997, Month = 2, Day = 4}
          ]
        },
        new Game {
          GameID = "sf32ndimpact",
          Platforms = [Platform.PC],
          Name = "Street Fighter 3: 2nd Impact",
          Description = "Street Fighter 3: 2nd Impact (ストリートファイターIII 2nd Impact) is a fighting game developed by Capcom.",
          EngineID = "CPS-3",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 1997, Month = 9, Day = 30}
          ]
        },
        new Game {
          GameID = "sf33rdstrike",
          Platforms = [Platform.PC],
          Name = "Street Fighter 3: 3rd Strike",
          Description = "Street Fighter 3: 3rd Strike (ストリートファイターIII 3rd Strike) is a fighting game developed by Capcom.",
          EngineID = "CPS-3",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 1999, Month = 5, Day = 12}
          ]
        },
        new Game {
          GameID = "sf4",
          Platforms = [Platform.PC],
          Name = "Street Fighter 4",
          Description = "Street Fighter 4 is a fighting game developed by Capcom.",
          EngineID = "MT-Framework",
          DeveloperID = "capcom",
          SteamID = 21660,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2009, Month = 2, Day = 12}
          ]
        },
        new Game {
          GameID = "usf4",
          Platforms = [Platform.PC],
          Name = "Ultra Street Fighter 4",
          Description = "Ultra Street Fighter 4 is a fighting game developed by Capcom.",
          EngineID = "MT-Framework",
          DeveloperID = "capcom",
          SteamID = 45760,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2014, Month = 8, Day = 7}
          ]
        },
        new Game {
          GameID = "sf5",
          Platforms = [Platform.PC],
          Name = "Street Fighter 5",
          Description = "Street Fighter 5 is a fighting game developed by Capcom.",
          EngineID = "unreal4",
          DeveloperID = "capcom",
          SteamID = 310950,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2016, Month = 2, Day = 12}
          ]
        },
        new Game {
          GameID = "sf6",
          Platforms = [Platform.PC],
          Name = "Street Fighter 6",
          Description = "Street Fighter 6 is a fighting game developed by Capcom.",
          EngineID = "RE-Engine",
          DeveloperID = "capcom",
          SteamID = 1364780,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2023, Month = 6, Day = 2}
          ]
        },
        new Game {
          GameID = "svencoop",
          Platforms = [Platform.PC],
          Name = "Sven Co-op",
          Description = "A cooperative mod that allows players to fight against computer-controlled enemies together. Can play through the original Half-Life game and its expansions in co-op mode.",
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          SteamID = 225840,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/sven"
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2016, Region = Region.Worldwide, ReleaseVersion = ReleaseVersion.SteamRelease}
          ]
        },
        new Game {
          GameID = "svencoopclassic",
          Platforms = [Platform.PC],
          Name = "Sven Co-op Classic",
          Description = "A cooperative mod that allows players to fight against computer-controlled enemies together. Can play through the original Half-Life game and its expansions in co-op mode.",
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          IsOpenSource = true,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          SteamID = 70,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/sven",
            GameDirectory = "svencoop",
          }
        },
        new Game {
          GameID = "syndicateblackops",
          Platforms = [Platform.PC],
          Name = "Syndicate Black Ops",
          Description = "",
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          SteamID = 70,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            GameDirectory = "syndicate"
          }
        },
        new Game {
          GameID = "synergy",
          Platforms = [Platform.PC],
          Name = "Synergy",
          Description = "",
          ModForGameID = "sdk2013",
          EngineID = "source",
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          SteamID = 17520,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/synergy",
            GameDirectory = "synergy"
          }
        },
        new Game {
          GameID = "thetalosprinciple",
          Platforms = [Platform.PC],
          Name = "The Talos Principle",
          Description = "The Talos Principle is a first-person puzzle game developed by Croteam. The Reawakened remaster was on Unreal5.",
          EngineID = "seriousengine4",
          DeveloperID = "croteam",
          SteamID = 257510,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Puzzle,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2014, Month = 12, Day = 11, Region = Region.Worldwide}
          ]
        },
        new Game {
          GameID = "thetalosprinciple2",
          Platforms = [Platform.PC],
          Name = "The Talos Principle 2",
          Description = "The Talos Principle 2 is a first-person puzzle game developed by Croteam.",
          EngineID = "unreal5",
          DeveloperID = "croteam",
          SteamID = 835960,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Puzzle,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2023, Month = 11, Day = 2, Region = Region.Worldwide}
          ]
        },
        new Game {
          GameID = "tannenberg",
          Platforms = [Platform.PC],
          Name = "Tannenberg",
          Description = "A large scale WW1 squad based shooter allowing focusing on the Eastern Front.",
          DeveloperID = "blackmill-games",
          EngineID = "unity",
          SteamID = 633460,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          SettingYear = 1914,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2019, Month = 2, Day = 13, Region = Region.Worldwide}
          ]
        },
        new Game {
          GameID = "teamelite",
          Platforms = [Platform.PC],
          Name = "Team Elite",
          IsTeamFortress = true,
          Description = "A Team Fortress mod for Star Trek: Voyager - Elite Force, with ten Star Trek classes, sentries, and team abilities. Version 2.0 was released in 2003.",
          ModForGameID = "startrekeliteforce",
          EngineID = "idtech3",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2003, Month = 8, Day = 28},
          ]
        },
        new Game {
          GameID = "tf2",
          Platforms = [Platform.PC],
          Name = "Team Fortress 2",
          IsTeamFortress = true,
          Description = "Team Fortress 2 is a team-based first-person shooter with unique character classes and cartoon-style graphics."
            + " TF2 was originally released as part of the Orange Box and as a standalone title, but it was converted to free to play."
            + " TF2 developed a massive playerbase and has had huge influcence on more recent class and hero based shooters.",
          EngineID = "source",
          DeveloperID = "valve-software",
          SteamID = 440,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 6 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/tf2",
            GameDirectory = "tf"
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2007, Month = 10, Day = 10},
          ]
        },
        new Game {
          GameID = "tf2classified",
          Platforms = [Platform.PC],
          Name = "Team Fortress 2: Classified",
          IsTeamFortress = true,
          Description = "A Source engine mod that recreates the 2008 era of Team Fortress 2, was formally known as 'Team Fortress 2: Classic'.",
          ModForGameID = "tf2",
          EngineID = "source",
          SteamID = 3545060,
          IsOpenSource = true,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/tf2"
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2008},
          ]
        },
        new Game {
          GameID = "tf2source",
          Platforms = [Platform.PC],
          Name = "Team Fortress 2: Source",
          IsTeamFortress = true,
          Description = "A Source 2 engine mod that recreates the early era of Team Fortress 2 in Source 2.",
          ModForGameID = "tf2",
          EngineID = "source",
          IsOpenSource = true,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2007},
          ]
        },
        new Game {
          GameID = "tf2vintage",
          Platforms = [Platform.PC],
          Name = "Team Fortress 2: Vintage",
          IsTeamFortress = true,
          Description = "A Source engine mod that recreates the 2010 era of Team Fortress 2.",
          ModForGameID = "tf2",
          EngineID = "source",
          IsOpenSource = true,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2010},
          ]
        },
        new Game {
          GameID = "tfc",
          Platforms = [Platform.PC],
          Name = "Team Fortress Classic",
          IsTeamFortress = true,
          Description = "Team Fortress Classic is a mod for Half-Life that ported QWTF to the goldsrc engine.",
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          DeveloperID = "valve-software",
          SteamID = 20,
          IsOpenSource = false,
          IsFree = false,
          IsPaid = true,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 4 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/tfc",
            GameDirectory = "tfc"
          },
          ReleaseDates = [
            new ReleaseDate{Year = 1999}
          ]
        },
        new Game {
          GameID = "thefinals",
          Platforms = [Platform.PC],
          Name = "The Finals",
          Description = "A free-to-play first-person shooter featuring destructible environments and unique gameplay mechanics.",
          DeveloperID = "embark-studios",
          EngineID = "unreal5",
          SteamID = 2073850,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 3 },
          ReleaseDates = [
            new ReleaseDate{Year = 2023, Month = 12, Day = 8}
          ]
        },
        new Game {
          GameID = "thespecialists",
          Platforms = [Platform.PC],
          Name = "The Specialists",
          Description = "",
          EngineID = "goldsrc",
          SteamID = 70,
          ModForGameID = "halflife",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/hl",
            GameDirectory = "ts",
          }
        },
        new Game {
          GameID = "thetrenches",
          Platforms = [Platform.PC],
          Name = "The Trenches",
          Description = "",
          SteamID = 70,
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/hl",
            GameDirectory = "tt",
          }
        },
        new Game {
          GameID = "titanfall",
          Platforms = [Platform.PC],
          Name = "Titanfall",
          Description = "Titanfall was delisted from Steam in 2021 due to being uplayable due to DDOS attacks on the servers.",
          EngineID = "source",
          DeveloperID = "respawn-entertainment",
          IsFree = false,
          IsPaid = false,
          IsPlayable = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          ReleaseDates = [
            new ReleaseDate{Year = 2014, Month = 3, Day = 11}
          ]
        },
        new Game {
          GameID = "titanfall2",
          Platforms = [Platform.PC],
          Name = "Titanfall 2",
          Description = "Titanfall 2 is a first-person shooter game developed by Respawn Entertainment.",
          EngineID = "source",
          DeveloperID = "respawn-entertainment",
          SteamID = 1237970,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2016, Month = 10, Day = 28}
          ]
        },
        new Game {
          GameID = "ghostreconwildlands",
          Platforms = [Platform.PC],
          Name = "Tom Clancy's Ghost Recon Wildlands",
          Description = "Tom Clancy's Ghost Recon Wildlands is a third-person tactical shooter video game developed by Ubisoft Paris and Ubisoft Milan, and published by Ubisoft. It was released worldwide on March 7, 2017, for PlayStation 4, Xbox One, and Windows.",
          EngineID = "anvilnext2",
          DeveloperID = "ubisoft",
          SteamID = 460930,
          SettingYear = 2019,
          Age = AgeAppropriateness.Teen,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.TPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2017, Month = 3, Day = 7}
          ]
        },
        new Game {
          GameID = "ghostreconbreakpoint",
          Platforms = [Platform.PC],
          Name = "Tom Clancy's Ghost Recon Breakpoint",
          Description = "Tom Clancy's Ghost Recon Breakpoint is an online tactical shooter video game developed by Ubisoft Paris and published by Ubisoft. Narrative sequel to Wildlands, it was shut down after NFTs were introduced.",
          EngineID = "anvilnext2",
          DeveloperID = "ubisoft",
          SteamID = 2231380,
          SettingYear = 2025,
          Age = AgeAppropriateness.Teen,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.TPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2019, Month = 10, Day = 4}
          ]
        },
        new Game {
          GameID = "tombraider",
          Platforms = [Platform.PC],
          Name = "Tomb Raider",
          Description = "Tomb Raider is a third person platformer developed by Core Design. Originally released for the Sega Saturn and Playstation 1, it was remade in 2007 as 'Tomb Raider: Anniversary, remastered by Aspyer in 2024 as 'Tomb Raider I-III Remastered', and will be remade again in 2026 as 'Tomb Raider: Legacy of Atlantis'",
          EngineID = "tombraider",
          DeveloperID = "core-design",
          IsFree = false,
          IsPaid = true,
          IsCommunityMaintained = true,
          IsOpenSource = false,
          Genre = Genre.Adventure,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1996, Month = 11, Day = 14}
          ]
        },
        new Game {
          GameID = "tombraider2",
          Platforms = [Platform.PC],
          Name = "Tomb Raider 2",
          Description = "Tomb Raider 2 is a third person platformer developed by Core Design. Remastered by Aspyer in 2024 as 'Tomb Raider I-III Remastered'.",
          EngineID = "tombraider",
          DeveloperID = "core-design",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Adventure,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1997, Month = 11, Day = 21, Region = Region.NA},
            new ReleaseDate{Year = 1997, Month = 11, Day = 21, Region = Region.EU}
          ]
        },
        new Game {
          GameID = "tombraider3",
          Platforms = [Platform.PC],
          Name = "Tomb Raider 3",
          Description = "Tomb Raider 3 is a third person platformer developed by Core Design. Remastered by Aspyer in 2024 as 'Tomb Raider I-III Remastered'.",
          EngineID = "tombraider",
          DeveloperID = "core-design",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Adventure,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1998, Month = 11, Day = 20, Region = Region.EU},
            new ReleaseDate{Year = 1998, Month = 11, Day = 24, Region = Region.NA}
          ]
        },
        new Game {
          GameID = "tombraiderthelastrevelation",
          Platforms = [Platform.PC],
          Name = "Tomb Raider 4: The Last Revelation",
          Description = "Tomb Raider 4: The Last Revelation is a third person platformer developed by Core Design. Remastered by Aspyer in 2025 as 'Tomb Raider IV-VI Remastered'.",
          EngineID = "tombraider",
          DeveloperID = "core-design",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Adventure,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1999, Month = 11, Day = 24, Region = Region.NA},
            new ReleaseDate{Year = 1999, Month = 12, Day = 3, Region = Region.EU}
          ]
        },
        new Game {
          GameID = "tombraiderchronicles",
          Platforms = [Platform.PC],
          Name = "Tomb Raider 5: Chronicles",
          Description = "Tomb Raider 5: Chronicles is a third person platformer developed by Core Design. Remastered by Aspyer in 2025 as 'Tomb Raider IV-VI Remastered'.",
          EngineID = "tombraider",
          DeveloperID = "core-design",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Adventure,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2000, Month = 11, Day = 17, Region = Region.EU},
            new ReleaseDate{Year = 2000, Month = 11, Day = 26, Region = Region.NA}
          ]
        },
        new Game {
          GameID = "tombraiderangelofdarkness",
          Platforms = [Platform.PC],
          Name = "Tomb Raider 6: Angel of Darkness",
          Description = "Tomb Raider 6: Angel of Darkness is a third person platformer developed by Core Design. Remastered by Aspyer in 2025 as 'Tomb Raider IV-VI Remastered'.",
          EngineID = "tombraider",
          DeveloperID = "core-design",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Adventure,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2003, Month = 6, Day = 26}
          ]
        },
        new Game {
          GameID = "tombraiderlegacyofatlantis",
          Platforms = [Platform.PC],
          Name = "Tomb Raider: Legacy of Atlantis",
          Description = "Tomb Raider: Legacy of Atlantis is an upcoming third person platformer developed by Crystal Dynamics.",
          EngineID = "unreal5",
          DeveloperID = "crystal-dynamics",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.Adventure,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2026}
          ]
        },
        new Game {
          GameID = "empiretw",
          Platforms = [Platform.PC],
          Name = "Empire: Total War",
          Description = "Empire: Total War is a real-time strategy game set in the Early Modern period.",
          DeveloperID = "creative-assembly",
          EngineID = "warscape",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.RTS,
          SettingYear = 1700,
          Age = AgeAppropriateness.Middle,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2009, Month = 3, Day = 3}
          ]
        },
        new Game {
          GameID = "medievaltw",
          Platforms = [Platform.PC],
          Name = "Medieval: Total War",
          Description = "Medieval: Total War is a real-time strategy game set in the High Middle Ages.",
          DeveloperID = "creative-assembly",
          EngineID = "twengine1",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.RTS,
          SettingYear = 1080,
          Age = AgeAppropriateness.Middle,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2002, Month = 8, Day = 20}
          ]
        },
        new Game {
          GameID = "medievaltw2",
          Platforms = [Platform.PC],
          Name = "Medieval II: Total War",
          Description = "Medieval II: Total War is a real-time strategy game set in the High Middle Ages.",
          DeveloperID = "creative-assembly",
          EngineID = "twengine2",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.RTS,
          SettingYear = 1080,
          Age = AgeAppropriateness.Middle,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2006, Month = 11, Day = 10}
          ]
        },
        new Game {
          GameID = "napoleontw",
          Platforms = [Platform.PC],
          Name = "Napoleon: Total War",
          Description = "Napoleon: Total War is a real-time strategy game set in the Napoleonic Wars.",
          DeveloperID = "creative-assembly",
          EngineID = "warscape",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.RTS,
          SettingYear = 1805,
          Age = AgeAppropriateness.Middle,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2010, Month = 2, Day = 23}
          ]
        },
        new Game {
          GameID = "rometw",
          Platforms = [Platform.PC],
          Name = "Rome: Total War",
          Description = "Rome: Total War is a real-time strategy game set in the Roman Empire.",
          DeveloperID = "creative-assembly",
          EngineID = "twengine2",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.RTS,
          SettingYear = 270,
          Age = AgeAppropriateness.Middle,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2004, Month = 9, Day = 22}
          ]
        },
        new Game {
          GameID = "rometw2",
          Platforms = [Platform.PC],
          Name = "Total War: Rome II",
          Description = "Total War: Rome II is a real-time strategy game set in the Roman Empire.",
          DeveloperID = "creative-assembly",
          EngineID = "warscape",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.RTS,
          SettingYear = 272,
          Age = AgeAppropriateness.Middle,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2013, Month = 9, Day = 3}
          ]
        },
        new Game {
          GameID = "shogun2",
          Platforms = [Platform.PC],
          Name = "Total War: Shogun 2",
          Description = "Total War: Shogun 2 is a real-time strategy game set in Sengoku-period Japan.",
          DeveloperID = "creative-assembly",
          EngineID = "warscape",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.RTS,
          SettingYear = 1545,
          Age = AgeAppropriateness.Middle,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2011, Month = 3, Day = 15}
          ]
        },
        new Game {
          GameID = "shogun2fotw",
          Platforms = [Platform.PC],
          Name = "Total War: Shogun 2: Fall of the Samurai",
          Description = "Total War: Shogun 2: Fall of the Samurai is a real-time strategy game set in Sengoku-period Japan.",
          DeveloperID = "creative-assembly",
          EngineID = "warscape",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.RTS,
          SettingYear = 1864,
          Age = AgeAppropriateness.Middle,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2012, Month = 3, Day = 23}
          ]
        },
        new Game {
          GameID = "shoguntw",
          Platforms = [Platform.PC],
          Name = "Shogun: Total War",
          Description = "Shogun: Total War is a real-time strategy game set in Japan during the Sengoku period.",
          DeveloperID = "creative-assembly",
          EngineID = "twengine1",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.RTS,
          SettingYear = 1467,
          Age = AgeAppropriateness.Middle,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2000, Month = 6, Day = 13}
          ]
        },
        new Game {
          GameID = "tw3k",
          Platforms = [Platform.PC],
          Name = "Total War: Three Kingdoms",
          Description = "Total War: Three Kingdoms is a real-time strategy game set during the Three Kingdoms period of China.",
          DeveloperID = "creative-assembly",
          EngineID = "warscape",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.RTS,
          SettingYear = 190,
          Age = AgeAppropriateness.Middle,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2019, Month = 5, Day = 23}
          ]
        },
        new Game {
          GameID = "twattila",
          Platforms = [Platform.PC],
          Name = "Total War: Attila",
          Description = "Total War: Attila is a real-time strategy game set in the fifth century during the downfall of the Western Roman Empire.",
          DeveloperID = "creative-assembly",
          EngineID = "warscape",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.RTS,
          SettingYear = 395,
          Age = AgeAppropriateness.Middle,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2015, Month = 2, Day = 17}
          ]
        },
        new Game {
          GameID = "twpharaoh",
          Platforms = [Platform.PC],
          Name = "Total War: Pharaoh",
          Description = "Total War: Pharaoh is a real-time strategy game set during the collapse of many centuries-old Mediterranean civilisations at the end of the Bronze Age.",
          DeveloperID = "creative-assembly",
          EngineID = "warscape",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.RTS,
          SettingYear = -1205,
          Age = AgeAppropriateness.Middle,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2023, Month = 10, Day = 11}
          ]
        },
        new Game {
          GameID = "twthrones",
          Platforms = [Platform.PC],
          Name = "Total War Saga: Thrones of Britannia",
          Description = "Total War Saga: Thrones of Britannia is a real-time strategy game set in the Anglo-Saxon kingdoms.",
          DeveloperID = "creative-assembly",
          EngineID = "warscape",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.RTS,
          SettingYear = 878,
          Age = AgeAppropriateness.Middle,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2018, Month = 5, Day = 3}
          ]
        },
        new Game {
          GameID = "twtroy",
          Platforms = [Platform.PC],
          Name = "Total War Saga: Troy",
          Description = "Total War Saga: Troy is a real-time strategy game set during the Trojan War of Greek mythology.",
          DeveloperID = "creative-assembly",
          EngineID = "warscape",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.RTS,
          SettingYear = -1200,
          Age = AgeAppropriateness.Middle,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2020, Month = 8, Day = 13}
          ]
        },
        new Game {
          GameID = "touhoucrisis",
          Platforms = [Platform.PC],
          Name = "Touhou Crisis",
          Description = "Touhou Crisis is a free cover-based lightgun game available on Steam, inspired by the anime series and Time Crisis.",
          SteamID = 1989990,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2022, Month = 5, Day = 26}
          ]
        },
        new Game {
          GameID = "treason",
          Platforms = [Platform.PC],
          Name = "Treason",
          Description = "",
          EngineID = "goldsrc",
          SteamID = 70,
          Genre = Genre.FPS,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/treason",
            GameDirectory = "treason"
          }
        },
        new Game {
          GameID = "tremulous",
          Platforms = [Platform.PC],
          Name = "Tremulous",
          Description = "Tremulous is a free and open source asymmetric team-based first-person shooter with real-time strategy elements.",
          EngineID = "idtech3",
          DeveloperID = "tremulous-team",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = true,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2000, Month = 8, Day = 11}
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "Tremulous",
            QueryProtocol = "IdTech3",
            MasterProtocols = "69"
          }
        },
        new Game {
          GameID = "tttclassic",
          Platforms = [Platform.PC],
          Name = "Trouble in Terrorist Town: Classic",
          ModForGameID = "halflife",
          Description = "Social deduction game mode for Half-Life",
          EngineID = "goldsrc",
          SteamID = 4570530,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/ttt"
          },
          ReleaseDates = [
            new ReleaseDate{Year = 2026, Month = 6, Day = 23},
          ]
        },
        new Game {
          GameID = "tribes1",
          Platforms = [Platform.PC],
          Name = "Starsiege: Tribes",
          Description = "A groundbreaking multiplayer first-person shooter featuring jetpack-based combat.",
          DeveloperID = "dynamix",
          EngineID = "darkstar",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = true,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 1998, Month = 12, Day = 1}
          ]
        },
        new Game {
          GameID = "tribes2",
          Platforms = [Platform.PC],
          Name = "Tribes 2",
          Description = "Tribes 2 is a first-person shooter game developed by Dynamix.",
          EngineID = "torque",
          DeveloperID = "dynamix",
          IsFree = false,
          IsPaid = false,
          IsOpenSource = true,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2001, Month = 3, Day = 29, Region = Region.NA},
            new ReleaseDate{Year = 2001, Month = 4, Day = 13, Region = Region.EU}
          ]
        },
        new Game {
          GameID = "tribes3",
          Platforms = [Platform.PC],
          Name = "Tribes 3: Rivals",
          Description = "A modern take on the classic Tribes series featuring jetpack-based combat.",
          DeveloperID = "prophecy-games",
          EngineID = "unreal5",
          SteamID = 1234570,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2024}
          ]
        },
        new Game {
          GameID = "tribesascend",
          Platforms = [Platform.PC],
          Name = "Tribes: Ascend",
          Description = "Tribes: Ascend was delisted from Steam but still accessible through the link.",
          EngineID = "unreal3",
          DeveloperID = "hi-rez-studios",
          SteamID = 17080,
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2012, Month = 4, Day = 12}
          ]
        },
        new Game {
          GameID = "typingofthedead",
          Platforms = [Platform.PC],
          Name = "The Typing of the Dead: Overkill",
          Description = "The Typing of the Dead: Overkill is a typing trainer available on Steam in the style of House of the Dead. This release includes the original House of the Dead playable with a lightgun.",
          SteamID = 246580,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Sports,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 2010, Month = 10, Day = 12}
          ]
        },
        new Game {
          GameID = "turok2",
          Platforms = [Platform.PC],
          Name = "Turok 2: Seeds of Evil",
          Description = "Turok 2: Seeds of Evil is a first-person shooter video game developed by Iguana Entertainment.",
          DeveloperID = "iguana-entertainment",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1999, Month = 2, Day = 9}
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "333networks",
            QueryProtocol = "GameSpy",
          }
        },
        new Game {
          GameID = "underworldbloodline",
          Platforms = [Platform.PC],
          Name = "Underworld: Bloodline",
          EngineID = "goldsrc",
          SteamID = 70,
          Genre = Genre.FPS,
          Description = "",
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/underworld",
            GameDirectory = "underworld"
          }
        },
        new Game {
          GameID = "undying",
          Platforms = [Platform.PC],
          Name = "Clive Barker's Undying",
          Description = "Clive Barker's Undying is a first-person shooter game developed by EA Los Angeles.",
          EngineID = "unreal",
          DeveloperID = "ea-los-angeles",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2001, Month = 2, Day = 20, Region = Region.NA},
            new ReleaseDate{Year = 2001, Month = 3, Day = 16, Region = Region.EU},
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "333networks",
            QueryProtocol = "GameSpy",
          }
        },
        new Game {
          GameID = "unreal",
          Platforms = [Platform.PC],
          Name = "Unreal",
          Description = "Unreal is a first-person shooter game developed by Epic Games.",
          EngineID = "unreal",
          DeveloperID = "epic-games",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0, 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1998, Month = 5, Day = 22, Region = Region.NA},
            new ReleaseDate{Year = 1998, Month = 6, Day = 12, Region = Region.UK}
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "333networks",
            QueryProtocol = "GameSpy",
          }
        },
        new Game {
          GameID = "unrealfortress",
          Platforms = [Platform.PC],
          Name = "Unreal Fortress",
          IsTeamFortress = true,
          Description = "A class-based Team Fortress total conversion for Unreal Tournament, with nine classes and modes including capture the flag, command points, and escort.",
          ModForGameID = "ut",
          EngineID = "unreal",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2002},
          ]
        },
        new Game {
          GameID = "unrealfortressevo",
          Platforms = [Platform.PC],
          Name = "Unreal Fortress Evolution",
          IsTeamFortress = true,
          Description = "The Unreal Tournament 2004 follow-up to Unreal Fortress. A public beta was released in 2005, and the project never left beta.",
          ModForGameID = "ut2004",
          EngineID = "unreal2",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsReleased = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2005},
          ]
        },
        new Game {
          GameID = "ut",
          Platforms = [Platform.PC],
          Name = "Unreal Tournament 99",
          Description = "Unreal Tournament 99 is a free-to-play arena shooter that brings the classic Quake gameplay to the modern era with unique champion abilities.",
          EngineID = "unreal",
          DeveloperID = "epic-games",
          RequiresCommunityPatch = true,
          PlayWith = new List<int> { 0, 1 },
          Genre = Genre.FPS,
          ReleaseDates = [
            new ReleaseDate{Year = 1999, Month = 11, Day = 22}
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "333networks",
            QueryProtocol = "GameSpy",
          }
        },
        new Game {
          GameID = "ut2003",
          Platforms = [Platform.PC],
          Name = "Unreal Tournament 2003",
          Description = "Unreal Tournament 2003.",
          EngineID = "unreal2",
          DeveloperID = "epic-games",
          RequiresCommunityPatch = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2002, Month = 9, Day = 30, Region = Region.NA}
          ]
        },
        new Game {
          GameID = "ut2004",
          Platforms = [Platform.PC],
          Name = "Unreal Tournament 2004",
          Description = "Unreal Tournament 2004.",
          EngineID = "unreal2",
          DeveloperID = "epic-games",
          RequiresCommunityPatch = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2004, Month = 3, Day = 16, Region = Region.NA},
            new ReleaseDate{Year = 2004, Month = 3, Day = 19, Region = Region.EU}
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "333networks",
            QueryProtocol = "GameSpy",
          }
        },
        new Game {
          GameID = "ut3",
          Platforms = [Platform.PC],
          Name = "Unreal Tournament 3",
          Description = "Unreal Tournament 3.",
          EngineID = "unreal3",
          DeveloperID = "epic-games",
          RequiresCommunityPatch = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2007, Month = 11, Day = 19, Region = Region.NA}
          ]
        },
        new Game {
          GameID = "ut4",
          Platforms = [Platform.PC],
          Name = "Unreal Tournament 4",
          Description = "",
          DeveloperID = "epic-games",
          EngineID = "unreal4",
          IsFree = false,
          IsPaid = false,
          IsOpenSource = true,
          IsReleased = false,
          IsDeveloperMaintained = false,
          RequiresCommunityPatch = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = []
        },
        new Game {
          GameID = "urbanterror",
          Platforms = [Platform.PC],
          Name = "Urban Terror",
          Description = "Urban Terror is a freeware multiplayer first-person shooter video game developed by FrozenSand. Originally a total conversion of id Software's Quake III Arena, FrozenSand released Urban Terror as a free standalone game in 2007 utilizing ioquake3 as the game engine.",
          EngineID = "idtech3",
          DeveloperID = "frozensand",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = true,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2007, Month = 1, Day = 1}
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "DPMaster",
            QueryProtocol = "IdTech3",
            MasterProtocols = "68"
          }
        },
        new Game {
          GameID = "vampireslayer",
          Platforms = [Platform.PC],
          Name = "Vampire Slayer",
          Description = "",
          SteamID = 70,
          ModForGameID = "halflife",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/hl",
            GameDirectory = "vs"
          }
        },
        new Game {
          GameID = "verdun",
          Platforms = [Platform.PC],
          Name = "Verdun",
          Description = "A World War I first-person shooter focusing on the trench warfare.",
          DeveloperID = "blackmill-games",
          EngineID = "unity",
          SteamID = 242860,
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          SettingYear = 1916,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2015, Month = 4, Day = 28}
          ]
        },
        new Game {  
          GameID = "vs",
          Platforms = [Platform.PC],
          Name = "Vampire Savior",
          Description = "Vampire Savior (ヴァンパイアセイヴァー) is a fighting game developed by Capcom.",
          EngineID = "CPS-2",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 1997, Month = 5, Day = 19}
          ]
        },
        new Game {  
          GameID = "vh2",
          Platforms = [Platform.PC],
          Name = "Vampire Hunter 2",
          Description = "Vampire Hunter 2 (ヴァンパイアハンター2) is a fighting game developed by Capcom.",
          EngineID = "CPS-2",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 1997, Month = 9, Day = 13}
          ]
          },
        new Game {  
          GameID = "vs2",
          Platforms = [Platform.PC],
          Name = "Vampire Savior 2",
          Description = "Vampire Savior 2 (ヴァンパイアセイヴァー2) is a fighting game developed by Capcom.",
          EngineID = "CPS-2",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 1997, Month = 9, Day = 13}
          ]
        },
        new Game {
          GameID = "wanted",
          Platforms = [Platform.PC],
          Name = "Wanted!",
          Description = "",
          SteamID = 70,
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/wanted",
            GameDirectory = "wantedsp"
          }
        },
        new Game {
          GameID = "warofrights",
          Platforms = [Platform.PC],
          Name = "War of Rights",
          Description = "War of Rights is a first-person shooter based on the American Civil War with up to 400 players on a server.",
          EngineID = "CryEngineV",
          DeveloperID = "campfire-games",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          SettingYear = 1860,
          Age = AgeAppropriateness.Teen,
          PlayWith = new List<int> { 0, 400 },
          ReleaseDates = [
            new ReleaseDate{Year = 2018, Month = 12, Day = 3}
          ]
        },
        new Game {
          GameID = "warsow",
          Platforms = [Platform.PC],
          Name = "Warsow",
          Description = "Warsow, also stylized as War§ow, is an open source first-person shooter video game, first publicly released on 8 June 2005 as an alpha version. The stable version 1.0 was released on 28 July 2012, after 7 years of development. Current active development is on a fork called Warfork.",
          EngineID = "idtech2",
          DeveloperID = "warsow-team",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = true,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [
            new ReleaseDate{Year = 2005, Month = 6, Day = 8},
            new ReleaseDate{Year = 2012, Month = 7, Day = 28}
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "DPMaster",
            QueryProtocol = "IdTech3",
            MasterProtocols = "Warsow 22"
          }
        },
        new Game {
          GameID = "wot",
          Platforms = [Platform.PC],
          Name = "Wheel of Time",
          Description = "Wheel of Time is a first-person shooter based on the Wheel of Time series.",
          EngineID = "unreal",
          DeveloperID = "legend-entertainment",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1999, Month = 11, Day = 9, Region = Region.NA},
            new ReleaseDate{Year = 1999, Month = 11, Day = 25, Region = Region.EU},
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "333networks",
            QueryProtocol = "GameSpy",
          }
        },
        new Game {
          GameID = "wizardwars",
          Platforms = [Platform.PC],
          Name = "Wizard Wars",
          Description = "",
          EngineID = "goldsrc",
          SteamID = 70,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/ww",
            GameDirectory = "wizardwars"
          }
        },
        new Game {
          GameID = "wolf3d",
          Platforms = [Platform.PC],
          Name = "Wolfenstein 3D",
          Description = "Wolfenstein 3D is a first-person shooter game developed by id Software.",
          EngineID = "idtech0",
          DeveloperID = "id-software",
          IsFree = true,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 1992, Month = 5, Day = 5}
          ]
        },
        new Game {
          GameID = "xonotic",
          Platforms = [Platform.PC],
          Name = "Xonotic",
          Description = "Xonotic is a free and open-source first-person shooter game that is a fork of the the Quake 1 Dark Places engine.",
          EngineID = "idtech2",
          DeveloperID = "xonotic-team",
          IsFree = true,
          IsPaid = false,
          IsOpenSource = true,
          IsDeveloperMaintained = true,
          IsCommunityMaintained = true,
          Genre = Genre.FPS,
          PlayWith = new List<int> { 0 },
          ReleaseDates = [  
            new ReleaseDate{Year = 2011, Month = 9, Day = 8}
          ],
          ServerConfig = new ServerBrowserConfig {
            MasterServerKey = "DPMaster",
            QueryProtocol = "IdTech3",
            MasterProtocols = "Xonotic 3"
          }
        },
        new Game {
          GameID = "x-men",
          Platforms = [Platform.PC],
          Name = "X-Men: Children of the Atom",
          Description = "X-Men: Children of the Atom is a fighting game developed by Capcom.",
          EngineID = "CPS-2",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 1994, Month = 12, Day = 8}
          ]
        },
        new Game {
          GameID = "xvsf",
          Platforms = [Platform.PC],
          Name = "X-Men vs. Street Fighter",
          Description = "X-Men vs. Street Fighter is a fighting game developed by Capcom.",
          EngineID = "CPS-2",
          DeveloperID = "capcom",
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          Genre = Genre.Fighting,
          PlayWith = new List<int> { 1, 2 },
          ReleaseDates = [
            new ReleaseDate{Year = 1996, Month = 9, Day = 9}
          ]
        },
        new Game {
          GameID = "zombiemaster",
          Platforms = [Platform.PC],
          Name = "Zombie Master (CLASSIC)",
          Description = "",
          SteamID = 215,
          EngineID = "source",
          Genre = Genre.FPS,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/zmaster",
            GameDirectory = "zombie_master",
            NoBackgroundService = true
          }
        },
        new Game {
          GameID = "zombiemasterreborn",
          Platforms = [Platform.PC],
          Name = "Zombie Master: Reborn",
          Description = "",
          SteamID = 243750,
          EngineID = "source",
          Genre = Genre.FPS,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/zmr",
            GameDirectory = "zombie_master_reborn"
          }
        },
        new Game {
          GameID = "zombiepanic",
          Platforms = [Platform.PC],
          Name = "Zombie Panic!",
          Description = "",
          SteamID = 70,
          ModForGameID = "halflife",
          EngineID = "goldsrc",
          Genre = Genre.FPS,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/zp",
            GameDirectory = "zp",
          }
        },
        new Game {
          GameID = "zombiepanicstandalone",
          Platforms = [Platform.PC],
          Name = "Zombie Panic! (Standalone)",
          Description = "",
          SteamID = 3825360,
          EngineID = "goldsrc",
          Genre = Genre.FPS,
          ReleaseDates = [
            new ReleaseDate{Year = 2026, Month = 3, Day = 10}
          ],
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/zp",
            GameDirectory = "zp",
          }
        },
        new Game {
          GameID = "zombiepanicsource",
          Platforms = [Platform.PC],
          Name = "Zombie Panic! Source",
          Description = "",
          ModForGameID = "sdk2013",
          SteamID = 17500,
          EngineID = "source",
          Genre = Genre.FPS,
          ServerConfig = new ServerBrowserConfig {
            IconPath = "img/icons/zps",
            GameDirectory = "zps"
          }
          },
      new Game {
        GameID = "zombiepanicinwonderlanddx",
        Platforms = [Platform.PC],
          Name = "Zombie Panic! In Wonderland DX",
          Description = "Zombie Panic! In Wonderland DX is a gallery style lightgun game available on Steam.",
          SteamID = 1173850,  
          IsFree = false,
          IsPaid = true,
          IsOpenSource = false,
          IsDeveloperMaintained = false,
          IsCommunityMaintained = false,
          Genre = Genre.Lightgun,
          PlayWith = new List<int> { 1 },
          ReleaseDates = [
            new ReleaseDate{Year = 2019, Month = 11, Day = 6}
          ]
        }
      };
    }
  }
}
