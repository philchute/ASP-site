using ASP_site.Helpers;
using ASP_site.Models;

namespace ASP_site.Data.Initializers
{
  public static class CSMapInitializer
  {
    public static Map[] GetMaps()
    {
      var maps = new Map[]
      {
        // Assassination Maps
        new Map
        {
          MapID = "oilrig",
          IsCompetitive = false,
          Description = "One of the original two assassination maps in Counterstrike, Oilrig was released in Counterstrike beta 6.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cs16", Author = "Chris \"MacMan\" Ashton ", Description = "1.6", FileName = "as_oilrig" },
            new MapGameInfo { GameID = "cscz", Author = "Chris \"MacMan\" Ashton ", Description = "CSCZ", FileName = "as_oilrig" }
          }
        },

        // Hostage Maps
        new Map
        {
          MapID = "747",
          IsCompetitive = false,
          Description = "Small hostage rescue map set inside a 747 airplane",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cs16", Author = "Leon Nieuwoudt, Stephen Superville", Description = "1.6", FileName = "cs_747" },
            new MapGameInfo { GameID = "cscz", Author = "Leon Nieuwoudt, Stephen Superville", Description = "CSCZ", FileName = "cs_747" }
          }
        },
        new Map
        {
          MapID = "agency",
          IsCompetitive = false,
          Description = "Small hostage rescue map set inside an office building, was added back to CS2 on 5/7/2025",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "csgo", Author = "Chris Ashton", Description = "CS:GO", FileName = "cs_agency" },
            new MapGameInfo { GameID = "cs2", Author = "Valve Corporation", Description = "CS2", FileName = "cs_agency" }
          }
        },
        new Map
        {
          MapID = "assault",
          IsCompetitive = false,
          Description = "Classic warehouse themed hostage rescue map first added in Counterstrike beta 1.1",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cs16", Author = "Lari Muuriaisniemi", Description = "1.6", FileName = "cs_assault" },
            new MapGameInfo { GameID = "css", Author = "Jess Cliffe, Valve Corporation", Description = "CSS", FileName = "cs_assault" },
            new MapGameInfo { GameID = "csgo", Author = "Hidden Path Entertainment, Valve Corporation", Description = "CS:GO", FileName = "cs_assault" }
          }
        },
        new Map
        {
          MapID = "backalley",
          IsCompetitive = false,
          Description = "Back alley themed hostage rescue map first added in Counterstrike beta 5",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cs16", Author = "Jamie Mactaggart (Barking Dog Studios)", Description = "1.6", FileName = "cs_backalley" },
            new MapGameInfo { GameID = "cscz", Author = "Jamie Mactaggart (Barking Dog Studios)", Description = "CSCZ", FileName = "cs_backalley" }
          }
        },
        new Map
        {
          MapID = "compound",
          IsCompetitive = false,
          Description = "Hostage rescue map set in a walled compound, introduced in Counter-Strike: Source.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "css", Author = "Dave \"Driller\" Riller", Description = "CSS", FileName = "cs_compound" }
          }
        },
        new Map
        {
          MapID = "downed",
          IsCompetitive = false,
          Description = "Hostage rescue map released for Counter-Strike: Condition Zero.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cscz", Author = "Nick \"Crinity\" Coombe", Description = "CSCZ", FileName = "cs_downed_cz" }
          }
        },
        new Map
        {
          MapID = "estate",
          IsCompetitive = false,
          Description = "Hostage rescue map set on a country estate, added in Counter-Strike beta 6.5.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cs16", Author = "David \"Zaphod Beeblebrox\" Marsh", Description = "1.6", FileName = "cs_estate" }
          }
        },
        new Map
        {
          MapID = "havana",
          IsCompetitive = false,
          Description = "Hostage rescue map set in Havana, from the original Counter-Strike.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cs16", Author = "Chris \"MacMan\" Ashton", Description = "1.6", FileName = "cs_havana" },
            new MapGameInfo { GameID = "csx", Author = "Chris \"MacMan\" Ashton", Description = "Xbox", FileName = "cs_havana" },
            new MapGameInfo { GameID = "cscz", Author = "Chris \"MacMan\" Ashton", Description = "CSCZ", FileName = "cs_havana_cz" },
            new MapGameInfo { GameID = "css", Author = "Chris \"MacMan\" Ashton", Description = "CSS", FileName = "cs_havana" }
          }
        },
        new Map
        {
          MapID = "italy",
          IsCompetitive = false,
          Description = "Classic hostage rescue map set in an Italian town",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cs16", Author = "Glen \"glenC\" Cooper, Jaison \"DigiChaos\" Green", Description = "1.6", FileName = "cs_italy" },
            new MapGameInfo { GameID = "csx", Author = "Glen \"glenC\" Cooper, Jaison \"DigiChaos\" Green", Description = "Xbox", FileName = "cs_italy" },
            new MapGameInfo { GameID = "cscz", Author = "Glen \"glenC\" Cooper, Jaison \"DigiChaos\" Green", Description = "CSCZ", FileName = "cs_italy_cz" },
            new MapGameInfo { GameID = "css", Author = "Valve Corporation", Description = "CSS", FileName = "cs_italy" },
            new MapGameInfo { GameID = "csgo", Author = "Valve Corporation", Description = "CS:GO", FileName = "cs_italy" },
            new MapGameInfo { GameID = "cs2", Author = "Valve Corporation", Description = "CS2", FileName = "cs_italy" }
          }
        },
        new Map
        {
          MapID = "miami",
          IsCompetitive = false,
          Description = "Hostage rescue map set in Miami, released for Counter-Strike Xbox.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "csx", Author = "", Description = "Xbox", FileName = "cs_miami" }
          }
        },
        new Map
        {
          MapID = "militia",
          IsCompetitive = false,
          Description = "Hostage rescue map set at a rural militia compound, from the original Counter-Strike.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cs16", Author = "Andrew Aumann", Description = "1.6", FileName = "cs_militia" },
            new MapGameInfo { GameID = "csx", Author = "Andrew Aumann", Description = "Xbox", FileName = "cs_militia" },
            new MapGameInfo { GameID = "cscz", Author = "Andrew Aumann", Description = "CSCZ", FileName = "cs_militia_cz" },
            new MapGameInfo { GameID = "css", Author = "Valve Corporation", Description = "CSS", FileName = "cs_militia" },
            new MapGameInfo { GameID = "csgo", Author = "Valve Corporation", Description = "CS:GO", FileName = "cs_militia" }
          }
        },
        new Map
        {
          MapID = "office",
          IsCompetitive = false,
          Description = "Classic hostage rescue map set in an office building",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cs16", Author = "Alex \"Hobbit\" Manilov", Description = "1.6", FileName = "cs_office" },
            new MapGameInfo { GameID = "csx", Author = "Alex \"Hobbit\" Manilov", Description = "Xbox", FileName = "cs_office" },
            new MapGameInfo { GameID = "cscz", Author = "Alex \"Hobbit\" Manilov", Description = "CSCZ", FileName = "cs_office_cz" },
            new MapGameInfo { GameID = "css", Author = "Valve Corporation", Description = "CSS", FileName = "cs_office" },
            new MapGameInfo { GameID = "csgo", Author = "Valve Corporation", Description = "CS:GO", FileName = "cs_office" },
            new MapGameInfo { GameID = "cs2", Author = "Valve Corporation", Description = "CS2", FileName = "cs_office" }
          }
        },
        new Map
        {
          MapID = "siege",
          IsCompetitive = false,
          Description = "Hostage rescue map from the original Counter-Strike.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cs16", Author = "Justin \"N0TH1NG\" DeJong", Description = "1.6", FileName = "cs_siege" }
          }
        },

        // Defusal Maps
        new Map
        {
          MapID = "airstrip",
          IsCompetitive = false,
          Description = "Bomb defusal map set at an airstrip, released for Counter-Strike and Condition Zero.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cs16", Author = "Christopher \"Barney\" Auty", Description = "1.6", FileName = "de_airstrip" },
            new MapGameInfo { GameID = "csx", Author = "Christopher \"Barney\" Auty", Description = "Xbox", FileName = "de_airstrip" },
            new MapGameInfo { GameID = "cscz", Author = "Christopher \"Barney\" Auty", Description = "CSCZ", FileName = "de_airstrip_cz" }
          }
        },
        new Map
        {
          MapID = "ancient",
          IsCompetitive = true,
          Description = "Map set in a Mayan temple complex",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "csgo", Author = "Valve Corporation", Description = "CS:GO", FileName = "de_ancient" },
            new MapGameInfo { GameID = "cs2", Author = "Valve Corporation", Description = "CS2", FileName = "de_ancient" }
          }
        },
        new Map
        {
          MapID = "anubis",
          IsCompetitive = true,
          Description = "Bomb defusal map set in an Egyptian museum, added to Counter-Strike: Global Offensive in 2020.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "csgo", Author = "Roald, jakuza, jd40", Description = "CS:GO", FileName = "de_anubis" },
            new MapGameInfo { GameID = "cs2", Author = "Roald, jakuza, jd40", Description = "CS2", FileName = "de_anubis" }
          }
        },
        new Map
        {
          MapID = "aztec",
          IsCompetitive = false,
          Description = "Aztec temple bomb defusal map, added in Counter-Strike beta 6.5.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cs16", Author = "Christopher \"Barney\" Auty", Description = "1.6", FileName = "de_aztec" },
            new MapGameInfo { GameID = "csx", Author = "Christopher \"Barney\" Auty", Description = "Xbox", FileName = "de_aztec" },
            new MapGameInfo { GameID = "cscz", Author = "Christopher \"Barney\" Auty", Description = "CSCZ", FileName = "de_aztec_cz" },
            new MapGameInfo { GameID = "css", Author = "Christopher \"Barney\" Auty", Description = "CSS", FileName = "de_aztec" }
          }
        },
        new Map
        {
          MapID = "cache",
          IsCompetitive = true,
          Description = "Industrial bomb defusal map set in Chernobyl, added to Counter-Strike: Global Offensive in Operation Bravo.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "csgo", Author = "FMPONE, Salvatore \"Volcano\" Garozzo, penE", Description = "CS:GO", FileName = "de_cache" },
            new MapGameInfo { GameID = "cs2", Author = "FMPONE, Salvatore \"Volcano\" Garozzo, penE", Description = "CS2", FileName = "de_cache" }
          }
        },
        new Map
        {
          MapID = "canals",
          IsCompetitive = false,
          Description = "Bomb defusal map set in Venice, added to Counter-Strike: Global Offensive in 2017.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "csgo", Author = "Iikka \"Fingers\" Keränen", Description = "CS:GO", FileName = "de_canals" }
          }
        },
        new Map
        {
          MapID = "cbble",
          IsCompetitive = false,
          Description = "Castle bomb defusal map from the original Counter-Strike, later remade for Global Offensive.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cs16", Author = "David Johnston", Description = "1.6", FileName = "de_cbble" },
            new MapGameInfo { GameID = "csx", Author = "David Johnston", Description = "Xbox", FileName = "de_cbble" },
            new MapGameInfo { GameID = "cscz", Author = "David Johnston", Description = "CSCZ", FileName = "de_cbble_cz" },
            new MapGameInfo { GameID = "css", Author = "David Johnston", Description = "CSS", FileName = "de_cbble" },
            new MapGameInfo { GameID = "csgo", Author = "Iikka \"Fingers\" Keränen", Description = "CS:GO", FileName = "de_cbble" },
            new MapGameInfo { GameID = "cs2", Author = "Iikka \"Fingers\" Keränen", Description = "CS2", FileName = "de_cbble" }
          }
        },
        new Map
        {
          MapID = "chateau",
          IsCompetitive = false,
          Description = "French chateau bomb defusal map, added in Counter-Strike 1.4.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cs16", Author = "Chris \"MacMan\" Ashton, Ido Magal", Description = "1.6", FileName = "de_chateau" },
            new MapGameInfo { GameID = "csx", Author = "Chris \"MacMan\" Ashton, Ido Magal", Description = "Xbox", FileName = "de_chateau" },
            new MapGameInfo { GameID = "cscz", Author = "Chris \"MacMan\" Ashton, Ido Magal", Description = "CSCZ", FileName = "de_chateau_cz" },
            new MapGameInfo { GameID = "css", Author = "Chris \"MacMan\" Ashton, Ido Magal", Description = "CSS", FileName = "de_chateau" }
          }
        },
        new Map
        {
          MapID = "corruption",
          IsCompetitive = false,
          Description = "Bomb defusal map released for Counter-Strike Xbox and Condition Zero.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "csx", Author = "", Description = "Xbox", FileName = "de_corruption" },
            new MapGameInfo { GameID = "cscz", Author = "", Description = "CSCZ", FileName = "de_corruption_cz" }
          }
        },
        new Map
        {
          MapID = "dust",
          IsCompetitive = false,
          Description = "Classic desert bomb defusal map from the original Counter-Strike.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cs16", Author = "David Johnston", Description = "1.6", FileName = "de_dust" },
            new MapGameInfo { GameID = "csx", Author = "David Johnston", Description = "Xbox", FileName = "de_dust" },
            new MapGameInfo { GameID = "cscz", Author = "David Johnston", Description = "CSCZ", FileName = "de_dust_cz" },
            new MapGameInfo { GameID = "css", Author = "Valve Corporation", Description = "CSS", FileName = "de_dust" }
          }
        },
        new Map
        {
          MapID = "dust2",
          IsCompetitive = true,
          Description = "Iconic Counter-Strike map set in a Middle Eastern town",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cs16", Author = "David Johnston, Chris Ashton", Description = "1.6", FileName = "de_dust2" },
            new MapGameInfo { GameID = "csx", Author = "Ritual Entertainment, Turtle Rock Studios", Description = "Xbox", FileName = "de_dust2" },
            new MapGameInfo { GameID = "cscz", Author = "Ritual Entertainment, Turtle Rock Studios", Description = "CSCZ", FileName = "de_dust2_cz" },
            new MapGameInfo { GameID = "css", Author = "Valve Corporation", Description = "CSS", FileName = "de_dust2" },
            new MapGameInfo { GameID = "csgo", Author = "Valve Corporation, Hidden Path Entertainment", Description = "CS:GO", FileName = "de_dust2" },
            new MapGameInfo { GameID = "cs2", Author = "Valve Corporation", Description = "CS2", FileName = "de_dust2" }
          }
        },
        new Map
        {
          MapID = "fastline",
          IsCompetitive = false,
          Description = "Bomb defusal map set along a highway, released for Counter-Strike Xbox and Condition Zero.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "csx", Author = "", Description = "Xbox", FileName = "de_fastline" },
            new MapGameInfo { GameID = "cscz", Author = "", Description = "CSCZ", FileName = "de_fastline_cz" }
          }
        },
        new Map
        {
          MapID = "inferno",
          IsCompetitive = true,
          Description = "Classic map set in an Italian village",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cs16", Author = "Christopher \"Barney\" Auty", Description = "1.6", FileName = "de_inferno" },
            new MapGameInfo { GameID = "csx", Author = "Christopher \"Barney\" Auty", Description = "Xbox", FileName = "de_inferno" },
            new MapGameInfo { GameID = "cscz", Author = "Christopher \"Barney\" Auty", Description = "CSCZ", FileName = "de_inferno_cz" },
            new MapGameInfo { GameID = "css", Author = "Valve Corporation", Description = "CSS", FileName = "de_inferno" },
            new MapGameInfo { GameID = "csgo", Author = "Valve Corporation", Description = "CS:GO", FileName = "de_inferno" },
            new MapGameInfo { GameID = "cs2", Author = "Valve Corporation", Description = "CS2", FileName = "de_inferno" }
          }
        },
        new Map
        {
          MapID = "mirage",
          IsCompetitive = true,
          Description = "Popular map set in a Middle Eastern city",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "csgo", Author = "Valve Corporation", Description = "CS:GO", FileName = "de_mirage" },
            new MapGameInfo { GameID = "cs2", Author = "Valve Corporation", Description = "CS2", FileName = "de_mirage" }
          }
        },
        new Map
        {
          MapID = "nuke",
          IsCompetitive = true,
          Description = "One of the original defusal maps, has been continuously updated and is one of the most challenging maps to play.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cs16", Author = "Jo \"MEEEEDIC\" Bieg", Description = "1.6", FileName = "de_nuke" },
            new MapGameInfo { GameID = "cscz", Author = "Jo \"MEEEEDIC\" Bieg", Description = "CSCZ", FileName = "de_nuke_cz" },
            new MapGameInfo { GameID = "css", Author = "Valve Corporation", Description = "CSS", FileName = "de_nuke" },
            new MapGameInfo { GameID = "csgo", Author = "Valve Corporation", Description = "CS:GO", FileName = "de_nuke" },
            new MapGameInfo { GameID = "cs2", Author = "Valve Corporation", Description = "CS2", FileName = "de_nuke" }
          }
        },
        new Map
        {
          MapID = "overpass",
          IsCompetitive = false,
          Description = "Modern map set in Berlin",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "csgo", Author = "Valve Corporation", Description = "CS:GO", FileName = "de_overpass" },
            new MapGameInfo { GameID = "cs2", Author = "Valve Corporation", Description = "CS2", FileName = "de_overpass" }
          }
        },
        new Map
        {
          MapID = "piranesi",
          IsCompetitive = false,
          Description = "Italian bomb defusal map from Counter-Strike 1.6 and Source.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cs16", Author = "Iikka \"Fingers\" Keränen", Description = "1.6", FileName = "de_piranesi" },
            new MapGameInfo { GameID = "csx", Author = "Iikka \"Fingers\" Keränen", Description = "Xbox", FileName = "de_piranesi" },
            new MapGameInfo { GameID = "cscz", Author = "Iikka \"Fingers\" Keränen", Description = "CSCZ", FileName = "de_piranesi_cz" },
            new MapGameInfo { GameID = "css", Author = "Iikka \"Fingers\" Keränen", Description = "CSS", FileName = "de_piranesi" }
          }
        },
        new Map
        {
          MapID = "port",
          IsCompetitive = false,
          Description = "Bomb defusal map set at a seaport, introduced in Counter-Strike: Source.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "css", Author = "Dave \"Driller\" Riller", Description = "CSS", FileName = "de_port" }
          }
        },
        new Map
        {
          MapID = "prodigy",
          IsCompetitive = false,
          Description = "Industrial bomb defusal map added in Counter-Strike beta 4.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cs16", Author = "Alex \"Hobbit\" Manilov", Description = "1.6", FileName = "de_prodigy" },
            new MapGameInfo { GameID = "csx", Author = "Alex \"Hobbit\" Manilov", Description = "Xbox", FileName = "de_prodigy" },
            new MapGameInfo { GameID = "cscz", Author = "Alex \"Hobbit\" Manilov", Description = "CSCZ", FileName = "de_prodigy_cz" },
            new MapGameInfo { GameID = "css", Author = "Alex \"Hobbit\" Manilov", Description = "CSS", FileName = "de_prodigy" }
          }
        },
        new Map
        {
          MapID = "sienna",
          IsCompetitive = false,
          Description = "Italian bomb defusal map released for Counter-Strike: Condition Zero.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cscz", Author = "David Johnston", Description = "CSCZ", FileName = "de_sienna_cz" }
          }
        },
        new Map
        {
          MapID = "stadium",
          IsCompetitive = false,
          Description = "Bomb defusal map set in a stadium, released for Counter-Strike Xbox and Condition Zero.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "csx", Author = "Christopher \"Barney\" Auty", Description = "Xbox", FileName = "de_stadium" },
            new MapGameInfo { GameID = "cscz", Author = "Christopher \"Barney\" Auty", Description = "CSCZ", FileName = "de_stadium_cz" }
          }
        },
        new Map
        {
          MapID = "storm",
          IsCompetitive = false,
          Description = "Bomb defusal map from Counter-Strike 1.6.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cs16", Author = "Daank", Description = "1.6", FileName = "de_storm" }
          }
        },
        new Map
        {
          MapID = "survivor",
          IsCompetitive = false,
          Description = "Bomb defusal map from Counter-Strike 1.6.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cs16", Author = "3d_Mike", Description = "1.6", FileName = "de_survivor" }
          }
        },
        new Map
        {
          MapID = "tides",
          IsCompetitive = false,
          Description = "Coastal bomb defusal map released for Counter-Strike Xbox and Condition Zero.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "csx", Author = "David Johnston", Description = "Xbox", FileName = "de_tides" },
            new MapGameInfo { GameID = "cscz", Author = "David Johnston", Description = "CSCZ", FileName = "de_tides_cz" },
            new MapGameInfo { GameID = "css", Author = "David Johnston", Description = "CSS", FileName = "de_tides" }
          }
        },
        new Map
        {
          MapID = "torn",
          IsCompetitive = false,
          Description = "Bomb defusal map from Counter-Strike 1.6.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cs16", Author = "Nick \"Crinity\" Coombe, Matt \"Madcross\" Coombe", Description = "1.6", FileName = "de_torn" },
            new MapGameInfo { GameID = "cscz", Author = "Nick \"Crinity\" Coombe, Matt \"Madcross\" Coombe", Description = "CSCZ", FileName = "de_torn_cz" }
          }
        },
        new Map
        {
          MapID = "train",
          IsCompetitive = false,
          Description = "Bomb defusal map set in a train yard, from the original Counter-Strike.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cs16", Author = "Christopher Mair", Description = "1.6", FileName = "de_train" },
            new MapGameInfo { GameID = "cscz", Author = "Christopher Mair", Description = "CSCZ", FileName = "de_train_cz" },
            new MapGameInfo { GameID = "css", Author = "Valve Corporation", Description = "CSS", FileName = "de_train" },
            new MapGameInfo { GameID = "csgo", Author = "Valve Corporation", Description = "CS:GO", FileName = "de_train" },
            new MapGameInfo { GameID = "cs2", Author = "Valve Corporation", Description = "CS2", FileName = "de_train" }
          }
        },
        new Map
        {
          MapID = "truth",
          IsCompetitive = false,
          Description = "Bomb defusal map released for Counter-Strike Xbox and Condition Zero.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "csx", Author = "", Description = "Xbox", FileName = "de_truth" },
            new MapGameInfo { GameID = "cscz", Author = "", Description = "CSCZ", FileName = "de_truth_cz" }
          }
        },
        new Map
        {
          MapID = "tuscan",
          IsCompetitive = false,
          Description = "Italian town bomb defusal map from competitive Counter-Strike 1.6, later added to Global Offensive.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "csgo", Author = "Colin \"brute\" Volrath, CatFood", Description = "CS:GO", FileName = "de_tuscan" }
          }
        },
        new Map
        {
          MapID = "vertigo",
          IsCompetitive = false,
          Description = "Skyscraper construction site map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "cs16", Author = "Christopher \"Barney\" Auty", Description = "1.6", FileName = "de_vertigo" },
            new MapGameInfo { GameID = "cscz", Author = "Christopher \"Barney\" Auty", Description = "CSCZ", FileName = "de_vertigo" },
            new MapGameInfo { GameID = "csgo", Author = "Valve Corporation", Description = "CS:GO", FileName = "de_vertigo" },
            new MapGameInfo { GameID = "cs2", Author = "Valve Corporation", Description = "CS2", FileName = "de_vertigo" }
          }
        },
        new Map
        {
          MapID = "vostok",
          IsCompetitive = false,
          Description = "Russian bomb defusal map released for Counter-Strike Xbox and Condition Zero.",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "csx", Author = "", Description = "Xbox", FileName = "de_vostok" },
            new MapGameInfo { GameID = "cscz", Author = "", Description = "CSCZ", FileName = "de_vostok_cz" }
          }
        }
      };

      foreach (var map in maps)
      {
        map.Type ??= MapDisplay.InferCounterStrikeType(map) ?? MapType.Uncategorized;
      }

      return maps;
    }
  }
}