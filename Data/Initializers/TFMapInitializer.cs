using ASP_site.Models;

namespace ASP_site.Data.Initializers
{
  public static class TFMapInitializer
  {
    public static Map[] GetMaps()
    {
      return new Map[]
      {
        new Map
        {
          MapID = "2chemicalv2",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 3v3 - 8v8. 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "2chemicalv2", Author = "", Description = "Capture the Flag, 3v3 - 8v8. 2 MIRV", SuggestedTeamSizes = new List<int> { 3, 4, 5, 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "2fort",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "2fort - Classic Team Fortress map featuring two bases connected by a bridge over water - Industrial setting",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "qwtf", FileName = "2fort5", Author = "", Description = "QWTF" },
            new MapGameInfo { GameID = "tfc", FileName = "2fort", Author = "Valve Corporation", Description = "TFC" },
            new MapGameInfo { GameID = "tfc", FileName = "2kfort5_lg", Author = "", Description = "Capture the Flag, 3v3 - 8v8. 0 MIRV", SuggestedTeamSizes = new List<int> { 3, 4, 5, 6, 7, 8 } },
            new MapGameInfo { GameID = "ff", FileName = "ff_2fort", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "tf2", FileName = "2fort", Author = "Valve Corporation", Description = "TF2" }
          }
        },
        new Map
        {
          MapID = "2mesa3",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "2mesa3 - Classic Team Fortress map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_2mesa3_classic", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "tfc", FileName = "2mesa3_lg", Author = "", Description = "Capture the Flag, 4v4 - 8v8. 1 MIRV", SuggestedTeamSizes = new List<int> { 4, 5, 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "2morforever",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "2morforever - Non-competitive map - too tight to play",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_2morforever", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "2small2push",
          IsCompetitive = false,
          Type = MapType.OneFlag,
          Description = "One Flag, 2v2 - 4v4. 0 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "2small2push", Author = "", Description = "One Flag, 2v2 - 4v4. 0 MIRV", SuggestedTeamSizes = new List<int> { 2, 3, 4 } }
          }
        },
        new Map
        {
          MapID = "2trof",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "2trof_b3 - Competitive TFC map with 0 MIRV grenades",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "2trof_b3", Author = "", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "55",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 2v2 - 3v3, 6v6. 1 MIRV. probably demo only if using mirv",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "55", Author = "", Description = "Capture the Flag, 2v2 - 3v3, 6v6. 1 MIRV. probably demo only if using mirv", SuggestedTeamSizes = new List<int> { 2, 3, 6 } }
          }
        },
        new Map
        {
          MapID = "aardvark",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "aardvark - Non-competitive map - too big? can be 5v5?",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_aardvark", Author = "", Description = "FF" }
          }
        },
        new Map
          {
            MapID = "acropolis2",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 4v4 - 5v5, 7v7 - 8v8. 1 - 2 MIRV. demo is a given, hw can be discussed if allowed",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "acropolis2", Author = "", Description = "Capture the Flag, 4v4 - 5v5, 7v7 - 8v8. 1 - 2 MIRV. demo is a given, hw can be discussed if allowed", SuggestedTeamSizes = new List<int> { 4, 5, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "alchimy",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "alchimy - Fortress Forever map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_alchimy_b1", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "tfc", FileName = "alchimy_l2", Author = "", Description = "Capture the Flag, 4v4 - 5v5, 7v7 - 8v8. 1 - 2 MIRV. 1 mirv 2 engy or 2 mirv 1 engy for 4v4/8v8, 1 mirv otherwise", SuggestedTeamSizes = new List<int> { 4, 5, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "ameliorate",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "ameliorate - Fortress Forever map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_ameliorate_b2", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "tfc", FileName = "ameliorate_b4", Author = "", Description = "Competitive TFC map with 2 MIRV grenades" }
          }
        },
        new Map
        {
          MapID = "amped",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "amped - Uncategorized map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_amped", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "annex",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "annex_b1 - Competitive TFC map with 1 MIRV grenade",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "annex_b1", Author = "", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "anticitizen",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "anticitizen - Attack Defend map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_anticitizen", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "arendal_l_rc1",
          IsCompetitive = false,
          Type = MapType.AttackVsDefend,
          Description = "Attack vs Defend, 8v8 - 10v10. 3 MIRV. 2 hw limit",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "arendal_l_rc1", Author = "", Description = "Attack vs Defend, 8v8 - 10v10. 3 MIRV. 2 hw limit", SuggestedTeamSizes = new List<int> { 8, 9, 10 } }
          }
        },
        new Map
        {
          MapID = "argon",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "argon - Uncategorized map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_argon_beta_1", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "asti_r",
          IsCompetitive = false,
          Type = MapType.AttackVsDefend,
          Description = "Attack vs Defend, 3v3 - 6v6. 0 - 2 MIRV. starting at 4v4 use 1 mirv, 6v6 use 2",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "asti_r", Author = "", Description = "Attack vs Defend, 3v3 - 6v6. 0 - 2 MIRV. starting at 4v4 use 1 mirv, 6v6 use 2", SuggestedTeamSizes = new List<int> { 3, 4, 5, 6 } }
          }
        },
        new Map
        {
          MapID = "attac_b9",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 4v4, 8v8. 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "attac_b9", Author = "", Description = "Capture the Flag, 4v4, 8v8. 2 MIRV", SuggestedTeamSizes = new List<int> { 4, 8 } }
          }
        },
        new Map
        {
          MapID = "attribute",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "attribute - Uncategorized map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_attribute_b2", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "auto_fuerte_",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 3v3 - 8v8. 0 - 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "auto_fuerte_", Author = "", Description = "Capture the Flag, 3v3 - 8v8. 0 - 2 MIRV", SuggestedTeamSizes = new List<int> { 3, 4, 5, 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "avanti",
          IsCompetitive = false,
          Type = MapType.AttackVsDefend,
          Description = "avanti - Attack/Defend map - Town setting",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "avanti", Author = "Valve Corporation", Description = "Attack vs Defend, 5v5 - 8v8. 2 - 3 MIRV. 2 for 5v5 and 6v6, 3 for 7v7 and 8v8, 2 hw limit", SuggestedTeamSizes = new List<int> { 5, 6, 7, 8 } },
            new MapGameInfo { GameID = "ff", FileName = "ff_avanti_classic", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "avit",
          IsCompetitive = false,
          Type = MapType.AttackVsDefend,
          Description = "Attack vs Defend, 5v5 - 8v8. 3 MIRV. 1 - 2 hw limit",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "avit", Author = "", Description = "Attack vs Defend, 5v5 - 8v8. 3 MIRV. 1 - 2 hw limit", SuggestedTeamSizes = new List<int> { 5, 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "baconbowl_r",
          IsCompetitive = false,
          Type = MapType.AttackVsDefend,
          Description = "Attack vs Defend, 5v5 - 8v8. 2 - 3 MIRV. 1 - 2 hw limit",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "baconbowl_r", Author = "", Description = "Attack vs Defend, 5v5 - 8v8. 2 - 3 MIRV. 1 - 2 hw limit", SuggestedTeamSizes = new List<int> { 5, 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "baked",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "baked - Fortress Forever map by churchmouth",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_baked_b2", Author = "churchmouth", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "badlands",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "badlands - Capture the Flag map - Desert Canyon setting",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "badlands", Author = "Valve Corporation", Description = "TFC" },
            new MapGameInfo { GameID = "tf2", FileName = "cp_badlands", Author = "Valve Corporation", Description = "TF2" }
          }
        },
        new Map
        {
          MapID = "bases",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 4v4, 8v8. 1 MIRV. hw defense, demo offense",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_bases", Author = "", Description = "Fortress Forever map - don't det generator during prematch" },
            new MapGameInfo { GameID = "tfc", FileName = "bases2k3", Author = "", Description = "Capture the Flag, 4v4, 8v8. 1 MIRV. hw defense, demo offense", SuggestedTeamSizes = new List<int> { 4, 8 } }
          }
        },
        new Map
        {
          MapID = "bayeux",
          IsCompetitive = false,
          Type = MapType.AttackVsDefend,
          Description = "Attack vs Defend, 5v5 - 8v8. 3 MIRV. 2 hw limit",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "bayeux", Author = "", Description = "Attack vs Defend, 5v5 - 8v8. 3 MIRV. 2 hw limit", SuggestedTeamSizes = new List<int> { 5, 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "bf_ssb",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 4v4 - 5v5, 8v8. 1 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "bf_ssb", Author = "", Description = "Capture the Flag, 4v4 - 5v5, 8v8. 1 MIRV", SuggestedTeamSizes = new List<int> { 4, 5, 8 } }
          }
        },
        new Map
        {
          MapID = "bigzag",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "bigzag - Competitive QWTF and FO map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "qwtf", FileName = "etf-bigzag_b1", Author = "", Description = "QTF" }
          }
        },
        new Map
        {
          MapID = "bleepbloop",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "bleepbloop - Fortress Forever map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_bleepbloop_b3", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "blis_2fort",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "blis_2fort - 3v3 map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_blis_2fort", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "blitzkrieg2",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "blitzkrieg2 - Competitive QWTF and FO map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "qwtf", FileName = "blitzkrieg2", Author = "", Description = "QTF" }
          }
        },
        new Map
        {
          MapID = "blockfort",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "blockfort - Uncategorized map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_blockfort", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "bloodtube",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 9v9. 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "bloodtube", Author = "", Description = "Capture the Flag, 9v9. 2 MIRV", SuggestedTeamSizes = new List<int> { 9 } }
          }
        },
        new Map
        {
          MapID = "blugiant_l",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 5v5, 7v7. 1 - 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "blugiant_l", Author = "", Description = "Capture the Flag, 5v5, 7v7. 1 - 2 MIRV", SuggestedTeamSizes = new List<int> { 5, 7 } }
          }
        },
        new Map
        {
          MapID = "blutopia",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 3v3 - 8v8. 1 - 2 MIRV. mirvs based on game size",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "blutopia", Author = "", Description = "Capture the Flag, 3v3 - 8v8. 1 - 2 MIRV. mirvs based on game size", SuggestedTeamSizes = new List<int> { 3, 4, 5, 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "boketto",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "boketto - Fortress Forever map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_boketto_b1", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "boot_camp",
          IsCompetitive = false,
          Type = MapType.Fun,
          Description = "boot_camp - Training map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "boot_camp", Author = "Valve Corporation", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "bounce",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "bounce - Capture the Flag map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "bounce", Author = "Valve Corporation", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "breakout_adl",
          IsCompetitive = false,
          Type = MapType.AttackVsDefend,
          Description = "Attack vs Defend, 5v5 - 8v8. 2 - 3 MIRV. 2 for 5v5 and 6v6, 3 for 7v7 and 8v8, 2 hw limit",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "breakout_adl", Author = "", Description = "Attack vs Defend, 5v5 - 8v8. 2 - 3 MIRV. 2 for 5v5 and 6v6, 3 for 7v7 and 8v8, 2 hw limit", SuggestedTeamSizes = new List<int> { 5, 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "brutalist",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "brutalist - new TFC map by Manu",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "brutalist_b6", Author = "Manu", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "canal",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "canal_b7 - Competitive QWTF and FO map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "qwtf", FileName = "canal_b7", Author = "", Description = "QTF" }
          }
        },
        new Map
        {
          MapID = "canalzone",
          IsCompetitive = false,
          Type = MapType.ControlPoint,
          Description = "canalzone - Command Point map - Industrial setting",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "canalzone", Author = "Valve Corporation", Description = "Control Point, 8v8. 2 - 3 MIRV. 2 hw limit", SuggestedTeamSizes = new List<int> { 8 } }
          }
        },
        new Map
        {
          MapID = "cannon",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 5v5 - 8v8. 1 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_cannon", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "tfc", FileName = "cannon", Author = "", Description = "Capture the Flag, 5v5 - 8v8. 1 MIRV", SuggestedTeamSizes = new List<int> { 5, 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "casbah",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "casbah - Capture the Flag map - Town setting",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "casbah", Author = "Valve Corporation", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "catharsis",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "catharsis",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_catharsis_b4", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "tfc", FileName = "catharsis_b1", Author = "", Description = "Competitive TFC map with 1 MIRV grenade" }
          }
        },
        new Map
        {
          MapID = "ceasefire",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 4v4 - 8v8. 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "ceasefire", Author = "", Description = "Capture the Flag, 4v4 - 8v8. 2 MIRV", SuggestedTeamSizes = new List<int> { 4, 5, 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "changeofpace",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "changeofpace - Fortress Forever map - can be 3v3",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_changeofpace", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "chaos",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 2v2 - 3v3, 6v6. 1 MIRV. 1 mirv for 3v3 and 6v6",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "chaos", Author = "", Description = "Capture the Flag, 2v2 - 3v3, 6v6. 1 MIRV. 1 mirv for 3v3 and 6v6", SuggestedTeamSizes = new List<int> { 2, 3, 6 } }
          }
        },
        new Map
        {
          MapID = "chaos2_b2",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 3v3 - 4v4, 6v6. 1 - 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "chaos2_b2", Author = "", Description = "Capture the Flag, 3v3 - 4v4, 6v6. 1 - 2 MIRV", SuggestedTeamSizes = new List<int> { 3, 4, 6 } }
          }
        },
        new Map
        {
          MapID = "chemfort_l",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 3v3 - 8v8. 1 - 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "chemfort_l", Author = "", Description = "Capture the Flag, 3v3 - 8v8. 1 - 2 MIRV", SuggestedTeamSizes = new List<int> { 3, 4, 5, 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "chemflow",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 3v3 - 8v8. 1 - 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "chemflow", Author = "", Description = "Capture the Flag, 3v3 - 8v8. 1 - 2 MIRV", SuggestedTeamSizes = new List<int> { 3, 4, 5, 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "chimkeyz",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 3v3 - 8v8. 0 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_chimkeyz_b5", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "tfc", FileName = "chimkey_l", Author = "", Description = "Capture the Flag, 3v3 - 8v8. 0 MIRV", SuggestedTeamSizes = new List<int> { 3, 4, 5, 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "circa",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "circa - 5v5 map by fruitcake",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_circa_b2", Author = "fruitcake", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "cmhf",
          IsCompetitive = false,
          Type = MapType.AttackVsDefend,
          Description = "Attack vs Defend, 7v7 - 8v8. 3 MIRV. 2 hw limit",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "cmhf", Author = "", Description = "Attack vs Defend, 7v7 - 8v8. 3 MIRV. 2 hw limit", SuggestedTeamSizes = new List<int> { 7, 8 } }
          }
        },
        new Map
        {
          MapID = "coast_l",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 2v2 - 6v6. 0 - 1 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "coast_l", Author = "", Description = "Capture the Flag, 2v2 - 6v6. 0 - 1 MIRV", SuggestedTeamSizes = new List<int> { 2, 3, 4, 5, 6 } }
          }
        },
        new Map
        {
          MapID = "coast2",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 2v2 - 6v6. 0 - 1 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "coast2", Author = "", Description = "Capture the Flag, 2v2 - 6v6. 0 - 1 MIRV", SuggestedTeamSizes = new List<int> { 2, 3, 4, 5, 6 } }
          }
        },
        new Map
        {
          MapID = "complex",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "complex - 3v3 map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_complex_b2", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "congestus_lg",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 2v2 - 8v8. 0 - 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "congestus_lg", Author = "", Description = "Capture the Flag, 2v2 - 8v8. 0 - 2 MIRV", SuggestedTeamSizes = new List<int> { 2, 3, 4, 5, 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "cornfield",
          IsCompetitive = false,
          Type = MapType.AttackVsDefend,
          Description = "Attack vs Defend, 5v5 - 8v8. 2 - 3 MIRV. 1 hw limit (5v5 - 6v6) 2 hw limit (7v7 - 8v8)",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "cornfield", Author = "", Description = "Attack vs Defend, 5v5 - 8v8. 2 - 3 MIRV. 1 hw limit (5v5 - 6v6) 2 hw limit (7v7 - 8v8)", SuggestedTeamSizes = new List<int> { 5, 6, 7, 8 } }
          }
        },

        new Map
        {
          MapID = "crossfaded2",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "mm_crossfaded2_b3 - Competitive TFC map with 1 MIRV grenade",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "mm_crossfaded2_b3", Author = "", Description = "TFC" },
            new MapGameInfo { GameID = "tfc", FileName = "mm_crossfaded2_b6", Author = "", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "crossfire",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "crossfire - Capture the Flag map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "crossfire", Author = "Valve Corporation", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "crossover",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "crossover - Fortress Forever map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_crossover", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "crossover2",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "crossover2 - Capture the Flag map - Industrial setting",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "crossover2", Author = "Valve Corporation", Description = "Capture the Flag, 4v4, 8v8. 2 MIRV", SuggestedTeamSizes = new List<int> { 4, 8 } }
          }
        },
        new Map
        {
          MapID = "cranked",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "cranked - Competitive TFC map with 2 MIRV grenades",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "cranked", Author = "", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "cz2",
          IsCompetitive = false,
          Type = MapType.ControlPoint,
          Description = "cz2 - Command Point map - Sewers setting",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "cz2", Author = "", Description = "Control Point, 8v8. 2 - 3 MIRV. 2 hw limit", SuggestedTeamSizes = new List<int> { 8 } },
            new MapGameInfo { GameID = "ff", FileName = "ff_cz2", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "dalequandary",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "dalequandary - Fortress Forever map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_dalequandary_b2", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "darkness_a",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 4v4, 8v8 - 9v9. 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "darkness_a", Author = "", Description = "Capture the Flag, 4v4, 8v8 - 9v9. 2 MIRV", SuggestedTeamSizes = new List<int> { 4, 8, 9 } }
          }
        },
        new Map
        {
          MapID = "datacore",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "datacore - Capture the Flag map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "datacore", Author = "Valve Corporation", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "datchurch",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 3v3 - 4v4, 6v6, 8v8. 1 - 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "datchurch", Author = "", Description = "Capture the Flag, 3v3 - 4v4, 6v6, 8v8. 1 - 2 MIRV", SuggestedTeamSizes = new List<int> { 3, 4, 6, 8 } }
          }
        },
        new Map
        {
          MapID = "demolish",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "demolish",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "demolish_r", Author = "", Description = "Competitive TFC map with 1 MIRV grenade (NO HWGUY)" },
            new MapGameInfo { GameID = "qwtf", FileName = "tfc-demolish_b2", Author = "", Description = "QWTF and FO map" }
          }
        },
        new Map
        {
          MapID = "destroy",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "destroy - Classic simple donut shaped Fortress Forever map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_destroy", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "qwtf", FileName = "ff-destroy3", Author = "", Description = "QWTF and FO map" },
            new MapGameInfo { GameID = "tfc", FileName = "destroy_l", Author = "", Description = "Capture the Flag, 2v2 - 8v8. 0 - 1 MIRV", SuggestedTeamSizes = new List<int> { 2, 3, 4, 5, 6, 7, 8 } },
          }
        },
        new Map
        {
          MapID = "dragongod",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "dragongod - Competitive QWTF and FO map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "qwtf", FileName = "dragongod", Author = "", Description = "QTF" }
          }
        },
        new Map
        {
          MapID = "dropdown",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "dropdown - Uncategorized map by Sh4x",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_dropdown", Author = "Sh4x", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "dustbowl",
          IsCompetitive = false,
          Type = MapType.AttackVsDefend,
          Description = "dustbowl - Attack/Defend map - Desert setting",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "dustbowl", Author = "Valve Corporation", Description = "Attack vs Defend, 6v6 - 8v8. 1 - 3 MIRV. 1 hw limit (6v6) 2 hw limit (7v7 - 8v8)", SuggestedTeamSizes = new List<int> { 6, 7, 8 } },
            new MapGameInfo { GameID = "ff", FileName = "ff_dustbowl", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "tf2", FileName = "cp_dustbowl", Author = "", Description = "One of the initial 6 maps in TF2" }
          }
        },
        new Map
        {
          MapID = "dustplate_a",
          IsCompetitive = false,
          Type = MapType.AttackVsDefend,
          Description = "Attack vs Defend, 6v6 - 8v8. 2 - 3 MIRV. 1 hw limit (6v6) 2 hw limit (7v7 - 8v8)",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "dustplate_a", Author = "", Description = "Attack vs Defend, 6v6 - 8v8. 2 - 3 MIRV. 1 hw limit (6v6) 2 hw limit (7v7 - 8v8)", SuggestedTeamSizes = new List<int> { 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "elusive",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 3v3 - 4v4, 6v6, 8v8. 1 - 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "elusive_2020_v6", Author = "", Description = "Capture the Flag, 3v3 - 4v4, 6v6, 8v8. 1 - 2 MIRV", SuggestedTeamSizes = new List<int> { 3, 4, 6, 8 } }
          }
        },
        new Map
        {
          MapID = "enclave",
          IsCompetitive = true,
          Type = MapType.ReverseCtf,
          Description = "Reverse CTF, 4v4, 8v8. 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "enclave", Author = "", Description = "Reverse CTF, 4v4, 8v8. 2 MIRV", SuggestedTeamSizes = new List<int> { 4, 8 } }
          }
        },
        new Map
        {
          MapID = "entomb",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "entomb_b10 - Competitive TFC map with 1 MIRV grenade",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "entomb_b10", Author = "", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "epicenter",
          IsCompetitive = true,
          Type = MapType.ReverseCtf,
          Description = "epicenter - Reverse Capture the Flag map - Mideast Town setting",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "epicenter", Author = "Valve Corporation", Description = "Reverse CTF, 4v4, 8v8. 2 MIRV", SuggestedTeamSizes = new List<int> { 4, 8 } },
            new MapGameInfo { GameID = "ff", FileName = "ff_epicenter", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "epitaph",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 2v2 - 3v3, 6v6. 0 - 1 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "epitaph", Author = "", Description = "Capture the Flag, 2v2 - 3v3, 6v6. 0 - 1 MIRV", SuggestedTeamSizes = new List<int> { 2, 3, 6 } }
          }
        },
        new Map
        {
          MapID = "evenflow",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "evenflow - 3v3 map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_evenflow_b2", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "tfc", FileName = "evenflow_lg", Author = "", Description = "Capture the Flag, 2v2 - 3v3, 5v5 - 6v6. 0 - 1 MIRV", SuggestedTeamSizes = new List<int> { 2, 3, 5, 6 } },
          }
        },
        new Map
        {
          MapID = "fidd",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "fidd - Fortress Forever map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_fidd_l", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "flagrun",
          IsCompetitive = false,
          Type = MapType.ReverseCtf,
          Description = "flagrun - Capture the Flag Variant map - Desert Town setting",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "flagrun", Author = "Valve Corporation", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "flare",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "flare - Uncategorized map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_flare", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "flashpoint",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "flashpoint - Uncategorized map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_flashpoint_b3_fix", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "flow",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "flow - Uncategorized map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_flowb2", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "frenzy",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "frenzy - Capture the Flag map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "frenzy", Author = "Valve Corporation", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "frog_r",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 4v4, 8v8. 0 - 1 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "frog_r", Author = "", Description = "Capture the Flag, 4v4, 8v8. 0 - 1 MIRV", SuggestedTeamSizes = new List<int> { 4, 8 } }
          }
        },
        new Map
        {
          MapID = "fry_baked_lg",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 3v3 - 4v4, 6v6, 8v8. 1 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "fry_baked_lg", Author = "", Description = "Capture the Flag, 3v3 - 4v4, 6v6, 8v8. 1 MIRV", SuggestedTeamSizes = new List<int> { 3, 4, 6, 8 } }
          }
        },
        new Map
        {
          MapID = "fry_complex",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 2v2 - 8v8. 0 - 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "fry_complex", Author = "", Description = "Capture the Flag, 2v2 - 8v8. 0 - 2 MIRV", SuggestedTeamSizes = new List<int> { 2, 3, 4, 5, 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "fry_morfort",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 2v2. 0 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "fry_morfort", Author = "", Description = "Capture the Flag, 2v2. 0 MIRV", SuggestedTeamSizes = new List<int> { 2 } }
          }
        },
        new Map
        {
          MapID = "gasworks",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "gasworks - Capture the Flag map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "gasworks", Author = "Valve Corporation", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "goldcoast",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 4v4, 8v8. 1 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "goldcoast", Author = "", Description = "Capture the Flag, 4v4, 8v8. 1 MIRV", SuggestedTeamSizes = new List<int> { 4, 8 } }
          }
        },
        new Map
        {
          MapID = "h4rdcore",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "h4rdcore - Team Fortress map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "qwtf", FileName = "h4rdcore_b2", Author = "", Description = "QWTF and FO map" }
          }
        },
        new Map
        {
          MapID = "hammer2",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "hammer2_b4 - Competitive TFC map with 1 MIRV grenade",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "hammer2_b4", Author = "", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "haste_r",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 2v2 - 8v8. 0 - 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "haste_r", Author = "", Description = "Capture the Flag, 2v2 - 8v8. 0 - 2 MIRV", SuggestedTeamSizes = new List<int> { 2, 3, 4, 5, 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "hectic",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "hectic_b3 - Competitive TFC map with 1 MIRV grenade",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "hectic_b3", Author = "", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "hellion",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "hellion - Classic Fortress Forever map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_hellion_classic_b3", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "tfc", FileName = "hellion", Author = "", Description = "Capture the Flag, 2v2 - 8v8. 0 - 1 MIRV", SuggestedTeamSizes = new List<int> { 2, 3, 4, 5, 6, 7, 8 } },
          }
        },
        new Map
        {
          MapID = "high_flag",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "high_flag - Fortress Forever map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_high_flag_b4", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "tfc", FileName = "high_flag", Author = "", Description = "Capture the Flag, 3v3 - 8v8. 1 - 2 MIRV", SuggestedTeamSizes = new List<int> { 3, 4, 5, 6, 7, 8 } },
          }
        },
        new Map
        {
          MapID = "hollow",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "hollow - Uncategorized map - neon broken now?",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_hollow_b4", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "hunted",
          IsCompetitive = false,
          Type = MapType.Assassination,
          Description = "hunted - Assassination/Escort map - Military setting",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "hunted", Author = "Valve Corporation", Description = "TFC" },
            new MapGameInfo { GameID = "ff", FileName = "ff_hunted", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "hwguyz2",
          IsCompetitive = false,
          Type = MapType.Fun,
          Description = "Fun, 2v2 - 8v8. all the mirvs",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "hwguyz2", Author = "", Description = "Fun, 2v2 - 8v8. all the mirvs", SuggestedTeamSizes = new List<int> { 2, 3, 4, 5, 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "ibex",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "ibex - Fortress Forever map - don't break glass during prematch - can be 3v3",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_ibex_b1", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "jager_beta1",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 2v2 - 6v6. 1 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "jager_beta1", Author = "", Description = "Capture the Flag, 2v2 - 6v6. 1 MIRV", SuggestedTeamSizes = new List<int> { 2, 3, 4, 5, 6 } }
          }
        },
        new Map
        {
          MapID = "japanesecastles",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "japanese castles",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_japanesecastles_b1", Author = "", Description = " 3v3 map - can be 4v4 - not on pickup server" },
            new MapGameInfo { GameID = "qwtf", FileName = "japanc", Author = "", Description = "QWTF and FO map" }
          }
        },
        new Map
        {
          MapID = "juno",
          IsCompetitive = false,
          Type = MapType.AttackVsDefend,
          Description = "Attack vs Defend, 5v5 - 8v8. 2 - 3 MIRV. 1 hw limit (5v5 - 6v6) 2 hw limit (7v7 - 8v8)",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "juno", Author = "", Description = "Attack vs Defend, 5v5 - 8v8. 2 - 3 MIRV. 1 hw limit (5v5 - 6v6) 2 hw limit (7v7 - 8v8)", SuggestedTeamSizes = new List<int> { 5, 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "ksour",
          IsCompetitive = false,
          Type = MapType.AttackVsDefend,
          Description = "ksour - Invade Defend map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_ksour", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "tfc", FileName = "ksour", Author = "", Description = "Attack vs Defend, 5v5 - 8v8. 2 - 3 MIRV. 1 hw limit (5v5 - 6v6) 2 hw limit (7v7 - 8v8)", SuggestedTeamSizes = new List<int> { 5, 6, 7, 8 } },
          }
        },
        new Map
        {
          MapID = "lambda_bunker",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "lambda_bunker - Capture the Flag map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "lambda_bunker", Author = "Valve Corporation", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "lastresport_b8",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "lastresport_b8 - Team Fortress map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "qwtf", FileName = "lastresport_b8", Author = "", Description = "QWTF and FO map" }
          }
        },
        new Map
        {
          MapID = "magelli",
          IsCompetitive = false,
          Type = MapType.AttackVsDefend,
          Description = "Attack vs Defend, 5v5 - 8v8. 2 - 3 MIRV. 1 hw limit (5v5 - 6v6) 2 hw limit (7v7 - 8v8)",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "magelli", Author = "", Description = "Attack vs Defend, 5v5 - 8v8. 2 - 3 MIRV. 1 hw limit (5v5 - 6v6) 2 hw limit (7v7 - 8v8)", SuggestedTeamSizes = new List<int> { 5, 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "maya",
          IsCompetitive = false,
          Type = MapType.AttackVsDefend,
          Description = "Attack vs Defend, 6v6. 2 MIRV. 1 hw limit",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "maya", Author = "", Description = "Attack vs Defend, 6v6. 2 MIRV. 1 hw limit", SuggestedTeamSizes = new List<int> { 6 } }
          }
        },
        new Map
        {
          MapID = "medieval",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "medieval - Team Fortress map in a medieval setting",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_medieval_b11", Author = "elmo", Description = "FF" },
            new MapGameInfo { GameID = "qwtf", FileName = "ff-medievalr", Author = "", Description = "QWTF and FO map" }
          }
        },
        new Map
        {
          MapID = "monkey",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "monkey - Fortress Forever map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_monkey", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "tfc", FileName = "monkey_l", Author = "", Description = "Capture the Flag, 2v2 - 8v8. 0 - 1 MIRV", SuggestedTeamSizes = new List<int> { 2, 3, 4, 5, 6, 7, 8 } },
          }
        },
        new Map
        {
          MapID = "mortality",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "mortality - Classic Team Fortress map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_mortality_gz_b1", Author = "", Description = "Fortress Forever map - can be 3v3 maybe with no top?" },
            new MapGameInfo { GameID = "tfc", FileName = "mortality_c_b3", Author = "", Description = "Competitive TFC map with 1 MIRV grenade" },
            new MapGameInfo { GameID = "qwtf", FileName = "ff-mortality", Author = "", Description = "QWTF and FO map" },
            new MapGameInfo { GameID = "tfc", FileName = "mortality_l", Author = "", Description = "Capture the Flag, 4v4 - 8v8. 1 MIRV", SuggestedTeamSizes = new List<int> { 4, 5, 6, 7, 8 } },
          }
        },
        new Map
        {
          MapID = "mulch_dm",
          IsCompetitive = false,
          Type = MapType.Fun,
          Description = "mulch_dm - 1v1 map by churchmouth",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_mulch_dm", Author = "churchmouth", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "mulch_trench_lg",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 4v4, 7v7 - 8v8. 1 - 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "mulch_trench_lg", Author = "", Description = "Capture the Flag, 4v4, 7v7 - 8v8. 1 - 2 MIRV", SuggestedTeamSizes = new List<int> { 4, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "mystique",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "mystique - Fortress Forever map by fruitcake",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_mystique_a4", Author = "fruitcake", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "myth",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "myth - 2v2 map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_myth_b2", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "tfc", FileName = "myth_mesa_v3", Author = "", Description = "Capture the Flag, 4v4 - 8v8. 1 MIRV", SuggestedTeamSizes = new List<int> { 4, 5, 6, 7, 8 } },
          }
        },
        new Map
        {
          MapID = "napoli",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "napoli - Invade Defend map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_napoli", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "nyoom",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "nyoom - Competitive TFC map with 1 MIRV grenade",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "nyoom", Author = "", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "nyx",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "nyx - Fortress Forever map by churchmouth, remaking supersumo TFC map ss_nyx",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_nyx_b2", Author = "churchmouth", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "oblivion",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "oblivion - Fortress Forever map by fruitcake",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_oblivion_b5", Author = "fruitcake", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "openfire",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "openfire - ",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_openfire", Author = "", Description = "2v2 map - can be 3v3" },
            new MapGameInfo { GameID = "qwtf", FileName = "openfire", Author = "", Description = "QWTF and FO map played 4v4" },
            new MapGameInfo { GameID = "qwtf", FileName = "propenfire", Author = "", Description = "QWTF and FO map played 4v4" },
            new MapGameInfo { GameID = "tfc", FileName = "openfire", Author = "", Description = "TFC map" },
            new MapGameInfo { GameID = "tfc", FileName = "openfire_lowgrens", Author = "", Description = "Capture the Flag, 2v2 - 8v8. 0 - 2 MIRV", SuggestedTeamSizes = new List<int> { 2, 3, 4, 5, 6, 7, 8 } },
          }
        },
        new Map
        {
          MapID = "oppose",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "oppose - Fortress Forever map by churchmouth",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_oppose_b4", Author = "churchmouth", Description = "FF" },
            new MapGameInfo { GameID = "tfc", FileName = "oppose_2k1", Author = "", Description = "Capture the Flag, 4v4, 8v8. 1 MIRV", SuggestedTeamSizes = new List<int> { 4, 8 } },
          }
        },
        new Map
        {
          MapID = "opposition2",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 2v2, 4v4, 8v8. 0 - 1 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "opposition2", Author = "", Description = "Capture the Flag, 2v2, 4v4, 8v8. 0 - 1 MIRV", SuggestedTeamSizes = new List<int> { 2, 4, 8 } }
          }
        },
        new Map
        {
          MapID = "orbit",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "orbit - Fortress Forever map by ian.c.moreno, original TFC map Orbit_l3 by jungle",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "orbit_tfp", Author = "", Description = "Competitive TFC map with 2 MIRV grenades" },
            new MapGameInfo { GameID = "ff", FileName = "ff_orbit_b1", Author = "ian.c.moreno", Description = "Fortress Forever map by ian.c.moreno, original TFC map Orbit_l3 by jungle" },
            new MapGameInfo { GameID = "tfc", FileName = "orbit_l3", Author = "", Description = "Capture the Flag, 4v4 - 8v8. 1 - 2 MIRV", SuggestedTeamSizes = new List<int> { 4, 5, 6, 7, 8 } },
          }
        },
        new Map
        {
          MapID = "osaka_r2",
          IsCompetitive = false,
          Type = MapType.AttackVsDefend,
          Description = "Attack vs Defend, 6v6 - 8v8. 2 - 3 MIRV. 1 hw limit (6v6) 2 hw limit (7v7 - 8v8)",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "osaka_r2", Author = "", Description = "Attack vs Defend, 6v6 - 8v8. 2 - 3 MIRV. 1 hw limit (6v6) 2 hw limit (7v7 - 8v8)", SuggestedTeamSizes = new List<int> { 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "palermo",
          IsCompetitive = false,
          Type = MapType.AttackVsDefend,
          Description = "palermo - Invade Defend map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_palermo", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "tfc", FileName = "palermo", Author = "", Description = "Attack vs Defend, 6v6 - 8v8. 2 - 3 MIRV. 1 hw limit (6v6) 2 hw limit (7v7 - 8v8)", SuggestedTeamSizes = new List<int> { 6, 7, 8 } },
          }
        },
        new Map
        {
          MapID = "pdh_r",
          IsCompetitive = false,
          Type = MapType.AttackVsDefend,
          Description = "Attack vs Defend, 5v5 - 8v8. 2 - 3 MIRV. 1 hw limit (5v5 - 6v6) 2 hw limit (7v7 - 8v8)",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "pdh_r", Author = "", Description = "Attack vs Defend, 5v5 - 8v8. 2 - 3 MIRV. 1 hw limit (5v5 - 6v6) 2 hw limit (7v7 - 8v8)", SuggestedTeamSizes = new List<int> { 5, 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "penalosa_5v5",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 3v3, 5v5 - 7v7. 1 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "penalosa_5v5", Author = "", Description = "Capture the Flag, 3v3, 5v5 - 7v7. 1 MIRV", SuggestedTeamSizes = new List<int> { 3, 5, 6, 7 } }
          }
        },
        new Map
        {
          MapID = "phantom",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "phantom - Team Fortress map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_phantom_r", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "qwtf", FileName = "ff-phantomr", Author = "", Description = "QWTF and FO map" },
            new MapGameInfo { GameID = "tfc", FileName = "phantom", Author = "", Description = "Capture the Flag, 3v3 - 4v4, 6v6, 8v8. 1 - 2 MIRV", SuggestedTeamSizes = new List<int> { 3, 4, 6, 8 } },
          }
        },
        new Map
        {
          MapID = "phishkey_a10",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 4v4, 8v8. 1 - 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "phishkey_a10", Author = "", Description = "Capture the Flag, 4v4, 8v8. 1 - 2 MIRV", SuggestedTeamSizes = new List<int> { 4, 8 } }
          }
        },
        new Map
        {
          MapID = "pineapple",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "pineapple - Team Fortress map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "qwtf", FileName = "pineapple_b3", Author = "", Description = "QWTF and FO map" }
          }
        },
        new Map
        {
          MapID = "pitfall",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "pitfall - Fortress Forever map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_pitfall", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "tfc", FileName = "pitfall", Author = "", Description = "Capture the Flag, 4v4 - 5v5, 8v8. 2 MIRV", SuggestedTeamSizes = new List<int> { 4, 5, 8 } },
          }
        },
        new Map
        {
          MapID = "plasma",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "plasma - 3v3 map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_plasma_beta1", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "prolifique",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "prolifique - Fortress Forever map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_prolifique_b2", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "tfc", FileName = "prolifique2_b7", Author = "", Description = "Competitive TFC map with 1 MIRV grenade" },
            new MapGameInfo { GameID = "tfc", FileName = "prolifique2_b10", Author = "", Description = "Competitive TFC map with 1 MIRV grenade" },
            new MapGameInfo { GameID = "tfc", FileName = "prolifique", Author = "", Description = "Capture the Flag, 4v4 - 6v6, 8v8. 1 MIRV", SuggestedTeamSizes = new List<int> { 4, 5, 6, 8 } },
          }
        },
        new Map
        {
          MapID = "propinquity",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "propinquity - Team Fortress map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_propinquity_b4", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "qwtf", FileName = "ff-propinquity_b2", Author = "", Description = "QWTF and FO map" }
          }
        },
        new Map
        {
          MapID = "protein",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "protein - Uncategorized map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_protein", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "proton",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 4v4, 8v8. 1 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "proton_l", Author = "", Description = "Capture the Flag, 4v4, 8v8. 1 MIRV", SuggestedTeamSizes = new List<int> { 4, 8 } },
            new MapGameInfo { GameID = "qwtf", FileName = "proton", Author = "", Description = "QWTF and FO map" }
          }
        },
        new Map
        {
          MapID = "push",
          IsCompetitive = false,
          Type = MapType.OneFlag,
          Description = "push - Football map - Industrial setting",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "push", Author = "Valve Corporation", Description = "One Flag, 2v2 - 3v3. 0 - 1 MIRV. demo", SuggestedTeamSizes = new List<int> { 2, 3 } }
          }
        },
        new Map
        {
          MapID = "quark",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "quark - 3v3 map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_quark", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "tfc", FileName = "quark", Author = "", Description = "Capture the Flag, 2v2 - 3v3, 5v5 - 6v6. 0 - 1 MIRV", SuggestedTeamSizes = new List<int> { 2, 3, 5, 6 } },
          }
        },
        new Map
        {
          MapID = "raiden3",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "raiden3 - Fortress Forever map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_raiden3_b1", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "raiden6",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 4v4, 8v8. 1 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "raiden6", Author = "", Description = "Capture the Flag, 4v4, 8v8. 1 MIRV", SuggestedTeamSizes = new List<int> { 4, 8 } }
          }
        },
        new Map
        {
          MapID = "rapidcore",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "rapidcore - Capture the Flag map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "rapidcore", Author = "Valve Corporation", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "rasen",
          IsCompetitive = false,
          Type = MapType.AttackVsDefend,
          Description = "Attack vs Defend, 6v6 - 7v7. 2 - 3 MIRV. 1 hw limit (6v6) 2 hw limit (7v7)",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "rasen", Author = "", Description = "Attack vs Defend, 6v6 - 7v7. 2 - 3 MIRV. 1 hw limit (6v6) 2 hw limit (7v7)", SuggestedTeamSizes = new List<int> { 6, 7 } }
          }
        },
        new Map
        {
          MapID = "ravelin",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "ravelin - Reverse Capture the Flag map - Industrial setting",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "ravelin", Author = "Valve Corporation", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "redgiant",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "redgiant - Fortress Forever map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_redgiant", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "tfc", FileName = "redgiant", Author = "", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "reloaded",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "reloaded - Fortress Forever map by churchmouth",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_reloaded_b1", Author = "churchmouth", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "resolve",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "resolve - Fortress Forever map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_resolve_b2", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "respite",
          IsCompetitive = false,
          Type = MapType.AttackVsDefend,
          Description = "Attack vs Defend, 6v6 - 8v8. 2 - 3 MIRV. 1 hw limit (6v6) 2 hw limit (7v7 - 8v8)",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "respite", Author = "", Description = "Attack vs Defend, 6v6 - 8v8. 2 - 3 MIRV. 1 hw limit (6v6) 2 hw limit (7v7 - 8v8)", SuggestedTeamSizes = new List<int> { 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "rock2",
          IsCompetitive = false,
          Type = MapType.Fun,
          Description = "rock2 - Capture the Flag Variant map - Prison setting",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "rock2", Author = "Valve Corporation", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "roasted",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "roasted - Fortress Forever map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_roastedr", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "tfc", FileName = "roasted_lg", Author = "", Description = "Capture the Flag, 2v2 - 4v4, 6v6, 8v8. 0 - 1 MIRV", SuggestedTeamSizes = new List<int> { 2, 3, 4, 6, 8 } },
          }
        },
        new Map
        {
          MapID = "run",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 8v8 - 10v10. 2 - 3 MIRV. 2 hw limit",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "run", Author = "", Description = "Capture the Flag, 8v8 - 10v10. 2 - 3 MIRV. 2 hw limit", SuggestedTeamSizes = new List<int> { 8, 9, 10 } }
          }
        },
        new Map
        {
          MapID = "sahara",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "sahara - Fortress Forever map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_sahara_b1", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "sanctic_r",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 4v4, 8v8. 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "sanctic_r", Author = "", Description = "Capture the Flag, 4v4, 8v8. 2 MIRV", SuggestedTeamSizes = new List<int> { 4, 8 } }
          }
        },
        new Map
        {
          MapID = "sandbowl_r2",
          IsCompetitive = false,
          Type = MapType.AttackVsDefend,
          Description = "Attack vs Defend, 6v6 - 8v8. 2 - 3 MIRV. 1 hw limit (6v6) 2 hw limit (7v7 - 8v8)",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "sandbowl_r2", Author = "", Description = "Attack vs Defend, 6v6 - 8v8. 2 - 3 MIRV. 1 hw limit (6v6) 2 hw limit (7v7 - 8v8)", SuggestedTeamSizes = new List<int> { 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "schrape",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "schrape - Fortress Forever map by churchmouth",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_schrape_b4", Author = "churchmouth", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "schtop",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "schtop - Team Fortress map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_schtop", Author = "", Description = "Fortress Forever map - can be 3v3" },
            new MapGameInfo { GameID = "qwtf", FileName = "ff-schtop", Author = "", Description = "QWTF and FO map" },
            new MapGameInfo { GameID = "tfc", FileName = "schtop", Author = "", Description = "Capture the Flag, 2v2 - 4v4, 6v6, 8v8. 0 - 2 MIRV", SuggestedTeamSizes = new List<int> { 2, 3, 4, 6, 8 } },
          }
        },
        new Map
        {
          MapID = "scrummage",
          IsCompetitive = false,
          Type = MapType.ControlPoint,
          Description = "Control Point, 8v8 - 10v10. 3 MIRV. 2 hw limit",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "scrummage", Author = "", Description = "Control Point, 8v8 - 10v10. 3 MIRV. 2 hw limit", SuggestedTeamSizes = new List<int> { 8, 9, 10 } }
          }
        },
        new Map
        {
          MapID = "sectar_l",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 4v4, 8v8. 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "sectar_l", Author = "", Description = "Capture the Flag, 4v4, 8v8. 2 MIRV", SuggestedTeamSizes = new List<int> { 4, 8 } }
          }
        },
        new Map
        {
          MapID = "security",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "security - Fortress Forever map by churchmouth - don't det generator during prematch",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_security_b1", Author = "churchmouth", Description = "FF" },
            new MapGameInfo { GameID = "tfc", FileName = "security_r", Author = "", Description = "Capture the Flag, 2v2 - 8v8. 0 - 2 MIRV", SuggestedTeamSizes = new List<int> { 2, 3, 4, 5, 6, 7, 8 } },
          }
        },
        new Map
        {
          MapID = "serenity_r",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 4v4, 8v8. 1 - 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "serenity_r", Author = "", Description = "Capture the Flag, 4v4, 8v8. 1 - 2 MIRV", SuggestedTeamSizes = new List<int> { 4, 8 } }
          }
        },
        new Map
        {
          MapID = "session",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "session - Uncategorized map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_session", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "shoop",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "shoop - Team Fortress map ",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "qwtf", FileName = "ff-shoop", Author = "Zang[KiN] (original) and Arc (revision)", Description = "QWTF map with updated FF textures" }
          }
        },
        new Map
        {
          MapID = "shutdown2",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "shutdown2 - Fortress Forever map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_shutdown2", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "tfc", FileName = "shutdown2_lg", Author = "", Description = "Capture the Flag, 2v2 - 4v4, 6v6, 8v8. 0 MIRV", SuggestedTeamSizes = new List<int> { 2, 3, 4, 6, 8 } },
          }
        },
        new Map
        {
          MapID = "siden",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "siden - Fortress Forever map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_siden_b2", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "siden",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 4v4, 8v8. 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "siden_lg", Author = "", Description = "Capture the Flag, 4v4, 8v8. 2 MIRV", SuggestedTeamSizes = new List<int> { 4, 8 } }
          }
        },
        new Map
        {
          MapID = "siege",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "siege - Classic TFC map by omega, ported by squeek",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_siege_classic", Author = "squeek", Description = "FF" },
            new MapGameInfo { GameID = "tfc", FileName = "siege", Author = "", Description = "Capture the Flag, 3v3 - 8v8. 1 MIRV", SuggestedTeamSizes = new List<int> { 3, 4, 5, 6, 7, 8 } },
          }
        },
        new Map
        {
          MapID = "ski_gutter",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 2v2 - 3v3, 5v5 - 6v6. 0 - 1 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "ski_gutter", Author = "", Description = "Capture the Flag, 2v2 - 3v3, 5v5 - 6v6. 0 - 1 MIRV", SuggestedTeamSizes = new List<int> { 2, 3, 5, 6 } }
          }
        },
        new Map
        {
          MapID = "sm_reloaded",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 4v4, 8v8. 0 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "sm_reloaded", Author = "", Description = "Capture the Flag, 4v4, 8v8. 0 MIRV", SuggestedTeamSizes = new List<int> { 4, 8 } }
          }
        },
        new Map
        {
          MapID = "smartbases",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "smartbases - Team Fortress map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "qwtf", FileName = "fo_smartbases_b2", Author = "", Description = "QWTF and FO map" }
          }
        },
        new Map
        {
          MapID = "smooth",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 4v4, 8v8. 1 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "smooth", Author = "", Description = "Capture the Flag, 4v4, 8v8. 1 MIRV", SuggestedTeamSizes = new List<int> { 4, 8 } }
          }
        },
        new Map
        {
          MapID = "snark_pit",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "snark_pit - Capture the Flag map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "snark_pit", Author = "Valve Corporation", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "spaceape",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "spaceape_b13 - Competitive TFC map with 1 MIRV grenade",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "spaceape_b13", Author = "", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "spacebowl",
          IsCompetitive = false,
          Type = MapType.AttackVsDefend,
          Description = "Attack vs Defend, 6v6 - 8v8. 2 - 3 MIRV. 1 hw limit (6v6) 2 hw limit (7v7 - 8v8)",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "spacebowl", Author = "", Description = "Attack vs Defend, 6v6 - 8v8. 2 - 3 MIRV. 1 hw limit (6v6) 2 hw limit (7v7 - 8v8)", SuggestedTeamSizes = new List<int> { 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "spiderx",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "spiderx - Team Fortress map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "qwtf", FileName = "fo-spiderx_b6", Author = "", Description = "QWTF and FO map" }
          }
        },
        new Map
        {
          MapID = "ss_nyx_ectfc",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 4v4, 8v8. 1 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "ss_nyx_ectfc", Author = "", Description = "Capture the Flag, 4v4, 8v8. 1 MIRV", SuggestedTeamSizes = new List<int> { 4, 8 } }
          }
        },
        new Map
        {
          MapID = "ss_shortcut",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 4v4, 7v7 - 8v8. 1 - 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "ss_shortcut", Author = "", Description = "Capture the Flag, 4v4, 7v7 - 8v8. 1 - 2 MIRV", SuggestedTeamSizes = new List<int> { 4, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "stalkyard",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "stalkyard - Capture the Flag map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "stalkyard", Author = "Valve Corporation", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "startec",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "startec - Fortress Forever map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_startec", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "stormz2",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 3v3 - 8v8. 1 - 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "stormz2", Author = "", Description = "Capture the Flag, 3v3 - 8v8. 1 - 2 MIRV", SuggestedTeamSizes = new List<int> { 3, 4, 5, 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "stowaway",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "stowaway - Fortress Forever map - don't det fence during prematch - can be 3v3",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_stowaway_b2", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "stowaway2",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "stowaway2 - Fortress Forever map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_stowaway2", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "tfc", FileName = "stowaway2_lg2", Author = "", Description = "Capture the Flag, 3v3 - 4v4, 6v6, 8v8. 0 MIRV", SuggestedTeamSizes = new List<int> { 3, 4, 6, 8 } }
          }
        },
        new Map
        {
          MapID = "subtransit",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "subtransit - Capture the Flag map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "subtransit", Author = "Valve Corporation", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "swoop",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "swoop - Fortress Forever map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_swoop_b2", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "qwtf", FileName = "ff-swoop", Author = "", Description = "QWTF and FO map" }
          }
        },
        new Map
        {
          MapID = "templar_rc1",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 3v3, 6v6. 1 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "templar_rc1", Author = "", Description = "Capture the Flag, 3v3, 6v6. 1 MIRV", SuggestedTeamSizes = new List<int> { 3, 6 } }
          }
        },
        new Map
        {
          MapID = "thecove",
          IsCompetitive = false,
          Type = MapType.AttackVsDefend,
          Description = "Attack vs Defend, 7v7 - 8v8. 3 MIRV. 2 hw limit",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "thecove", Author = "", Description = "Attack vs Defend, 7v7 - 8v8. 3 MIRV. 2 hw limit", SuggestedTeamSizes = new List<int> { 7, 8 } }
          }
        },
        new Map
        {
          MapID = "throwflag",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 4v4, 8v8. 1 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "throwflag", Author = "", Description = "Capture the Flag, 4v4, 8v8. 1 MIRV", SuggestedTeamSizes = new List<int> { 4, 8 } }
          }
        },
        new Map
        {
          MapID = "tidalwave",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "tidalwave - Fortress Forever map by FDA",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_tidalwave_b4", Author = "FDA", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "tiger",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "tiger - Uncategorized map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_tiger", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "toasted",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "toasted_b8 - Competitive TFC map with 1 MIRV grenade",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "toasted_b8", Author = "", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "torch2",
          IsCompetitive = true,
          Type = MapType.ReverseCtf,
          Description = "Reverse CTF, 2v2, 4v4 - 5v5, 7v7 - 8v8. 0 - 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "torch2", Author = "", Description = "Reverse CTF, 2v2, 4v4 - 5v5, 7v7 - 8v8. 0 - 2 MIRV", SuggestedTeamSizes = new List<int> { 2, 4, 5, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "totem",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "totem - Competitive TFC map with 1 MIRV grenade",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "totem", Author = "", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "troy2",
          IsCompetitive = false,
          Type = MapType.AttackVsDefend,
          Description = "Attack vs Defend, 5v5 - 8v8. 2 - 3 MIRV. 1 hw limit (5v5 - 6v6) 2 hw limit (7v7 - 8v8)",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "troy2", Author = "", Description = "Attack vs Defend, 5v5 - 8v8. 2 - 3 MIRV. 1 hw limit (5v5 - 6v6) 2 hw limit (7v7 - 8v8)", SuggestedTeamSizes = new List<int> { 5, 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "turbo",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "turbo",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "qwtf", FileName = "turbo", Author = "", Description = "QWTF and FO map" }
          }
        },
        new Map
        {
          MapID = "turbowave",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "turbowave_b1 - Competitive TFC map with 1 MIRV grenade",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "turbowave_b1", Author = "", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "ukfootie",
          IsCompetitive = false,
          Type = MapType.OneFlag,
          Description = "One Flag, 3v3 - 8v8. ?",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "ukfootie", Author = "", Description = "One Flag, 3v3 - 8v8. ?", SuggestedTeamSizes = new List<int> { 3, 4, 5, 6, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "undertow",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "undertow - Capture the Flag map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "undertow", Author = "Valve Corporation", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "venganza",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "venganza - Uncategorized map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_venganza_b1", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "vertigo",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "vertigo - Invade Defend map, de_vertigo remake",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_vertigo", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "vidars2",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 7v7 - 9v9. 1 - 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "vidars2", Author = "", Description = "Capture the Flag, 7v7 - 9v9. 1 - 2 MIRV", SuggestedTeamSizes = new List<int> { 7, 8, 9 } }
          }
        },
        new Map
        {
          MapID = "viridian",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "viridian - Competitive TFC map with 1 MIRV grenade",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "viridian", Author = "", Description = "TFC" },
            new MapGameInfo { GameID = "tfc", FileName = "viridian_b10", Author = "", Description = "Competitive TFC map with 1 MIRV grenade" }
          }
        },
        new Map
        {
          MapID = "voltage_l",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 4v4, 8v8. 1 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "voltage_l", Author = "", Description = "Capture the Flag, 4v4, 8v8. 1 MIRV", SuggestedTeamSizes = new List<int> { 4, 8 } }
          }
        },
        new Map
        {
          MapID = "warpath",
          IsCompetitive = false,
          Type = MapType.ControlPoint,
          Description = "warpath - Command Point map - Desert setting",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "warpath", Author = "Valve Corporation", Description = "Control Point, 5v5 - 8v8. 1 - 2 MIRV", SuggestedTeamSizes = new List<int> { 5, 6, 7, 8 } },
            new MapGameInfo { GameID = "ff", FileName = "ff_warpath", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "waterhazard",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "waterhazard - Uncategorized map",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_waterhazard", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "waterpolo",
          IsCompetitive = false,
          Type = MapType.OneFlag,
          Description = "waterpolo - Non-competitive map - can be played 4v4 - most goals after one period",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_waterpolo", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "tfc", FileName = "waterpolo", Author = "", Description = "One Flag, 2v2 - 5v5. 0 MIRV", SuggestedTeamSizes = new List<int> { 2, 3, 4, 5 } },
          }
        },
        new Map
        {
          MapID = "waterwar",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 4v4, 7v7 - 8v8. 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "waterwar_lg", Author = "", Description = "Capture the Flag, 4v4, 7v7 - 8v8. 2 MIRV", SuggestedTeamSizes = new List<int> { 4, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "waterwheel5v5_l",
          IsCompetitive = true,
          Type = MapType.ReverseCtf,
          Description = "Reverse CTF, 4v4 - 5v5, 7v7 - 8v8. 1 - 2 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "waterwheel5v5_l", Author = "", Description = "Reverse CTF, 4v4 - 5v5, 7v7 - 8v8. 1 - 2 MIRV", SuggestedTeamSizes = new List<int> { 4, 5, 7, 8 } }
          }
        },
        new Map
        {
          MapID = "well",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "well - Capture the Flag map - Industrial setting",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "qwtf", FileName = "well", Author = "", Description = "QWTF and FO map" },
            new MapGameInfo { GameID = "tfc", FileName = "well", Author = "Valve Corporation", Description = "TFC" },
            new MapGameInfo { GameID = "ff", FileName = "ff_well", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "tf2", FileName = "cp_well", Author = "", Description = "One of the initial 6 maps in TF2" },
            new MapGameInfo { GameID = "tf2", FileName = "ctf_well", Author = "", Description = "The first official map to be added toTF2" },
            new MapGameInfo { GameID = "tfc", FileName = "well_now", Author = "", Description = "Capture the Flag, 4v4, 8v8. 1 MIRV", SuggestedTeamSizes = new List<int> { 4, 8 } },
          }
        },
        new Map
        {
          MapID = "well2_b1",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 4v4, 8v8. 1 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "well2_b1", Author = "", Description = "Capture the Flag, 4v4, 8v8. 1 MIRV", SuggestedTeamSizes = new List<int> { 4, 8 } }
          }
        },
        new Map
        {
          MapID = "welldown_b13",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 4v4, 8v8. 1 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "welldown_b13", Author = "", Description = "Capture the Flag, 4v4, 8v8. 1 MIRV", SuggestedTeamSizes = new List<int> { 4, 8 } }
          }
        },
        new Map
        {
          MapID = "widow",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 4v4, 8v8. 0 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "widow", Author = "", Description = "Capture the Flag, 4v4, 8v8. 0 MIRV", SuggestedTeamSizes = new List<int> { 4, 8 } }
          }
        },
        new Map
        {
          MapID = "xpress",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "xpress - 2v2 map - can be 3v3",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_xpress_b1", Author = "", Description = "FF" },
            new MapGameInfo { GameID = "tfc", FileName = "xpress2k4", Author = "", Description = "TFC" }
          }
        },
        new Map
        {
          MapID = "zion",
          IsCompetitive = false,
          Type = MapType.CaptureTheFlag,
          Description = "zion - 2v2 map - can be 3v3",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "ff", FileName = "ff_zion_b1", Author = "", Description = "FF" }
          }
        },
        new Map
        {
          MapID = "zutalors",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "Capture the Flag, 2v2 - 3v3, 5v5 - 6v6. 0 MIRV",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "tfc", FileName = "zutalors", Author = "", Description = "Capture the Flag, 2v2 - 3v3, 5v5 - 6v6. 0 MIRV", SuggestedTeamSizes = new List<int> { 2, 3, 5, 6 } }
          }
        },
        new Map
        {
          MapID = "zzr",
          IsCompetitive = true,
          Type = MapType.CaptureTheFlag,
          Description = "zzr",
          GameInfo = new List<MapGameInfo>
          {
            new MapGameInfo { GameID = "qwtf", FileName = "rs_zzr", Author = "", Description = "QWTF and FO map" }
          }
        }
      };

    }
  }
}