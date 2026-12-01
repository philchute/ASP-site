using ASP_site.Models;

namespace ASP_site.Data.Initializers
{
    public static class AlienPredatorInitializer
    {
        public static Media[] GetMedia() =>
        [
            Movie("media-prometheus-2012", "Prometheus", 2012, 6, 8, 2093,
                "Ridley Scott's 2012 Alien prequel."),
            Movie("media-alien-covenant-2017", "Alien: Covenant", 2017, 5, 19, 2104,
                "Ridley Scott's 2017 sequel to Prometheus."),
            Movie("media-alien-1979", "Alien", 1979, 5, 25, 2122,
                "Ridley Scott's 1979 science-fiction horror film."),
            Movie("media-alien-romulus-2024", "Alien: Romulus", 2024, 8, 16, 2142,
                "Fede Álvarez's 2024 film set between Alien and Aliens."),
            Movie("media-aliens-1986", "Aliens", 1986, 7, 18, 2179,
                "James Cameron's 1986 sequel to Alien."),
            Movie("media-alien-3-1992", "Alien 3", 1992, 5, 22, 2179,
                "David Fincher's 1992 sequel to Aliens."),
            Movie("media-alien-resurrection-1997", "Alien Resurrection", 1997, 11, 26, 2381,
                "Jean-Pierre Jeunet's 1997 sequel to Alien 3."),
            Movie("media-prey-2022", "Prey", 2022, 8, 5, 1719,
                "Dan Trachtenberg's 2022 Predator prequel."),
            Movie("media-predator-1987", "Predator", 1987, 6, 12, 1987,
                "John McTiernan's 1987 science-fiction action film."),
            Movie("media-predator-2-1990", "Predator 2", 1990, 11, 21, 1997,
                "Stephen Hopkins's 1990 sequel to Predator."),
            Movie("media-predators-2010", "Predators", 2010, 7, 9, 2010,
                "Nimród Antal's 2010 stand-alone sequel to Predator."),
            Movie("media-the-predator-2018", "The Predator", 2018, 9, 14, 2018,
                "Shane Black's 2018 sequel to Predator."),
            Movie("media-alien-vs-predator-2004", "Alien vs. Predator", 2004, 8, 13, 2004,
                "Paul W. S. Anderson's 2004 crossover film."),
            Movie("media-aliens-vs-predator-requiem-2007", "Aliens vs. Predator: Requiem", 2007, 12, 25, 2004,
                "The Brothers Strause's 2007 sequel to Alien vs. Predator."),
        ];

        private static Media Movie(
            string id,
            string title,
            int releaseYear,
            int month,
            int day,
            int settingYear,
            string description,
            AgeAppropriateness age = AgeAppropriateness.Teen) => new()
        {
            MediaID = id,
            Title = title,
            MediaType = MediaType.Movie,
            ReleaseYear = releaseYear,
            ReleaseMonth = month,
            ReleaseDay = day,
            SettingYear = settingYear,
            Age = age,
            Description = description
        };
    }
}
