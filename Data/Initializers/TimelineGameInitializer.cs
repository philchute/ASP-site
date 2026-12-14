using ASP_site.Models;

namespace ASP_site.Data.Initializers
{
    public static class TimelineGameInitializer
    {
        public static Game[] GetGames() =>
        [
            // Other historical / setting-year games
            // Impressions city builders. Caesar and Caesar II stay with the old series year of 100 BC.
            // The later two are imperial, and Pharaoh, Cleopatra, Zeus, and Emperor are each placed at one
            // historical anchor; their descriptions say when a campaign actually spans more than that year.
            Timeline("caesar", "Caesar", "City builder in the Roman Republic. The game is not pinned to one year; placed in 100 BC with Caesar II.", "impressions-games", Genre.TBS, -100, AgeAppropriateness.Middle, 1992),
            Timeline("caesar2", "Caesar II", "Sequel city builder in the Roman Republic. The game is not pinned to one year; placed in 100 BC with Caesar.", "impressions-games", Genre.TBS, -100, AgeAppropriateness.Middle, 1995),
            Timeline("caesar3", "Caesar III", "City builder in the high Roman Empire. The game is not pinned to one year; placed in 117, at the end of Trajan's reign.", "impressions-games", Genre.TBS, 117, AgeAppropriateness.Middle, 1998),
            Timeline("caesar4", "Caesar IV", "City builder in the later Roman Empire. The game is not pinned to one year; placed in 180, at the end of the Antonine years.", "tilted-mill-entertainment", Genre.TBS, 180, AgeAppropriateness.Middle, 2006),
            Timeline("pharaoh", "Pharaoh", "City builder whose campaign runs from predynastic Egypt through the New Kingdom. Placed at the start of the New Kingdom, about 1550 BC.", "impressions-games", Genre.TBS, -1550, AgeAppropriateness.Middle, 1999),
            Timeline("cleopatra", "Cleopatra: Queen of the Nile", "Pharaoh expansion set in Ptolemaic Egypt. Placed at Cleopatra VII's accession in 51 BC.", "impressions-games", Genre.TBS, -51, AgeAppropriateness.Middle, 2000),
            Timeline("zeus", "Zeus: Master of Olympus", "City builder set in mythic Bronze Age Greece, in the age of the Trojan War.", "impressions-games", Genre.TBS, -1200, AgeAppropriateness.Middle, 2000),
            Timeline("emperor", "Emperor: Rise of the Middle Kingdom", "City builder set in ancient China. Placed at the founding of the Han in 206 BC; the campaign also visits other dynasties.", "impressions-games", Genre.TBS, -206, AgeAppropriateness.Middle, 2002),
            Timeline("agkit", "American Girl: Kit Mystery Challenge!", "Nintendo DS game based on the American Girl Kit Kittredge books.", "thq", Genre.Adventure, 1934, AgeAppropriateness.Early, 2008, 6, 25, platforms: [Platform.NintendoDS]),
            Timeline("dow", "Warhammer 40,000: Dawn of War", "Real-time strategy game set in the Warhammer 40,000 universe.", "relic-entertainment", Genre.RTS, 41901, AgeAppropriateness.Teen, 2004, 9, 20),
            Timeline("dow2", "Warhammer 40,000: Dawn of War II", "Real-time strategy sequel set in the Warhammer 40,000 universe.", "relic-entertainment", Genre.RTS, 41902, AgeAppropriateness.Teen, 2009, 2, 19, engineId: "essence"),
            Timeline("dow3", "Warhammer 40,000: Dawn of War III", "Real-time strategy sequel set in the Warhammer 40,000 universe.", "relic-entertainment", Genre.RTS, 41903, AgeAppropriateness.Teen, 2017, 4, 27, engineId: "essence"),
            Timeline("ghostoftsushima", "Ghost of Tsushima", "Set during the first Mongol invasion of Japan. Beautifully depicts feudal Japan.", "sucker-punch-productions", Genre.Adventure, 1274, AgeAppropriateness.Teen, 2020, 7, 17),
            Timeline("gow2", "God of War II", "Action-adventure game set in a mythic ancient Greece.", "santa-monica-studio", Genre.Adventure, -282, AgeAppropriateness.Teen, 2007, 3, 13),
            Timeline("gta3", "Grand Theft Auto III", "Events of the game take place in 2001.", "rockstar-games", Genre.Adventure, 2001, AgeAppropriateness.Teen, 2001, 10, 22),
            Timeline("gta4", "Grand Theft Auto IV", "Events of the game take place in 2008.", "rockstar-games", Genre.Adventure, 2008, AgeAppropriateness.Teen, 2008, 4, 29),
            Timeline("gta5", "Grand Theft Auto V", "Events of the game take place in 2013.", "rockstar-games", Genre.Adventure, 2013, AgeAppropriateness.Teen, 2013, 9, 17),
            Timeline("gta6", "Grand Theft Auto VI", "Events of the game take place in 2026.", "rockstar-games", Genre.Adventure, 2026, AgeAppropriateness.Teen, 2026, isReleased: false),
            Timeline("gtavc", "Grand Theft Auto: Vice City", "Events of the game take place in 1986.", "rockstar-games", Genre.Adventure, 1986, AgeAppropriateness.Teen, 2002, 10, 29),
            Timeline("kcd", "Kingdom Come: Deliverance", "A realistic RPG set in the Kingdom of Bohemia (modern-day Czech Republic) in 1403. Known for its historical accuracy.", "warhorse-studios", Genre.Adventure, 1403, AgeAppropriateness.Teen, 2018, 2, 13, engineId: "CryEngine3"),
            Timeline("northandsouth", "North and South", "Classic NES game set in the War between the States.", "infogrames", Genre.TBS, 1861, AgeAppropriateness.Middle, 1989, platforms: [Platform.NES]),
            Timeline("praetorians", "Praetorians", "Real-time tactics game set during Julius Caesar's campaigns.", "pyro-studios", Genre.RTS, -58, AgeAppropriateness.Middle, 2003, 3, 10),
            Timeline("rdr2", "Red Dead Redemption 2", "Captures the decline of the Wild West era in America (around 1899-1907).", "rockstar-games", Genre.Adventure, 1899, AgeAppropriateness.Teen, 2018, 10, 26),
            Timeline("ryse", "Ryse: Son of Rome", "Action-adventure game set in ancient Rome.", "crytek", Genre.Adventure, -68, AgeAppropriateness.Middle, 2013, 11, 22, engineId: "CryEngine3"),
            Timeline("shadowofrome", "Shadow of Rome", "Playstation 2 game about the assassination of Julius Caesar. The sequel Shadow of Rome 2 was cancelled and became Dead Rising.", "capcom", Genre.Adventure, -44, AgeAppropriateness.Teen, 2005, 2, 8, platforms: [Platform.PS2]),
            Timeline("sto", "Star Trek Online", "Star Trek Online MMORPG set in 2409.", "cryptic-studios", Genre.Adventure, 2409, AgeAppropriateness.Teen, 2010, 2, 2),
            Timeline("startrek25th", "Star Trek: 25th Anniversary", "Point-and-click adventure following the original Enterprise crew.", "interplay", Genre.Adventure, 2268, AgeAppropriateness.Middle, 1992, 9, 1),
            Timeline("startrekjudgmentrites", "Star Trek: Judgment Rites", "Sequel adventure continuing Kirk's five-year mission.", "interplay", Genre.Adventure, 2269, AgeAppropriateness.Middle, 1993),
            Timeline("startrekklingonacademy", "Star Trek: Klingon Academy", "Space combat sim set at the Klingon Elite Command Academy before The Undiscovered Country.", "interplay", Genre.Adventure, 2292, AgeAppropriateness.Teen, 2000, 6, 8),
            Timeline("startrekstarfleetcmd", "Star Trek: Starfleet Command", "Real-time starship combat based on Star Fleet Battles, set in the original movie era.", "interplay", Genre.RTS, 2291, AgeAppropriateness.Teen, 1999, 7, 31),
            Timeline("startrekbridgecommander", "Star Trek: Bridge Commander", "Starship command simulation set after The Next Generation films.", "totally-games", Genre.Adventure, 2372, AgeAppropriateness.Middle, 2002, 2, 27),
            Timeline("startrekarmada", "Star Trek: Armada", "Real-time strategy game set after First Contact.", "activision", Genre.RTS, 2376, AgeAppropriateness.Teen, 2000, 3, 22),
            Timeline("startrekarmada2", "Star Trek: Armada II", "Real-time strategy sequel expanding the Dominion War aftermath.", "activision", Genre.RTS, 2377, AgeAppropriateness.Teen, 2001, 11, 16),
            Timeline("startrekhiddenevil", "Star Trek: Hidden Evil", "Third-person adventure set after Insurrection.", "presto-studios", Genre.Adventure, 2375, AgeAppropriateness.Middle, 1999, 11, 16),
            Timeline("startrekawayteam", "Star Trek: Away Team", "Squad tactics game following a covert Starfleet special-operations unit.", "reflexive-entertainment", Genre.TBS, 2371, AgeAppropriateness.Teen, 2001, 3, 28),
            Timeline("startrekds9fallen", "Star Trek: Deep Space Nine - The Fallen", "Third-person action-adventure set on Deep Space Nine.", "the-collective", Genre.Adventure, 2372, AgeAppropriateness.Teen, 2000, 11, 15),
            Timeline("startrekbotf", "Star Trek: The Next Generation - Birth of the Federation", "Turn-based 4X strategy set in the Next Generation era.", "microprose", Genre.TBS, 2365, AgeAppropriateness.Middle, 1999, 5, 25),
            Timeline("startreklegacy", "Star Trek: Legacy", "Real-time starship combat spanning Kirk through Picard.", "mad-doc-software", Genre.RTS, 2379, AgeAppropriateness.Teen, 2006, 12, 21),
            Timeline("startrekbridgecrew", "Star Trek: Bridge Crew", "VR starship-bridge simulation set in the Kelvin Timeline. Next Generation content as DLC.", "ubisoft", Genre.Adventure, 2263, AgeAppropriateness.Middle, 2017, 5, 30, platforms: [Platform.VR]),
            Timeline("startrekresurgence", "Star Trek: Resurgence", "Narrative adventure set after Nemesis aboard the Resolute.", "dramatic-labs", Genre.Adventure, 2380, AgeAppropriateness.Teen, 2023, 5, 23),
            Timeline("dune1992", "Dune (1992)", "Adventure game adapting David Lynch's Dune.", "cryo-interactive", Genre.Adventure, 10191, AgeAppropriateness.Middle, 1992, settingCalendar: SettingCalendar.AfterGuild),
            Timeline("dune2", "Dune II: The Building of a Dynasty", "Real-time strategy game that defined the Westwood RTS lineage, set on Arrakis.", "westwood-studios", Genre.RTS, 10191, AgeAppropriateness.Middle, 1992, 12, 1, settingCalendar: SettingCalendar.AfterGuild),
            Timeline("dune2000", "Dune 2000", "Real-time strategy remake of Dune II.", "westwood-studios", Genre.RTS, 10191, AgeAppropriateness.Middle, 1998, 9, 4, settingCalendar: SettingCalendar.AfterGuild),
            Timeline("duneemperor", "Emperor: Battle for Dune", "Real-time strategy sequel set after the first Dune novel.", "westwood-studios", Genre.RTS, 10193, AgeAppropriateness.Teen, 2001, 6, 12, settingCalendar: SettingCalendar.AfterGuild, engineId: "w3d"),
            Timeline("duneminiseries", "Frank Herbert's Dune (2001)", "3D adventure based on the 2000 Sci-Fi Channel miniseries.", "cryo-interactive", Genre.Adventure, 10191, AgeAppropriateness.Middle, 2001, 11, 14, settingCalendar: SettingCalendar.AfterGuild),
            Timeline("dunespicewars", "Dune: Spice Wars", "Real-time 4X strategy set during the struggle for Arrakis.", "shiro-games", Genre.RTS, 10191, AgeAppropriateness.Teen, 2022, 4, 26, settingCalendar: SettingCalendar.AfterGuild),
            Timeline("duneawakening", "Dune: Awakening", "Open-world survival MMO on an Arrakis where Paul Atreides never became the Kwisatz Haderach.", "funcom", Genre.Adventure, 10191, AgeAppropriateness.Teen, 2025, 6, 10, settingCalendar: SettingCalendar.AfterGuild),
            Timeline("halowars", "Halo Wars", "Real-time strategy game set on the planet Harvest during the early Human-Covenant War.", "ensemble-studios", Genre.RTS, 2531, AgeAppropriateness.Teen, 2009, 2, 26, engineId: "bang"),
            Timeline("haloreach", "Halo: Reach", "First-person shooter following Noble Team during the fall of Reach.", "bungie", Genre.FPS, 2552, AgeAppropriateness.Teen, 2010, 9, 14),
            Timeline("halo", "Halo: Combat Evolved", "First-person shooter following Master Chief on Installation 04 after the fall of Reach.", "bungie", Genre.FPS, 2552, AgeAppropriateness.Teen, 2001, 11, 15),
            Timeline("halo2", "Halo 2", "First-person shooter sequel following Master Chief and the Arbiter during the Battle of Earth and Installation 05.", "bungie", Genre.FPS, 2552, AgeAppropriateness.Teen, 2004, 11, 9),
            Timeline("halo3", "Halo 3", "First-person shooter concluding the original trilogy's war against the Covenant and the Flood.", "bungie", Genre.FPS, 2552, AgeAppropriateness.Teen, 2007, 9, 25),
            Timeline("halo3odst", "Halo 3: ODST", "First-person shooter following Orbital Drop Shock Troopers in New Mombasa during Halo 2.", "bungie", Genre.FPS, 2552, AgeAppropriateness.Teen, 2009, 9, 22),
            Timeline("halo4", "Halo 4", "First-person shooter following Master Chief and Cortana on Requiem after years of drift.", "343-industries", Genre.FPS, 2557, AgeAppropriateness.Teen, 2012, 11, 6),
            Timeline("halo5", "Halo 5: Guardians", "First-person shooter following Master Chief and Spartan Locke across the galaxy.", "343-industries", Genre.FPS, 2558, AgeAppropriateness.Teen, 2015, 10, 27),
            Timeline("halowars2", "Halo Wars 2", "Real-time strategy sequel set on the ark after a 28-year slipspace jump.", "creative-assembly", Genre.RTS, 2559, AgeAppropriateness.Teen, 2017, 2, 21),
            Timeline("haloinfinite", "Halo Infinite", "First-person shooter following Master Chief on Installation 07 against the Banished.", "343-industries", Genre.FPS, 2560, AgeAppropriateness.Teen, 2021, 12, 8),
            Timeline("lotrbfme", "The Lord of the Rings: The Battle for Middle-earth", "Real-time strategy game covering the War of the Ring.", "ea-los-angeles", Genre.RTS, 3018, AgeAppropriateness.Teen, 2004, 12, 6, settingCalendar: SettingCalendar.MiddleEarth, engineId: "sage"),
            Timeline("lotro", "The Lord of the Rings Online", "MMORPG set in Middle-earth during the War of the Ring.", "turbine", Genre.Adventure, 3018, AgeAppropriateness.Middle, 2007, 4, 24, settingCalendar: SettingCalendar.MiddleEarth),
            Timeline("shadowofmordor", "Middle-earth: Shadow of Mordor", "Action-adventure following Talion in Mordor in the years after The Hobbit.", "monolith-productions", Genre.Adventure, 2941, AgeAppropriateness.Teen, 2014, 9, 30, settingCalendar: SettingCalendar.MiddleEarth),
            Timeline("shadowofwar", "Middle-earth: Shadow of War", "Sequel following Talion's war against Sauron in the years before The Lord of the Rings.", "monolith-productions", Genre.Adventure, 3018, AgeAppropriateness.Teen, 2017, 10, 10, settingCalendar: SettingCalendar.MiddleEarth),
            Timeline("timelinegame", "Timeline", "Video game based on the novel Timeline by Michael Crichton.", "eidos-interactive", Genre.Adventure, 1347, AgeAppropriateness.Middle, 2000, 11, 10),
        ];

        private static Game Timeline(
            string id,
            string name,
            string description,
            string developerId,
            Genre genre,
            int settingYear,
            AgeAppropriateness age,
            int releaseYear,
            int? releaseMonth = null,
            int? releaseDay = null,
            bool isReleased = true,
            SettingCalendar settingCalendar = SettingCalendar.Gregorian,
            string? engineId = null,
            Platform[]? platforms = null) => new()
        {
            GameID = id,
            Name = name,
            Description = description,
            DeveloperID = developerId,
            EngineID = engineId,
            Genre = genre,
            SettingYear = settingYear,
            SettingCalendar = settingCalendar,
            Age = age,
            IsReleased = isReleased,
            IsFree = false,
            IsPaid = true,
            IsOpenSource = false,
            PlayWith = new List<int> { 1 },
            Platforms = platforms ?? [Platform.PC],
            ReleaseDates =
            [
                new ReleaseDate { Year = releaseYear, Month = releaseMonth, Day = releaseDay }
            ]
        };
    }
}
