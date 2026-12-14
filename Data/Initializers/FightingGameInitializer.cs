using System.Collections.Generic;
using ASP_site.Models;

namespace ASP_site.Data.Initializers
{
    public static class FightingGameInitializer
    {
        private static readonly Platform[] Modern = [Platform.PS4, Platform.XboxOne, Platform.Switch, Platform.PC];
        private static readonly Platform[] Legacy = [Platform.Switch, Platform.Switch2, Platform.PS4, Platform.PS5, Platform.PC, Platform.XboxOne, Platform.XboxSeries];
        private static readonly Platform[] ArcadeKollection = [Platform.PS3, Platform.Xbox360, Platform.PC];

        public static Game[] GetGames() =>
        [
            Fight("sf", "Street Fighter", "The 1987 arcade game, with 2-button and 6-button versions, plus Fighting Street and the Tiertex computer ports.", "capcom", "Street Fighter", 1, null, null, null,
            [
                Rel(1987, platform: Platform.Arcade, developerId: "capcom", note: "2 button and 6 button versions available.", ports:
                [
                    Rel(2003, platform: Platform.PC, collection: "Capcom Arcade Hits Volume 1", porterId: "capcom", version: ReleaseVersion.ReRelease),
                    Rel(2006, platform: Platform.PSP, collection: "Capcom Classics Collection Remixed", porterId: "capcom", version: ReleaseVersion.ReRelease),
                    Rel(2006, line: [Platform.PS2, Platform.Xbox], collection: "Capcom Classics Collection Volume 2", porterId: "capcom", version: ReleaseVersion.ReRelease),
                    Rel(2018, line: Modern, name: "Street Fighter 30th Anniversary Collection", collection: "Street Fighter 30th Anniversary Collection", porterId: "digital-eclipse", featured: true, version: ReleaseVersion.ReRelease),
                ]),
                Rel(1988, platform: Platform.PCEngine, region: Region.JP, name: "Fighting Street", developerId: "alfa-system"),
                Rel(1988, platform: Platform.TurboGrafx, name: "Street Fighter", developerId: "alfa-system", ports:
                [
                    Rel(2009, platform: Platform.Wii, name: "Street Fighter", note: "Virtual Console.", version: ReleaseVersion.ReRelease),
                ]),
                Rel(1988, line: [Platform.ZXSpectrum, Platform.AmstradCPC, Platform.Commodore64, Platform.AtariST, Platform.Amiga, Platform.MSDOS], name: "Street Fighter", developerId: "tiertex"),
            ]),
            Fight("sf2ww", "Street Fighter II: The World Warrior", "Capcom's sequel to Street Fighter, this game launched the fighting game genre.", "capcom", "Street Fighter", 2, "Street Fighter II", "CPS-1", null,
            [
                Rel(1991, 2, 6, platform: Platform.Arcade, board: "CPS-1", developerId: "capcom", ports:
                [
                    Rel(1992, platform: Platform.SNES, name: "Street Fighter II", porterId: "capcom", ports:
                    [
                        Rel(platform: Platform.Wii, name: "Street Fighter II", note: "Wii port.", version: ReleaseVersion.ReRelease),
                        Rel(platform: Platform.WiiU, name: "Street Fighter II", note: "Wii U port.", version: ReleaseVersion.ReRelease),
                    ]),
                    Rel(1992, line: [Platform.Amiga, Platform.AtariST, Platform.Commodore64, Platform.MSDOS], name: "Street Fighter II", porterId: "creative-materials"),
                    Rel(1992, platform: Platform.ZXSpectrum, name: "Street Fighter II", porterId: "tiertex"),
                    Rel(1995, platform: Platform.GameBoy, name: "Street Fighter II", porterId: "sun-l", note: "Combined elements from the first four versions of Street Fighter II, from The World Warrior through Super Street Fighter II."),
                    Rel(1998, platform: Platform.Saturn, region: Region.JP, name: "Street Fighter II", collection: "Capcom Generation Vol. 5: Fighters", porterId: "capcom", version: ReleaseVersion.ReRelease),
                    Rel(1998, platform: Platform.PS1, name: "Street Fighter II", collection: "Street Fighter Collection 2", porterId: "capcom", note: "Capcom Generation Vol. 5: Fighters in Japan.", version: ReleaseVersion.ReRelease, ports:
                    [
                        Rel(2005, line: [Platform.PS2, Platform.Xbox], collection: "Capcom Classics Collection Vol. 1", porterId: "digital-eclipse", version: ReleaseVersion.ReRelease),
                        Rel(2006, platform: Platform.PSP, collection: "Capcom Classics Collection: Reloaded", porterId: "capcom", version: ReleaseVersion.ReRelease),
                        Rel(2018, line: Modern, collection: "Street Fighter 30th Anniversary Collection", porterId: "digital-eclipse", note: "Steam.", version: ReleaseVersion.ReRelease),
                    ]),
                    Rel(2011, platform: Platform.IOS, collection: "Street Fighter II Collection", porterId: "capcom", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("sf2ce", "Street Fighter II: Champion Edition", "'Street Fighter Dash' in Japan, the first update to The World Warrior, this version added the 4 bosses as playable characters and allowed for mirror matches.", "capcom", "Street Fighter", 3, "Street Fighter II", "CPS-1", null,
            [
                Rel(1992, 3, 13, platform: Platform.Arcade, board: "CPS-1", developerId: "capcom", ports:
                [
                    Rel(1993, platform: Platform.PCEngine, region: Region.JP, porterId: "capcom", ports:
                    [
                        Rel(platform: Platform.Wii, note: "Wii port.", version: ReleaseVersion.ReRelease),
                    ]),
                    Rel(1993, platform: Platform.SNES, name: "Street Fighter II Turbo", porterId: "capcom", note: "Champion Edition released on SNES as Street Fighter II Turbo."),
                    Rel(1993, platform: Platform.X68000, region: Region.JP, porterId: "capcom"),
                    Rel(1993, platform: Platform.MasterSystem, region: Region.SA, porterId: "tectoy", note: "Brazil."),
                    Rel(1998, platform: Platform.Saturn, region: Region.JP, collection: "Capcom Generation Vol. 5: Fighters", porterId: "capcom", version: ReleaseVersion.ReRelease),
                    Rel(1998, platform: Platform.PS1, collection: "Street Fighter Collection 2", porterId: "capcom", note: "Capcom Generation Vol. 5: Fighters in Japan.", version: ReleaseVersion.ReRelease, ports:
                    [
                        Rel(2005, line: [Platform.PS2, Platform.Xbox], collection: "Capcom Classics Collection Vol. 1", porterId: "digital-eclipse", version: ReleaseVersion.ReRelease),
                        Rel(2006, platform: Platform.PSP, collection: "Capcom Classics Collection: Reloaded", porterId: "capcom", version: ReleaseVersion.ReRelease),
                        Rel(2018, line: Modern, collection: "Street Fighter 30th Anniversary Collection", porterId: "digital-eclipse", note: "Steam.", version: ReleaseVersion.ReRelease),
                    ]),
                    Rel(2011, platform: Platform.IOS, collection: "Street Fighter II Collection", porterId: "capcom", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("sf2hf", "Street Fighter II: Hyper Fighting", "The second update to The World Warrior, this version added faster gameplay and some new moves.", "capcom", "Street Fighter", 4, "Street Fighter II", "CPS-1", null,
            [
                Rel(1992, 12, 9, platform: Platform.Arcade, board: "CPS-1", developerId: "capcom", ports:
                [
                    Rel(1993, platform: Platform.SNES, name: "Street Fighter II Turbo", porterId: "capcom"),
                    Rel(1993, platform: Platform.Genesis, name: "Street Fighter II': Special Champion Edition", porterId: "capcom"),
                    Rel(1998, platform: Platform.Saturn, region: Region.JP, collection: "Capcom Generation Vol. 5: Fighters", porterId: "capcom", version: ReleaseVersion.ReRelease),
                    Rel(1998, platform: Platform.PS1, collection: "Street Fighter Collection 2", porterId: "capcom", note: "Capcom Generation Vol. 5: Fighters in Japan.", version: ReleaseVersion.ReRelease, ports:
                    [
                        Rel(2005, line: [Platform.PS2, Platform.Xbox], collection: "Capcom Classics Collection Vol. 1", porterId: "digital-eclipse", version: ReleaseVersion.ReRelease),
                        Rel(2006, platform: Platform.PSP, collection: "Capcom Classics Collection: Reloaded", porterId: "capcom", version: ReleaseVersion.ReRelease),
                        Rel(2006, platform: Platform.Xbox360, porterId: "sensory-sweep"),
                        Rel(2018, line: Modern, collection: "Street Fighter 30th Anniversary Collection", porterId: "digital-eclipse", note: "Steam.", version: ReleaseVersion.ReRelease),
                    ]),
                    Rel(2011, platform: Platform.IOS, name: "Street Fighter II Turbo", collection: "Street Fighter II Collection", porterId: "capcom", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("ssf2nc", "Super Street Fighter II: The New Challengers", "The third update to The World Warrior, this version was a graphics overhaul and added four new characters: Cammy, Fei Long, Dee Jay, and T. Hawk. A special version, Super Street Fighter II: Tournament Battle, allowed eight players in an elimination tournament.", "capcom", "Street Fighter", 5, "Street Fighter II", "CPS-2", null,
            [
                Rel(1993, 9, 10, platform: Platform.Arcade, board: "CPS-2", developerId: "capcom", ports:
                [
                    Rel(1994, platform: Platform.SNES, porterId: "capcom", note: "Supported online.", ports:
                    [
                        Rel(2012, platform: Platform.Wii, version: ReleaseVersion.ReRelease),
                    ]),
                    Rel(1994, platform: Platform.Genesis, porterId: "capcom", note: "Supported online."),
                    Rel(1994, line: [Platform.X68000, Platform.FMTowns], region: Region.JP, porterId: "capcom"),
                    Rel(1995, platform: Platform.Amiga, porterId: "freestyle-software"),
                    Rel(1996, platform: Platform.MSDOS, porterId: "rozner-labs"),
                    Rel(1998, platform: Platform.Saturn, region: Region.JP, collection: "Capcom Generation Vol. 5: Fighters", porterId: "capcom", version: ReleaseVersion.ReRelease),
                    Rel(1998, platform: Platform.PS1, collection: "Street Fighter Collection 2", porterId: "capcom", note: "Capcom Generation Vol. 5: Fighters in Japan.", version: ReleaseVersion.ReRelease),
                    Rel(2018, line: Modern, collection: "Street Fighter 30th Anniversary Collection", porterId: "digital-eclipse", note: "Steam.", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("ssf2t", "Super Street Fighter II Turbo", "The fourth update to The World Warrior, this version added super moves and Akuma as a playable character. Super Street Fighter II X: Grand Master Challenge in Japan.", "capcom", "Street Fighter", 6, "Street Fighter II", "CPS-2", null,
            [
                Rel(1994, 2, 23, platform: Platform.Arcade, board: "CPS-2", developerId: "capcom", ports:
                [
                    Rel(1994, platform: Platform.ThreeDO, porterId: "capcom", note: "Best port at the time."),
                    Rel(1995, platform: Platform.MSDOS, porterId: "eurocom"),
                    Rel(1995, platform: Platform.Amiga, porterId: "human-soft"),
                    Rel(1998, platform: Platform.Saturn, region: Region.JP, collection: "Street Fighter Collection", porterId: "capcom", version: ReleaseVersion.ReRelease),
                    Rel(1998, platform: Platform.PS1, collection: "Street Fighter Collection", porterId: "capcom", version: ReleaseVersion.ReRelease, ports:
                    [
                        Rel(2005, line: [Platform.PS2, Platform.Xbox], collection: "Capcom Classics Collection Vol. 1", porterId: "digital-eclipse", version: ReleaseVersion.ReRelease),
                        Rel(2018, line: Modern, collection: "Street Fighter 30th Anniversary Collection", porterId: "digital-eclipse", note: "Steam.", version: ReleaseVersion.ReRelease),
                    ]),
                    Rel(2000, platform: Platform.Dreamcast, region: Region.JP, name: "Super Street Fighter II X: Grand Master Challenge for Matching Service", porterId: "capcom", note: "Online play.", ports:
                    [
                        Rel(2008, line: [Platform.PS3, Platform.Xbox360], name: "Super Street Fighter II Turbo HD Remix", porterId: "capcom", note: "New 19:9 HD graphics and a new soundtrack.", version: ReleaseVersion.ReRelease),
                    ]),
                    Rel(2001, platform: Platform.GBA, name: "Super Street Fighter II Turbo Revival", porterId: "capcom", note: "Mostly based on SNES Super Street Fighter II.", ports:
                    [
                        Rel(2015, platform: Platform.Wii, name: "Super Street Fighter II Turbo Revival", porterId: "capcom", version: ReleaseVersion.ReRelease),
                    ]),
                ]),
            ]),
            Fight("hsf2", "Hyper Street Fighter II: The Anniversary Edition", "Play as characters from any version.", "capcom", "Street Fighter", 7, "Street Fighter II", "CPS-2", null,
            [
                Rel(2004, platform: Platform.Arcade, board: "CPS-2", developerId: "capcom", ports:
                [
                    Rel(2004, line: [Platform.PS2, Platform.Xbox], collection: "Street Fighter Anniversary Collection", porterId: "capcom", version: ReleaseVersion.ReRelease),
                    Rel(2022, line: Modern, collection: "Capcom Fighting Collection", porterId: "capcom", note: "Has online play.", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("usf2", "Ultra Street Fighter II: The Final Challengers", "Choose 4:3 classic or 16:9 HD Remix graphics. Adds Evil Ryu (Street Fighter Alpha) and Violent Ken (SNK vs. Capcom: SVC Chaos). 19 total characters, plus Shin Akuma is playable offline.", "capcom", "Street Fighter", 8, "Street Fighter II", "MT-Framework", null,
            [
                Rel(2017, platform: Platform.Switch, name: "Ultra Street Fighter II: The Final Challengers", porterId: "capcom"),
            ]),
            Fight("sfalpha", "Street Fighter Alpha", "Street Fighter Alpha (ストリートファイターZERO) is a fighting game developed by Capcom. 13 characters: Ryu, Ken, Sagat, Birdie, Adon (Street Fighter), Chun-Li, M. Bison, and Akuma (Street Fighter II), Guy and Sodom from Final Fight, new characters Charlie, Rose, and Dan.", "capcom", "Street Fighter", 9, "Street Fighter Alpha", "CPS-2", null,
            [
                Rel(1995, 6, 5, platform: Platform.Arcade, board: "CPS-1", region: Region.JP, name: "Street Fighter Zero", developerId: "capcom", note: "Also on the CP Changer."),
                Rel(1995, platform: Platform.Arcade, board: "CPS-1", name: "Street Fighter Alpha: Warriors' Dreams", developerId: "capcom", ports:
                [
                    Rel(2006, platform: Platform.PS2, collection: "Street Fighter Alpha Anthology", porterId: "capcom", version: ReleaseVersion.ReRelease),
                ]),
                Rel(1995, platform: Platform.Arcade, board: "CPS-2", region: Region.JP, name: "Street Fighter Zero", developerId: "capcom"),
                Rel(1995, platform: Platform.Arcade, board: "CPS-2", name: "Street Fighter Alpha: Warriors' Dreams", developerId: "capcom", ports:
                [
                    Rel(2006, platform: Platform.PS2, collection: "Street Fighter Alpha Anthology", porterId: "capcom", version: ReleaseVersion.ReRelease),
                ]),
                Rel(1995, line: [Platform.PS1, Platform.Saturn, Platform.MSDOS], region: Region.NA, name: "Street Fighter Alpha: Warriors' Dreams", porterId: "capcom"),
                Rel(1998, platform: Platform.PC, name: "Street Fighter Alpha: Warriors' Dreams", porterId: "capcom"),
                Rel(1999, platform: Platform.GameBoyColor, name: "Street Fighter Alpha: Warriors' Dreams", porterId: "crawfish-interactive"),
                Rel(2008, platform: Platform.PSP, name: "Street Fighter Alpha: Warriors' Dreams", porterId: "capcom"),
                Rel(2018, line: Modern, name: "Street Fighter 30th Anniversary Collection", collection: "Street Fighter 30th Anniversary Collection", porterId: "digital-eclipse", version: ReleaseVersion.ReRelease),
            ]),
            Fight("sfalpha2", "Street Fighter Alpha 2", "Street Fighter Alpha 2 (ストリートファイターZERO2) is a fighting game developed by Capcom. Five new characters: Gen from Street Fighter, Zangief and Dhalsim from Street Fighter II, Rolento from Final Fight, new character Sakura.", "capcom", "Street Fighter", 10, "Street Fighter Alpha", "CPS-2", null,
            [
                Rel(1996, 2, 27, platform: Platform.Arcade, board: "CPS-2", region: Region.JP, name: "Street Fighter Zero 2", developerId: "capcom", ports:
                [
                    Rel(1996, platform: Platform.Arcade, board: "CPS-2", name: "Street Fighter Alpha 2", developerId: "capcom"),
                    Rel(1996, platform: Platform.PS1, region: Region.JP, name: "Street Fighter Zero 2", porterId: "capcom"),
                    Rel(1996, platform: Platform.PS1, name: "Street Fighter Alpha 2", porterId: "capcom"),
                    Rel(1996, platform: Platform.Saturn, region: Region.JP, name: "Street Fighter Zero 2", porterId: "capcom"),
                    Rel(1996, platform: Platform.Saturn, name: "Street Fighter Alpha 2", porterId: "capcom"),
                    Rel(1997, platform: Platform.PC, name: "Street Fighter Alpha 2", porterId: "capcom", note: "Available on GOG."),
                    Rel(2006, platform: Platform.PS2, collection: "Street Fighter Alpha Anthology", porterId: "capcom", version: ReleaseVersion.ReRelease),
                    Rel(2009, line: [Platform.PSP, Platform.PS3], porterId: "capcom"),
                    Rel(2018, line: Modern, collection: "Street Fighter 30th Anniversary Collection", porterId: "digital-eclipse", version: ReleaseVersion.ReRelease),
                ]),
                Rel(1996, platform: Platform.SNES, porterId: "capcom", ports:
                [
                    Rel(2009, platform: Platform.Wii, version: ReleaseVersion.ReRelease),
                    Rel(2014, platform: Platform.WiiU, version: ReleaseVersion.ReRelease),
                ]),
                Rel(1997, platform: Platform.Arcade, region: Region.JP, name: "Street Fighter Zero 2'", developerId: "capcom", note: "Added Cammy.", ports:
                [
                    Rel(1997, platform: Platform.Arcade, region: Region.EU, name: "Street Fighter Alpha 2 Prime", developerId: "capcom"),
                    Rel(1997, platform: Platform.PS1, region: Region.JP, name: "Street Fighter Alpha 2 Dash", porterId: "capcom"),
                    Rel(1997, platform: Platform.PS1, name: "Street Fighter Alpha 2 Gold", collection: "Street Fighter Collection", porterId: "capcom", version: ReleaseVersion.ReRelease),
                    Rel(1997, platform: Platform.Saturn, name: "Street Fighter Alpha 2 Gold", collection: "Street Fighter Collection", porterId: "capcom", version: ReleaseVersion.ReRelease),
                    Rel(2006, platform: Platform.PS2, name: "Street Fighter Alpha 2 Gold", collection: "Street Fighter Alpha Anthology", porterId: "capcom", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("sfalpha3", "Street Fighter Alpha 3", "Street Fighter Alpha 3 (ストリートファイターZERO3) is a fighting game developed by Capcom. 19 from Street Fighter Alpha 2 Gold plus nine additional characters: E. Honda, Blanka, Balrog, and Vega from Street Fighter II, Cody from Final Fight, and new characters R. Mika, Karin Kanzuki, Juli and Juni.", "capcom", "Street Fighter", 11, "Street Fighter Alpha", "CPS-2", null,
            [
                Rel(1998, 6, 29, platform: Platform.Arcade, board: "CPS-2", region: Region.JP, name: "Street Fighter Zero 3", developerId: "capcom"),
                Rel(1998, platform: Platform.Arcade, name: "Street Fighter Alpha 3", developerId: "capcom", note: "Added Guile, Evil Ryu and Shin Akuma.", ports:
                [
                    Rel(2018, line: Modern, collection: "Street Fighter 30th Anniversary Collection", note: "Has online. Steam.", version: ReleaseVersion.ReRelease),
                ]),
                Rel(1998, platform: Platform.PS1, region: Region.JP, name: "Street Fighter Zero 3", porterId: "capcom", note: "Balrog, Juli and Juni immediately playable. Adds Dee Jay, Fei Long, T. Hawk, and Guile from Street Fighter II, and Evil Ryu and Shin Akuma."),
                Rel(1999, platform: Platform.PS1, name: "Street Fighter Alpha 3", porterId: "capcom"),
                Rel(1999, platform: Platform.Dreamcast, region: Region.JP, name: "Street Fighter Zero 3 – Saikyou-ryuu Dojo", porterId: "capcom"),
                Rel(1999, platform: Platform.Dreamcast, name: "Street Fighter Alpha 3", porterId: "capcom"),
                Rel(1999, platform: Platform.Saturn, region: Region.JP, name: "Street Fighter Zero 3", porterId: "capcom"),
                Rel(2000, platform: Platform.Dreamcast, region: Region.JP, name: "Street Fighter Zero 3 – Saikyou-ryuu Dojo for Matching Service", porterId: "capcom", note: "Had online play."),
                Rel(2001, platform: Platform.Arcade, board: "NAOMI", region: Region.JP, name: "Street Fighter Zero 3 Upper", porterId: "capcom", note: "Had a VMU port.", ports:
                [
                    Rel(2001, platform: Platform.Saturn, region: Region.JP, name: "Street Fighter Zero 3", porterId: "capcom"),
                    Rel(2006, platform: Platform.PS2, collection: "Street Fighter Alpha Anthology", porterId: "capcom", version: ReleaseVersion.ReRelease),
                ]),
                Rel(2002, platform: Platform.GBA, name: "Street Fighter Alpha 3 Upper", porterId: "capcom", note: "Added Eagle (Street Fighter), Maki (Final Fight 2), and Yun (Street Fighter III) as appearing in Capcom vs SNK 2.", ports:
                [
                    Rel(2002, platform: Platform.GBA, region: Region.JP, name: "Street Fighter Zero 3 Upper", porterId: "capcom"),
                    Rel(2006, platform: Platform.PS2, collection: "Street Fighter Alpha Anthology", porterId: "capcom", version: ReleaseVersion.ReRelease),
                ]),
                Rel(2006, platform: Platform.PSP, region: Region.JP, name: "Street Fighter Zero 3 Double Upper", porterId: "capcom", note: "Added Eagle, Maki, and Yun from the GBA version, and Ingrid from Capcom Fighting Evolution.", ports:
                [
                    Rel(2006, platform: Platform.PSP, name: "Street Fighter Alpha 3 MAX", porterId: "capcom"),
                    Rel(2025, line: Modern, name: "Street Fighter Alpha 3 UPPER", collection: "Capcom Fighting Collection 2", porterId: "capcom", note: "Has online. All 39 characters.", featured: true, version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("hsfalpha", "Hyper Street Fighter Alpha", "Play as all characters.", "capcom", "Street Fighter", 12, "Street Fighter Alpha", null, null,
            [
                Rel(2006, platform: Platform.PS2, region: Region.JP, name: "Hyper Street Fighter Zero", collection: "Street Fighter Alpha Anthology", porterId: "capcom", version: ReleaseVersion.ReRelease),
                Rel(2006, platform: Platform.PS2, name: "Hyper Street Fighter Alpha", collection: "Street Fighter Alpha Anthology", porterId: "capcom", version: ReleaseVersion.ReRelease),
            ]),
            Fight("sf3", "Street Fighter III: New Generation", "Street Fighter 3 (ストリートファイターIII) is a fighting game developed by Capcom.", "capcom", "Street Fighter", 13, "Street Fighter III", "CPS-3", null,
            [
                Rel(1997, 2, 4, platform: Platform.Arcade, board: "CPS-3", developerId: "capcom", ports:
                [
                    Rel(1999, platform: Platform.Dreamcast, name: "Street Fighter III: Double Impact", porterId: "capcom"),
                    Rel(2018, line: Modern, collection: "Street Fighter 30th Anniversary Collection", porterId: "digital-eclipse", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("sf32ndimpact", "Street Fighter III: 2nd Impact", "Street Fighter 3: 2nd Impact (ストリートファイターIII 2nd Impact) is a fighting game developed by Capcom.", "capcom", "Street Fighter", 14, "Street Fighter III", "CPS-3", null,
            [
                Rel(1997, 9, 30, platform: Platform.Arcade, board: "CPS-3", name: "Street Fighter III: 2nd Impact – Giant Attack", developerId: "capcom", ports:
                [
                    Rel(1999, platform: Platform.Dreamcast, name: "Street Fighter III: Double Impact", porterId: "capcom"),
                    Rel(2018, line: Modern, collection: "Street Fighter 30th Anniversary Collection", porterId: "digital-eclipse", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("sf33rdstrike", "Street Fighter III: 3rd Strike", "Street Fighter 3: 3rd Strike (ストリートファイターIII 3rd Strike) is a fighting game developed by Capcom.", "capcom", "Street Fighter", 15, "Street Fighter III", "CPS-3", null,
            [
                Rel(1999, 5, 12, platform: Platform.Arcade, board: "CPS-3", name: "Street Fighter III: 3rd Strike – Fight for the Future v1", developerId: "capcom"),
                Rel(1999, platform: Platform.Arcade, board: "CPS-3", name: "Street Fighter III: 3rd Strike – Fight for the Future v2", developerId: "capcom"),
                Rel(1999, platform: Platform.Arcade, board: "CPS-3", name: "Street Fighter III: 3rd Strike – Fight for the Future v3", developerId: "capcom", ports:
                [
                    Rel(2000, platform: Platform.Dreamcast, name: "Street Fighter III: 3rd Strike – Fight for the Future", porterId: "capcom", note: "Based on arcade v3. Has some lag."),
                    Rel(2004, platform: Platform.PS2, region: Region.JP, porterId: "capcom"),
                    Rel(2004, platform: Platform.PS2, region: Region.NA, name: "Street Fighter Anniversary Collection", collection: "Street Fighter Anniversary Collection", porterId: "capcom", version: ReleaseVersion.ReRelease),
                    Rel(2004, platform: Platform.Xbox, collection: "Street Fighter Anniversary Collection", porterId: "capcom", note: "Has online mode.", version: ReleaseVersion.ReRelease),
                    Rel(2011, line: [Platform.PS3, Platform.Xbox360], name: "Street Fighter III: Third Strike Online Edition", porterId: "capcom", note: "Based on the 2004 PlayStation 2 version."),
                    Rel(2018, line: Modern, collection: "Street Fighter 30th Anniversary Collection", porterId: "digital-eclipse", note: "Has online.", featured: true, version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("sf4", "Street Fighter IV", "Street Fighter 4 is a fighting game developed by Capcom.", "capcom", "Street Fighter", 16, "Street Fighter IV", "MT-Framework", 21660,
            [
                Rel(2008, platform: Platform.Arcade, developerId: "capcom", ports:
                [
                    Rel(2009, 2, 12, line: [Platform.Xbox360, Platform.PS3, Platform.PC]),
                    Rel(2017, platform: Platform.XboxOne, version: ReleaseVersion.ReRelease),
                    Rel(2010, platform: Platform.Android, region: Region.Asia, name: "Street Fighter IV Arena", note: "Korea."),
                    Rel(2010, platform: Platform.IOS, name: "Street Fighter IV HD"),
                    Rel(2011, platform: Platform.Android, name: "Street Fighter IV HD", note: "LG Android devices."),
                    Rel(2012, platform: Platform.Android, region: Region.JP),
                    Rel(2017, platform: Platform.IOS, name: "Street Fighter IV: Champion Edition"),
                    Rel(2018, platform: Platform.Android, name: "Street Fighter IV: Champion Edition"),
                ]),
            ]),
            Fight("ssf4", "Super Street Fighter IV", "Super Street Fighter IV is a fighting game developed by Capcom.", "capcom", "Street Fighter", 17, "Street Fighter IV", null, null,
            [
                Rel(2010, line: [Platform.Xbox360, Platform.PS3], developerId: "capcom", ports:
                [
                    Rel(2011, platform: Platform.Nintendo3DS, name: "Super Street Fighter IV: 3D Edition"),
                    Rel(2010, platform: Platform.Arcade),
                    Rel(2012, line: [Platform.Xbox360, Platform.PS3, Platform.PC], name: "Super Street Fighter IV: Arcade Edition"),
                ]),
            ]),
            Fight("usf4", "Ultra Street Fighter IV", "Ultra Street Fighter 4 is a fighting game developed by Capcom.", "capcom", "Street Fighter", 18, "Street Fighter IV", "MT-Framework", 45760,
            [
                Rel(2014, 8, 7, line: [Platform.Xbox360, Platform.PS3, Platform.PS4, Platform.PC], developerId: "capcom"),
            ]),
            Fight("sf5", "Street Fighter V", "Street Fighter 5 is a fighting game developed by Capcom. Unreal 4 engine.", "capcom", "Street Fighter", 19, null, "unreal4", 310950,
            [
                Rel(2016, 2, 12, line: [Platform.PS4, Platform.PC], developerId: "capcom", ports:
                [
                    Rel(2018, line: [Platform.PS4, Platform.PC], name: "Street Fighter V: Arcade Edition"),
                    Rel(2019, platform: Platform.Arcade, board: "NESiCAxLive"),
                    Rel(2020, line: [Platform.PS4, Platform.PC], name: "Street Fighter V: Champion Edition"),
                ]),
            ]),
            Fight("sf6", "Street Fighter 6", "Street Fighter 6 is a fighting game developed by Capcom.", "capcom", "Street Fighter", 20, null, "RE-Engine", 1364780,
            [
                Rel(2023, 6, 2, line: [Platform.PS4, Platform.PS5, Platform.XboxSeries, Platform.PC], developerId: "capcom", ports:
                [
                    Rel(2023, platform: Platform.Arcade, name: "Street Fighter 6 Type Arcade", developerId: "capcom"),
                    Rel(2025, line: [Platform.PS4, Platform.PS5, Platform.XboxSeries, Platform.Switch2, Platform.PC], name: "Street Fighter 6 Years 1-2 Fighters Edition", developerId: "capcom"),
                ]),
            ]),
            Fight("ds", "Darkstalkers: The Night Warriors", "Darkstalkers is a fighting game developed by Capcom.", "capcom", "Darkstalkers", 21, null, "CPS-2", null,
            [
                Rel(1994, 7, 5, platform: Platform.Arcade, board: "CPS-2", region: Region.JP, name: "Vampire: The Night Warriors", developerId: "capcom", ports:
                [
                    Rel(2005, platform: Platform.PS2, region: Region.JP, collection: "Vampire: Darkstalkers Collection", porterId: "capcom", version: ReleaseVersion.ReRelease),
                    Rel(2021, line: Modern, collection: "Capcom Arcade 2nd Stadium", porterId: "capcom", version: ReleaseVersion.ReRelease),
                    Rel(2022, line: Modern, collection: "Capcom Fighting Collection", porterId: "capcom", note: "Has online play.", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("nightwarriors", "Night Warriors: Darkstalkers' Revenge", "Vampire Hunter in Japan.", "capcom", "Darkstalkers", 22, null, "CPS-2", null,
            [
                Rel(1995, platform: Platform.Arcade, board: "CPS-2", region: Region.JP, name: "Vampire Hunter: Darkstalkers' Revenge", developerId: "capcom", ports:
                [
                    Rel(2005, platform: Platform.PS2, region: Region.JP, collection: "Vampire: Darkstalkers Collection", porterId: "capcom", version: ReleaseVersion.ReRelease),
                    Rel(2013, line: [Platform.PS3, Platform.Xbox360], name: "Darkstalkers Resurrection", porterId: "capcom"),
                    Rel(2013, line: [Platform.PS3, Platform.Xbox360], region: Region.JP, name: "Vampire Resurrection", porterId: "capcom"),
                    Rel(2021, line: Modern, collection: "Capcom Arcade 2nd Stadium", porterId: "capcom", version: ReleaseVersion.ReRelease),
                    Rel(2022, line: Modern, collection: "Capcom Fighting Collection", porterId: "capcom", note: "Has online play.", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("vs", "Vampire Savior", "Vampire Savior (ヴァンパイアセイヴァー) is a fighting game developed by Capcom.", "capcom", "Darkstalkers", 23, null, "CPS-2", null,
            [
                Rel(1997, 5, 19, platform: Platform.Arcade, board: "CPS-2", region: Region.NA, name: "Vampire Savior: World of Darkness", developerId: "capcom", note: "Initial USA release."),
                Rel(1997, platform: Platform.Arcade, board: "CPS-2", name: "Vampire Savior: The Lord of Vampire", developerId: "capcom", note: "Other arcade releases."),
                Rel(1998, platform: Platform.Saturn, region: Region.JP, porterId: "capcom", note: "Includes additional characters from Night Warriors.", ports:
                [
                    Rel(1998, platform: Platform.PS1, name: "Darkstalkers 3", porterId: "capcom", note: "Includes all characters from Vampire Savior, Vampire Savior 2, and Vampire Hunter 2."),
                    Rel(1998, platform: Platform.PS1, region: Region.JP, name: "Vampire Savior: EX Edition", porterId: "capcom"),
                    Rel(2005, platform: Platform.PS2, region: Region.JP, collection: "Vampire: Darkstalkers Collection", porterId: "capcom", version: ReleaseVersion.ReRelease),
                    Rel(2013, line: [Platform.PS3, Platform.Xbox360], collection: "Darkstalkers Resurrection", porterId: "capcom", note: "Vampire Resurrection in Japan.", version: ReleaseVersion.ReRelease),
                    Rel(2021, line: Modern, collection: "Capcom Arcade 2nd Stadium", porterId: "capcom", version: ReleaseVersion.ReRelease),
                    Rel(2022, line: Modern, collection: "Capcom Fighting Collection", porterId: "capcom", note: "Has online play.", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("vh2", "Vampire Hunter 2", "Vampire Hunter 2 (ヴァンパイアハンター2) is a fighting game developed by Capcom. Modified version of Vampire Savior which uses the character roster from Vampire Hunter.", "capcom", "Darkstalkers", 24, null, "CPS-2", null,
            [
                Rel(1997, 9, 13, platform: Platform.Arcade, region: Region.JP, developerId: "capcom", ports:
                [
                    Rel(2005, platform: Platform.PS2, region: Region.JP, collection: "Vampire: Darkstalkers Collection", porterId: "capcom", version: ReleaseVersion.ReRelease),
                    Rel(2022, line: Modern, collection: "Capcom Fighting Collection", porterId: "capcom", note: "In Japanese. Has online play.", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("vs2", "Vampire Savior 2", "Vampire Savior 2 (ヴァンパイアセイヴァー2) is a fighting game developed by Capcom. Removes J. Talbain, Sasquatch, and Rikuo and replaces them with Donovan, Huitzil, and Pyron.", "capcom", "Darkstalkers", 25, null, "CPS-2", null,
            [
                Rel(1997, 9, 13, platform: Platform.Arcade, region: Region.JP, developerId: "capcom", ports:
                [
                    Rel(2005, platform: Platform.PS2, region: Region.JP, collection: "Vampire: Darkstalkers Collection", porterId: "capcom", version: ReleaseVersion.ReRelease),
                    Rel(2022, line: Modern, collection: "Capcom Fighting Collection", porterId: "capcom", note: "In Japanese. Has online play.", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("vampirechronicle", "Vampire Chronicle for Matching Service", "All franchise characters, and the player can select game-specific variants of each character.", "capcom", "Darkstalkers", 26, null, null, null,
            [
                Rel(2000, platform: Platform.Dreamcast, region: Region.JP, developerId: "capcom", ports:
                [
                    Rel(2004, platform: Platform.PSP, region: Region.JP, name: "Vampire Chronicle: The Chaos Tower", porterId: "capcom"),
                    Rel(2005, platform: Platform.PSP, name: "Darkstalkers Chronicle: The Chaos Tower", porterId: "capcom"),
                ]),
            ]),
            Fight("x-men", "X-Men: Children of the Atom", "X-Men: Children of the Atom is a fighting game developed by Capcom. Featuring: Akuma (hidden), Colossus, Cyclops, Iceman, Omega Red, Psylocke, Sentinel, Silver Samurai, Spiral, Storm, Wolverine. Bosses: Juggernaut, Magneto.", "capcom", "Marvel", 27, null, "CPS-2", null,
            [
                Rel(1994, 12, 8, platform: Platform.Arcade, board: "CPS-2", developerId: "capcom", ports:
                [
                    Rel(1995, platform: Platform.Saturn, porterId: "capcom"),
                    Rel(1997, platform: Platform.MSDOS, porterId: "probe-entertainment"),
                    Rel(1998, platform: Platform.PS1, porterId: "probe-entertainment"),
                    Rel(2024, line: Modern, collection: "Marvel vs. Capcom Fighting Collection: Arcade Classics", porterId: "capcom", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("msh", "Marvel Super Heroes", "Wolverine, Magneto, Juggernaut, plus Anita (hidden), Blackheart, Captain America, Doctor Doom (unlockable), Hulk, Iron Man, Psylocke, Shuma-Gorath, Spider-Man, Thanos (unlockable).", "capcom", "Marvel", 28, null, "CPS-2", null,
            [
                Rel(1995, platform: Platform.Arcade, board: "CPS-2", developerId: "capcom", ports:
                [
                    Rel(1997, platform: Platform.Saturn, porterId: "capcom"),
                    Rel(1997, platform: Platform.PS1, porterId: "capcom"),
                    Rel(2012, line: [Platform.PS3, Platform.Xbox360], collection: "Marvel vs. Capcom Origins", porterId: "capcom", version: ReleaseVersion.ReRelease),
                    Rel(2024, line: Modern, collection: "Marvel vs. Capcom Fighting Collection: Arcade Classics", porterId: "capcom", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("xvsf", "X-Men vs. Street Fighter", "X-Men vs. Street Fighter is a fighting game developed by Capcom. X-Men: Cyclops, Gambit, Juggernaut, Magneto, Rogue, Sabretooth, Storm, Wolverine. Street Fighter characters: Akuma, Cammy, Charlie Nash, Chun-Li, Dhalsim, Ken Masters, M. Bison, Ryu, Zangief.", "capcom", "Marvel", 29, null, "CPS-2", null,
            [
                Rel(1996, 9, 9, platform: Platform.Arcade, board: "CPS-2", developerId: "capcom", ports:
                [
                    Rel(1997, platform: Platform.Saturn, porterId: "capcom"),
                    Rel(1998, platform: Platform.PS1, porterId: "capcom"),
                    Rel(2024, line: Modern, collection: "Marvel vs. Capcom Fighting Collection: Arcade Classics", porterId: "capcom", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("mvsf", "Marvel Super Heroes vs. Street Fighter", "Marvel vs. Street Fighter is a fighting game developed by Capcom. Marvel characters: Armor Spider-Man (hidden), Blackheart, Captain America, Cyclops, Hulk, Mephisto (hidden), Omega Red, Shuma-Gorath, Spider-Man, U.S. Agent (hidden), Wolverine. Street Fighter characters: Akuma, Chun-Li, Dan Hibiki, Dark Sakura (hidden), Dhalsim, Ken Masters, M. Bison, Mech-Zangief (hidden), Ryu, Sakura Kasugano, Shadow (hidden), Zangief.", "capcom", "Marvel", 30, null, "CPS-2", null,
            [
                Rel(1997, 6, 20, platform: Platform.Arcade, board: "CPS-2", developerId: "capcom", ports:
                [
                    Rel(1998, platform: Platform.Saturn, porterId: "capcom"),
                    Rel(1999, platform: Platform.PS1, porterId: "capcom"),
                    Rel(2024, line: Modern, collection: "Marvel vs. Capcom Fighting Collection: Arcade Classics", porterId: "capcom", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("mvc", "Marvel vs. Capcom: Clash of Super Heroes", "Marvel vs. Capcom is a fighting game developed by Capcom.", "capcom", "Marvel", 31, null, "CPS-2", null,
            [
                Rel(1998, 1, 12, platform: Platform.Arcade, board: "CPS-2", developerId: "capcom", ports:
                [
                    Rel(1999, platform: Platform.Dreamcast, porterId: "capcom"),
                    Rel(2000, platform: Platform.PS1, name: "Marvel vs. Capcom: Clash of Super Heroes EX Edition", porterId: "capcom", note: "Memory restricted."),
                    Rel(2012, line: [Platform.PS3, Platform.Xbox360], collection: "Marvel vs. Capcom Origins", porterId: "capcom", version: ReleaseVersion.ReRelease),
                    Rel(2024, line: Modern, collection: "Marvel vs. Capcom Fighting Collection: Arcade Classics", porterId: "capcom", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("mvc2", "Marvel vs. Capcom 2: New Age of Heroes", "Marvel vs. Capcom 2: New Age of Heroes is a crossover fighting game developed and published by Capcom.", "capcom", "Marvel", 32, null, "NAOMI", null,
            [
                Rel(2000, 3, 23, platform: Platform.Arcade, board: "CPS-2", developerId: "capcom", ports:
                [
                    Rel(2000, platform: Platform.Dreamcast, porterId: "capcom"),
                    Rel(2002, platform: Platform.PS2, porterId: "capcom"),
                    Rel(2003, platform: Platform.Xbox, porterId: "capcom"),
                    Rel(2009, platform: Platform.PS3, porterId: "backbone-entertainment", note: "HD remaster.", version: ReleaseVersion.ReRelease),
                    Rel(2009, platform: Platform.Xbox360, porterId: "backbone-entertainment", note: "HD remaster.", version: ReleaseVersion.ReRelease),
                    Rel(2012, platform: Platform.IOS),
                    Rel(2024, line: Modern, collection: "Marvel vs. Capcom Fighting Collection: Arcade Classics", porterId: "capcom", featured: true, version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("mvc3", "Marvel vs. Capcom 3: Fate of Two Worlds", "Marvel vs. Capcom 3: Fate of Two Worlds is a crossover fighting game developed by Capcom.", "capcom", "Marvel", 33, null, "MT-Framework", null,
            [
                Rel(2011, 2, 15, line: [Platform.PS3, Platform.Xbox360], developerId: "capcom", ports:
                [
                    Rel(2011, line: [Platform.PS3, Platform.Xbox360, Platform.PSVita], name: "Ultimate Marvel vs. Capcom 3"),
                    Rel(2016, line: [Platform.PS4, Platform.XboxOne, Platform.PC], name: "Ultimate Marvel vs. Capcom 3"),
                ]),
            ]),
            Fight("mvcinfinite", "Marvel vs. Capcom: Infinite", "Unreal 4 engine.", "capcom", "Marvel", 34, null, "unreal4", null,
            [
                Rel(2017, line: [Platform.PS4, Platform.XboxOne, Platform.PC]),
            ]),
            Fight("cyberbots", "Cyberbots: Full Metal Madness", "Cyberbots: Full Metal Madness is a fighting game developed by Capcom.", "capcom", "Other 2D Capcom", 35, null, "CPS-2", null,
            [
                Rel(1995, platform: Platform.Arcade, board: "CPS-2", developerId: "capcom", ports:
                [
                    Rel(1997, platform: Platform.Saturn, porterId: "capcom"),
                    Rel(1997, platform: Platform.PS1, porterId: "capcom"),
                    Rel(2022, line: Modern, collection: "Capcom Fighting Collection", porterId: "capcom", note: "Steam.", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("redearth", "Red Earth", "Released in Japan as Warzard (ウォーザード, Wōzādo).", "capcom", "Other 2D Capcom", 36, null, "CPS-3", null,
            [
                Rel(1996, platform: Platform.Arcade, board: "CPS-3", developerId: "capcom", ports:
                [
                    Rel(2022, line: Modern, collection: "Capcom Fighting Collection", porterId: "capcom", note: "Steam.", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("spf2t", "Super Puzzle Fighter II Turbo", "Super Puzzle Fighter II Turbo (スーパーパズルファイターIIX) is a fighting game developed by Capcom. Released in Japan as Super Puzzle Fighter II X.", "capcom", "Other 2D Capcom", 37, null, "CPS-2", null,
            [
                Rel(1996, 5, 29, platform: Platform.Arcade, board: "CPS-2", developerId: "capcom", ports:
                [
                    Rel(2017, line: [Platform.PS3, Platform.Xbox360, Platform.XboxOne], name: "Super Puzzle Fighter II Turbo HD Remix", version: ReleaseVersion.ReRelease),
                    Rel(2022, line: Modern, collection: "Capcom Arcade 2nd Stadium", porterId: "capcom", version: ReleaseVersion.ReRelease),
                    Rel(2022, line: Modern, collection: "Capcom Fighting Collection", porterId: "capcom", note: "Steam.", version: ReleaseVersion.ReRelease),
                ]),
                Rel(2019, platform: Platform.Mobile, name: "Puzzle Fighter"),
            ]),
            Fight("gemfighter", "Super Gem Fighter Mini Mix", "Street Fighter characters: Ryu, Ken, Zangief, Chun-Li, Ibuki, Sakura. Dan and Akuma are secret characters. Darkstalkers characters: Morrigan, Hsien-Ko, Felicia. Tessa from Red Earth.", "capcom", "Other 2D Capcom", 38, null, "CPS-2", null,
            [
                Rel(1997, platform: Platform.Arcade, board: "CPS-2", developerId: "capcom", ports:
                [
                    Rel(1998, platform: Platform.PS1, porterId: "capcom"),
                    Rel(1998, platform: Platform.Saturn, porterId: "capcom"),
                    Rel(2000, platform: Platform.WonderSwan, porterId: "capcom"),
                    Rel(2024, line: Modern, collection: "Capcom Fighting Collection", porterId: "capcom", note: "Steam.", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("snkmillennium", "SNK vs. Capcom: The Match of the Millennium", "Handheld game produced by SNK.", "snk", "Other 2D Capcom", 39, null, null, null,
            [
                Rel(1999, platform: Platform.NeoGeoPocket, developerId: "snk", ports:
                [
                    Rel(2021, line: [Platform.Switch, Platform.PC], note: "Steam."),
                ]),
            ]),
            Fight("cvssnk", "Capcom vs. SNK: Millennium Fight 2000", "Capcom vs. SNK: Millennium Fight 2000 is a crossover fighting game developed by Capcom.", "capcom", "Other 2D Capcom", 40, null, "NAOMI", null,
            [
                Rel(2000, 8, platform: Platform.Arcade, board: "NAOMI", developerId: "capcom", ports:
                [
                    Rel(2000, platform: Platform.Dreamcast, porterId: "capcom"),
                ]),
                Rel(2001, platform: Platform.Arcade, board: "NAOMI", name: "Capcom vs. SNK: Millennium Fight 2000 Pro", developerId: "capcom", ports:
                [
                    Rel(2001, platform: Platform.Dreamcast, region: Region.JP, porterId: "capcom"),
                    Rel(2002, platform: Platform.PS1, porterId: "capcom"),
                    Rel(2025, line: Modern, collection: "Capcom Fighting Collection 2", porterId: "capcom", note: "Has online play.", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("cvssnk2", "Capcom vs. SNK 2: Mark of the Millennium 2001", "Capcom vs. SNK 2: Mark of the Millennium 2001 is a crossover fighting game developed by Capcom.", "capcom", "Other 2D Capcom", 41, null, "NAOMI", null,
            [
                Rel(2001, 8, platform: Platform.Arcade, board: "NAOMI", developerId: "capcom", ports:
                [
                    Rel(2001, platform: Platform.Dreamcast, porterId: "capcom"),
                    Rel(2001, platform: Platform.PS2, porterId: "capcom"),
                    Rel(2002, platform: Platform.GameCube, name: "Capcom vs. SNK 2: Mark of the Millennium 2001 EO", porterId: "capcom"),
                    Rel(2003, platform: Platform.Xbox, name: "Capcom vs. SNK 2: Mark of the Millennium 2001 EO", porterId: "capcom"),
                    Rel(2025, line: Modern, name: "Capcom vs. SNK 2: Mark of the Millennium 2001 EO", collection: "Capcom Fighting Collection 2", porterId: "capcom", note: "Has online play.", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("svcchaos", "SNK vs. Capcom: SVC Chaos", "SNK vs. Capcom: SVC Chaos is a fighting game developed by SNK.", "snk", "Other 2D Capcom", 42, null, null, null,
            [
                Rel(2003, platform: Platform.Arcade, board: "Neo Geo MVS", developerId: "snk", ports:
                [
                    Rel(2003, platform: Platform.NeoGeo, porterId: "snk"),
                    Rel(2003, platform: Platform.PS2, porterId: "snk"),
                    Rel(2004, platform: Platform.Xbox, porterId: "snk"),
                    Rel(2023, line: [Platform.PS4, Platform.Switch, Platform.PC], note: "Also on GOG."),
                ]),
            ]),
            Fight("cfe", "Capcom Fighting Evolution", "An all-stars game for Capcom, featuring Ryu, Guile, M. Bison and Zangief from Super Street Fighter II Turbo, Anakaris, Demitri, Felicia, and Jedah from Darkstalkers, Guy, Karin, Rose, and Sakura from Street Fighter Alpha, Alex, Chun-Li, Urien, and Yun from Street Fighter III, Leo, Hauzer, Hydron, and Kenji from Red Earth, and Ingrid as a new character. Bosses are Shin Akuma from Street Fighter Alpha 2 and Pyron from Darkstalkers.", "capcom", "Other 2D Capcom", 43, null, "Namco System 246", null,
            [
                Rel(2004, platform: Platform.Arcade, board: "Namco System 246", region: Region.JP, developerId: "capcom", ports:
                [
                    Rel(2004, platform: Platform.PS2, porterId: "capcom"),
                    Rel(2005, platform: Platform.Xbox, porterId: "capcom"),
                    Rel(2025, line: Modern, collection: "Capcom Fighting Collection 2", porterId: "capcom", note: "Has online play.", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("plasmasword", "Plasma Sword: Nightmare of Bilstein", "Plasma Sword: Nightmare of Bilstein is a fighting game developed by Capcom.", "capcom", "3D Capcom", 44, null, "Sony ZN-2", null,
            [
                Rel(1998, platform: Platform.Arcade, board: "Sony ZN-2", developerId: "capcom", ports:
                [
                    Rel(2000, platform: Platform.Dreamcast, porterId: "capcom"),
                    Rel(2025, line: Modern, collection: "Capcom Fighting Collection 2", porterId: "capcom", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("rivalschools", "Rival Schools: United by Fate", "Released in Japan as Private Justice Academy: Legion of Heroes. Sakura Kasugano from Capcom's Street Fighter series also appears as a character in the game.", "capcom", "3D Capcom", 45, null, "Sony ZN-2", null,
            [
                Rel(1997, platform: Platform.Arcade, board: "Sony ZN-2", ports:
                [
                    Rel(1998, platform: Platform.PS1),
                    Rel(2012, platform: Platform.PSP, region: Region.JP),
                ]),
                Rel(1998, name: "Private Justice Academy: Hot-Blooded Youthful Diary 2"),
            ]),
            Fight("projectjustice", "Project Justice: Rival Schools 2", "Project Justice is a fighting game developed by Capcom.", "capcom", "3D Capcom", 46, null, "NAOMI", null,
            [
                Rel(1999, line: [Platform.Arcade, Platform.Dreamcast], board: "NAOMI", developerId: "capcom", ports:
                [
                    Rel(2025, line: Modern, collection: "Capcom Fighting Collection 2", porterId: "capcom", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("powerstone", "Power Stone", "Power Stone is a fighting game developed by Capcom.", "capcom", "3D Capcom", 47, null, "NAOMI", null,
            [
                Rel(1999, 2, platform: Platform.Arcade, region: Region.JP, board: "NAOMI", developerId: "capcom", ports:
                [
                    Rel(2025, line: Modern, collection: "Capcom Fighting Collection 2", porterId: "capcom", version: ReleaseVersion.ReRelease),
                ]),
                Rel(1999, 3, platform: Platform.Arcade, region: Region.NA, board: "NAOMI", developerId: "capcom"),
                Rel(1999, 2, 25, platform: Platform.Dreamcast, region: Region.JP, developerId: "capcom"),
                Rel(1999, 9, 9, platform: Platform.Dreamcast, region: Region.NA, developerId: "capcom"),
                Rel(1999, 10, 14, platform: Platform.Dreamcast, region: Region.EU, developerId: "capcom"),
                Rel(2006, 10, 20, platform: Platform.PSP, region: Region.EU, collection: "Power Stone Collection", developerId: "capcom", version: ReleaseVersion.ReRelease),
                Rel(2006, 10, 25, platform: Platform.PSP, region: Region.AU, collection: "Power Stone Collection", developerId: "capcom", version: ReleaseVersion.ReRelease),
                Rel(2006, 10, 31, platform: Platform.PSP, region: Region.NA, collection: "Power Stone Collection", developerId: "capcom", version: ReleaseVersion.ReRelease),
                Rel(2006, 11, 30, platform: Platform.PSP, region: Region.JP, collection: "Power Stone Collection", developerId: "capcom", version: ReleaseVersion.ReRelease),
            ]),
            Fight("powerstone2", "Power Stone 2", "Power Stone 2 is a fighting game developed by Capcom.", "capcom", "3D Capcom", 48, null, "NAOMI", null,
            [
                Rel(2000, 4, 20, platform: Platform.Arcade, region: Region.Worldwide, board: "NAOMI", developerId: "capcom", ports:
                [
                    Rel(2025, line: Modern, collection: "Capcom Fighting Collection 2", porterId: "capcom", version: ReleaseVersion.ReRelease),
                ]),
                Rel(2000, 4, 27, platform: Platform.Arcade, region: Region.JP, board: "NAOMI", developerId: "capcom"),
                Rel(2000, 8, 23, platform: Platform.Dreamcast, region: Region.NA, developerId: "capcom"),
                Rel(2000, 8, 24, platform: Platform.Dreamcast, region: Region.EU, developerId: "capcom"),
                Rel(2000, 9, 15, platform: Platform.Dreamcast, region: Region.UK, developerId: "capcom"),
                Rel(2006, 10, 20, platform: Platform.PSP, region: Region.EU, collection: "Power Stone Collection", developerId: "capcom", version: ReleaseVersion.ReRelease),
                Rel(2006, 10, 25, platform: Platform.PSP, region: Region.AU, collection: "Power Stone Collection", developerId: "capcom", version: ReleaseVersion.ReRelease),
                Rel(2006, 10, 31, platform: Platform.PSP, region: Region.NA, collection: "Power Stone Collection", developerId: "capcom", version: ReleaseVersion.ReRelease),
                Rel(2006, 11, 30, platform: Platform.PSP, region: Region.JP, collection: "Power Stone Collection", developerId: "capcom", version: ReleaseVersion.ReRelease),
            ]),
            Fight("gg", "Guilty Gear", "Original old school game, no major revisions.", "arc-system-works", "Guilty Gear", 49, null, null, null,
            [
                Rel(1998, line: [Platform.PC, Platform.PS4, Platform.Switch], note: "Steam."),
            ]),
            Fight("ggx", "Guilty Gear X", "Several Plus versions, but obsolete now as characters were rolled into the next generation.", "arc-system-works", "Guilty Gear", 50, null, null, null,
            [
                Rel(2000, name: "Guilty Gear X"),
            ]),
            Fight("ggxx", "Guilty Gear XX", "Last pure 2D animation.", "arc-system-works", "Guilty Gear", 51, null, null, null,
            [
                Rel(2002, name: "Guilty Gear XX (The Midnight Carnival)", note: "Obsolete."),
                Rel(name: "Guilty Gear XX #Reload", note: "Obsolete."),
                Rel(name: "Guilty Gear XX Slash", note: "Obsolete."),
                Rel(name: "Guilty Gear XX Accent Core", note: "Obsolete."),
                Rel(2012, name: "Guilty Gear XX Accent Core Plus R", note: "Definitive version.", featured: true),
            ]),
            Fight("ggxrd", "Guilty Gear Xrd", "Move to 3D models in 2D space.", "arc-system-works", "Guilty Gear", 52, null, null, null,
            [
                Rel(2014, name: "Guilty Gear Xrd -SIGN-", note: "Obsolete."),
                Rel(name: "Guilty Gear Xrd -REVELATOR-", note: "Obsolete."),
                Rel(2017, name: "Guilty Gear Xrd Rev 2", note: "Definitive version.", featured: true),
            ]),
            Fight("ggstrive", "Guilty Gear -Strive-", "Latest title, receives live updates, available on Steam.", "arc-system-works", "Guilty Gear", 53, null, null, null,
            [
                Rel(2021, platform: Platform.PC, featured: true, note: "Receives live updates. Available on Steam."),
            ]),
            Fight("mk", "Mortal Kombat", "The original Mortal Kombat game.", "midway", "Mortal Kombat", 54, null, null, null,
            [
                Rel(1992, platform: Platform.Arcade, developerId: "midway", note: "Various home versions.", ports:
                [
                    Rel(2011, line: ArcadeKollection, collection: "Mortal Kombat Arcade Kollection", note: "With online play.", version: ReleaseVersion.ReRelease),
                    Rel(2025, line: Legacy, collection: "Mortal Kombat: Legacy Kollection", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("mk2", "Mortal Kombat II", "Second main game. Sequel to Mortal Kombat.", "midway", "Mortal Kombat", 55, null, null, null,
            [
                Rel(1993, platform: Platform.Arcade, developerId: "midway", note: "Various home versions.", ports:
                [
                    Rel(2011, line: ArcadeKollection, collection: "Mortal Kombat Arcade Kollection", note: "With online play.", version: ReleaseVersion.ReRelease),
                    Rel(2025, line: Legacy, collection: "Mortal Kombat: Legacy Kollection", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("mk3", "Mortal Kombat 3", "Third main game. Sequel to Mortal Kombat II.", "midway", "Mortal Kombat", 56, null, null, null,
            [
                Rel(1995, platform: Platform.Arcade, name: "Mortal Kombat 3", note: "Various home versions."),
                Rel(1995, platform: Platform.Arcade, name: "Ultimate Mortal Kombat 3", note: "Upgraded version of Mortal Kombat 3. Various home versions.", ports:
                [
                    Rel(2011, line: ArcadeKollection, collection: "Mortal Kombat Arcade Kollection", note: "With online play.", version: ReleaseVersion.ReRelease),
                    Rel(2025, line: Legacy, collection: "Mortal Kombat: Legacy Kollection", version: ReleaseVersion.ReRelease),
                ]),
                Rel(1996, line: [Platform.PS1, Platform.N64, Platform.Saturn, Platform.PC, Platform.GameCom, Platform.RZone], name: "Mortal Kombat Trilogy", note: "Second upgraded version of Mortal Kombat 3.", ports:
                [
                    Rel(2025, line: Legacy, collection: "Mortal Kombat: Legacy Kollection", version: ReleaseVersion.ReRelease),
                ]),
                Rel(2001, platform: Platform.GBA, name: "Mortal Kombat Advance", ports:
                [
                    Rel(2025, line: Legacy, collection: "Mortal Kombat: Legacy Kollection", version: ReleaseVersion.ReRelease),
                ]),
                Rel(2007, platform: Platform.NintendoDS, name: "Ultimate Mortal Kombat"),
            ]),
            Fight("mk4", "Mortal Kombat 4", "Fourth main game. Sequel to Mortal Kombat 3. First 3D video game. Last MK game to appear in arcades.", "midway", "Mortal Kombat", 57, null, null, null,
            [
                Rel(1997, line: [Platform.Arcade, Platform.PS1, Platform.N64, Platform.PC, Platform.GameBoyColor]),
                Rel(1999, platform: Platform.Dreamcast, name: "Mortal Kombat Gold", note: "Upgraded version of Mortal Kombat 4, made for the Sega Dreamcast only."),
                Rel(2025, line: Legacy, collection: "Mortal Kombat: Legacy Kollection", version: ReleaseVersion.ReRelease),
            ]),
            Fight("mkda", "Mortal Kombat: Deadly Alliance", "Fifth main game. Sequel to Mortal Kombat 4.", "midway", "Mortal Kombat", 58, null, null, null,
            [
                Rel(2002, line: [Platform.PS2, Platform.Xbox, Platform.GameCube, Platform.GBA], ports:
                [
                    Rel(2025, line: Legacy, collection: "Mortal Kombat: Legacy Kollection", version: ReleaseVersion.ReRelease),
                ]),
                Rel(2003, platform: Platform.GBA, name: "Mortal Kombat: Tournament Edition", note: "The second GBA version of Mortal Kombat: Deadly Alliance.", ports:
                [
                    Rel(2025, line: Legacy, collection: "Mortal Kombat: Legacy Kollection", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("mkdeception", "Mortal Kombat: Deception", "Sixth main game. Sequel to Mortal Kombat: Deadly Alliance.", "midway", "Mortal Kombat", 59, null, null, null,
            [
                Rel(2004, line: [Platform.PS2, Platform.Xbox, Platform.GameCube]),
                Rel(2006, platform: Platform.PSP, name: "Mortal Kombat: Unchained"),
            ]),
            Fight("mkarmageddon", "Mortal Kombat: Armageddon", "Seventh main game. Sequel to Mortal Kombat: Deception, and the final title of the original main series.", "midway", "Mortal Kombat", 60, null, null, null,
            [
                Rel(2006, line: [Platform.PS2, Platform.Xbox, Platform.Wii]),
            ]),
            Fight("mkvsdc", "Mortal Kombat vs. DC Universe", "Eighth main game. A non-canonical crossover set in an alternate timeline between Mortal Kombat II and Mortal Kombat 3.", "midway", "Mortal Kombat", 61, null, null, null,
            [
                Rel(2008, line: [Platform.PS3, Platform.Xbox360]),
            ]),
            Fight("mk2011", "Mortal Kombat (2011)", "Ninth main game. A reboot story containing plots from the first three games (story mode takes place after the events of Armageddon).", "netherealm-studios", "Mortal Kombat", 62, null, null, null,
            [
                Rel(2011, line: [Platform.PS3, Platform.Xbox360, Platform.PSVita, Platform.PC], name: "Mortal Kombat"),
                Rel(2011, line: [Platform.PS3, Platform.Xbox360, Platform.PSVita, Platform.PC], name: "Mortal Kombat: Komplete Edition"),
            ]),
            Fight("injustice", "Injustice: Gods Among Us", "Injustice: Gods Among Us is a fighting game developed by NetherRealm Studios.", "netherealm-studios", "Mortal Kombat", 63, null, null, null,
            [
                Rel(2013, line: [Platform.PS3, Platform.WiiU, Platform.Xbox360], ports:
                [
                    Rel(2013, line: [Platform.PS3, Platform.PS4, Platform.PSVita, Platform.PC, Platform.Xbox360], name: "Injustice: Gods Among Us Ultimate"),
                ]),
                Rel(2013, line: [Platform.IOS, Platform.Android], ports:
                [
                    Rel(2017, platform: Platform.Arcade),
                ]),
            ]),
            Fight("mkx", "Mortal Kombat X", "Tenth main game. Sequel to 2011's Mortal Kombat.", "netherealm-studios", "Mortal Kombat", 64, null, null, null,
            [
                Rel(2015, line: [Platform.PS4, Platform.XboxOne, Platform.PC, Platform.Android, Platform.IOS]),
                Rel(2015, line: [Platform.PS4, Platform.XboxOne, Platform.PC, Platform.Android, Platform.IOS], name: "Mortal Kombat XL"),
                Rel(2015, line: [Platform.Android, Platform.IOS], name: "Mortal Kombat Mobile", note: "Also iPadOS."),
            ]),
            Fight("injustice2", "Injustice 2", "Injustice 2 is a fighting game developed by NetherRealm Studios.", "netherealm-studios", "Mortal Kombat", 65, null, null, null,
            [
                Rel(2017, line: [Platform.IOS, Platform.Android, Platform.PS4, Platform.XboxOne, Platform.PC]),
            ]),
            Fight("mk11", "Mortal Kombat 11", "Eleventh main game. Sequel to Mortal Kombat X.", "netherealm-studios", "Mortal Kombat", 66, null, null, null,
            [
                Rel(2019, line: [Platform.Switch, Platform.Stadia, Platform.PS4, Platform.XboxOne, Platform.PC, Platform.PS5, Platform.XboxSeries]),
                Rel(2020, line: [Platform.Switch, Platform.Stadia, Platform.PS4, Platform.XboxOne, Platform.PC, Platform.PS5, Platform.XboxSeries], name: "Mortal Kombat 11: Aftermath"),
                Rel(2020, line: [Platform.Switch, Platform.Stadia, Platform.PS4, Platform.XboxOne, Platform.PC, Platform.PS5, Platform.XboxSeries], name: "Mortal Kombat 11: Ultimate"),
            ]),
            Fight("mk1", "Mortal Kombat 1", "Twelfth main game. The continuation of Mortal Kombat 11 and the series' second reboot.", "netherealm-studios", "Mortal Kombat", 67, null, null, null,
            [
                Rel(2023, line: [Platform.PS5, Platform.XboxSeries, Platform.Switch, Platform.PC]),
                Rel(2024, line: [Platform.PS5, Platform.XboxSeries, Platform.Switch, Platform.PC], name: "Mortal Kombat 1: Khaos Reigns"),
                Rel(2025, line: [Platform.PS5, Platform.XboxSeries, Platform.Switch, Platform.PC], name: "Mortal Kombat 1: Definitive Edition"),
            ]),
            Fight("mkmythologies", "Mortal Kombat Mythologies: Sub-Zero", "First of four spin-off games. An action-adventure beat 'em up starring Sub-Zero. Prequel to the first Mortal Kombat.", "midway", "Mortal Kombat", 68, null, null, null,
            [
                Rel(1997, line: [Platform.PS1, Platform.N64], ports:
                [
                    Rel(2025, line: Legacy, collection: "Mortal Kombat: Legacy Kollection", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("mkspecialforces", "Mortal Kombat: Special Forces", "Second of four spin-off games. An action-adventure beat 'em up starring Jax. Prequel to the first Mortal Kombat.", "midway", "Mortal Kombat", 69, null, null, null,
            [
                Rel(2000, platform: Platform.PS1, ports:
                [
                    Rel(2025, line: Legacy, collection: "Mortal Kombat: Legacy Kollection", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("mkshaolin", "Mortal Kombat: Shaolin Monks", "Third of four spin-off games. An action-adventure beat 'em up starring Liu Kang and Kung Lao, set in an alternate timeline between Mortal Kombat and Mortal Kombat II.", "midway", "Mortal Kombat", 70, null, null, null,
            [
                Rel(2005, line: [Platform.PS2, Platform.Xbox], ports:
                [
                    Rel(2025, line: Legacy, collection: "Mortal Kombat: Legacy Kollection", version: ReleaseVersion.ReRelease),
                ]),
            ]),
            Fight("mkonslaught", "Mortal Kombat: Onslaught", "Fourth of four spin-off games. An action-adventure beat 'em up role-playing game. Set in an alternate timeline between Mortal Kombat X and Mortal Kombat 11.", "netherealm-studios", "Mortal Kombat", 71, null, null, null,
            [
                Rel(2023, line: [Platform.Android, Platform.IOS], note: "Shut down and rendered inaccessible in October 2024."),
            ]),
            Fight("tekken", "Tekken", "Tekken is a fighting game developed by Namco.", "namco", "Tekken", 72, null, "Namco System 11", null,
            [
                Rel(1994, line: [Platform.Arcade, Platform.PS1], board: "Namco System 11", developerId: "namco"),
            ]),
            Fight("tekken2", "Tekken 2", "Tekken 2 is a fighting game developed by Namco.", "namco", "Tekken", 73, null, "Namco System 11", null,
            [
                Rel(1995, line: [Platform.Arcade, Platform.PS1], board: "Namco System 11", developerId: "namco"),
            ]),
            Fight("tekken3", "Tekken 3", "Tekken 3 is a fighting game developed by Namco.", "namco", "Tekken", 74, null, "Namco System 12", null,
            [
                Rel(1997, line: [Platform.Arcade, Platform.PS1], board: "Namco System 12", developerId: "namco"),
            ]),
            Fight("tekkentag", "Tekken Tag Tournament", "Tekken Tag Tournament is a fighting game developed by Namco.", "namco", "Tekken", 75, null, "Namco System 12", null,
            [
                Rel(1999, line: [Platform.Arcade, Platform.PS2], board: "Namco System 12", developerId: "namco"),
            ]),
            Fight("tekken4", "Tekken 4", "Tekken 4 is a fighting game developed by Namco.", "namco", "Tekken", 76, null, "Namco System 246", null,
            [
                Rel(2001, line: [Platform.Arcade, Platform.PS2], board: "Namco System 246", developerId: "namco"),
            ]),
            Fight("tekken5", "Tekken 5", "Tekken 5 is a fighting game developed by Namco.", "namco", "Tekken", 77, null, "Namco System 256", null,
            [
                Rel(2004, line: [Platform.Arcade, Platform.PS2], board: "Namco System 256", developerId: "namco"),
            ]),
            Fight("tekken5dr", "Tekken 5: Dark Resurrection", "Tekken 5: Dark Resurrection is a fighting game developed by Namco.", "namco", "Tekken", 78, null, "Namco System 256", null,
            [
                Rel(2005, line: [Platform.Arcade, Platform.PS3, Platform.PSP], board: "Namco System 256", developerId: "namco"),
            ]),
            Fight("tekken6", "Tekken 6", "Tekken 6 is a fighting game developed by Bandai Namco.", "bandai-namco", "Tekken", 79, null, "Namco System 357", null,
            [
                Rel(2007, line: [Platform.Arcade, Platform.PS3, Platform.PSP, Platform.Xbox360], board: "Namco System 357", developerId: "bandai-namco"),
            ]),
            Fight("tekkentag2", "Tekken Tag Tournament 2", "Tekken Tag Tournament 2 is a fighting game developed by Bandai Namco.", "bandai-namco", "Tekken", 80, null, "Namco System 369", null,
            [
                Rel(2011, line: [Platform.Arcade, Platform.PS3, Platform.Xbox360, Platform.WiiU], board: "Namco System 369", developerId: "bandai-namco"),
            ]),
            Fight("tekken7", "Tekken 7", "Tekken 7 is a fighting game developed by Bandai Namco.", "bandai-namco", "Tekken", 81, null, "Namco System ES3", null,
            [
                Rel(2015, line: [Platform.Arcade, Platform.PS4, Platform.XboxOne, Platform.PC], board: "Namco System ES3", developerId: "bandai-namco"),
            ]),
            Fight("tekken8", "Tekken 8", "Tekken 8 is a fighting game developed by Bandai Namco.", "bandai-namco", "Tekken", 82, null, null, null,
            [
                Rel(2024, line: [Platform.PS5, Platform.XboxSeries, Platform.PC], developerId: "bandai-namco"),
            ]),
        ];

        private static Game Fight(
            string id,
            string name,
            string description,
            string developerId,
            string seriesGroup,
            int seriesOrder,
            string? series,
            string? engineId,
            int? steamId,
            ReleaseDate[] releases)
        {
            var platforms = PlatformsOf(releases);
            // A few Guilty Gear lines name no platform. The catalog still needs one, and PC is the list default.
            if (platforms.Length == 0)
            {
                platforms = [Platform.PC];
            }

            return new Game
            {
                GameID = id,
                Name = name,
                Description = description,
                DeveloperID = developerId,
                EngineID = engineId,
                SteamID = steamId,
                Genre = Genre.Fighting,
                SeriesGroup = seriesGroup,
                Series = series,
                SeriesOrder = seriesOrder,
                IsFree = false,
                IsPaid = true,
                IsOpenSource = false,
                PlayWith = [1, 2],
                Platforms = platforms,
                ReleaseDates = releases,
            };
        }

        private static Platform[] PlatformsOf(IEnumerable<ReleaseDate> releases)
        {
            var found = new List<Platform>();
            foreach (var date in ReleaseDate.Flatten(releases))
            {
                if (date.Platform is Platform platform && !found.Contains(platform))
                {
                    found.Add(platform);
                }
                foreach (var linePlatform in date.LinePlatforms)
                {
                    if (!found.Contains(linePlatform))
                    {
                        found.Add(linePlatform);
                    }
                }
            }
            return found.ToArray();
        }

        private static ReleaseDate Rel(
            int? year = null,
            int? month = null,
            int? day = null,
            Platform? platform = null,
            Platform[]? line = null,
            string? name = null,
            string? board = null,
            string? developerId = null,
            string? porterId = null,
            string? collection = null,
            string? note = null,
            bool featured = false,
            ReleaseVersion version = ReleaseVersion.FullGame,
            Region region = Region.Worldwide,
            ReleaseDate[]? ports = null) => new()
        {
            Year = year,
            Month = month,
            Day = day,
            Region = region,
            ReleaseVersion = version,
            Platform = platform,
            LinePlatforms = line ?? [],
            Name = name,
            Board = board,
            DeveloperID = developerId,
            PorterID = porterId,
            Collection = collection,
            Note = note,
            Featured = featured,
            Ports = ports ?? [],
        };
    }
}
