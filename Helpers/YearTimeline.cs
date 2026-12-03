using System.ComponentModel.DataAnnotations;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using ASP_site.Data;
using ASP_site.Models;

namespace ASP_site.Helpers
{
    public static class YearTimeline
    {
        public static async Task<List<YearEntry>> LoadAsync(
            GameContext context,
            SettingCalendar calendar,
            IReadOnlyCollection<string> selectedContentTypes,
            int contentTypeCount,
            IReadOnlyCollection<string> selectedAges,
            int ageCount,
            string? searchString,
            string? sortField)
        {
            searchString = SearchText.Normalize(searchString);
            var catalogGames = await context.Games.AsNoTracking()
                .Where(g => g.SettingYear.HasValue)
                .ToListAsync();
            var catalogBooks = await context.Books.AsNoTracking()
                .Where(b => b.SettingYear.HasValue)
                .ToListAsync();
            var catalogMedia = await context.Media.AsNoTracking()
                .Where(m => m.SettingYear.HasValue)
                .ToListAsync();
            var yearEntries = await context.YearEntries.AsNoTracking().ToListAsync();

            var gamesWithSettingYear = catalogGames
                .Select(g => g.GameID)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            var booksWithSettingYear = catalogBooks
                .Select(b => b.Title)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            var mediaWithSettingYear = catalogMedia
                .Select(m => m.MediaID)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            IEnumerable<YearEntry> entries = catalogGames.Select(YearEntry.FromGame)
                .Concat(catalogBooks.Select(YearEntry.FromBook))
                .Concat(catalogMedia.Select(YearEntry.FromMedia))
                .Concat(yearEntries.Where(e => !IsSupersededByCatalog(e, gamesWithSettingYear, booksWithSettingYear, mediaWithSettingYear)));

            entries = entries.Where(e => e.SettingCalendar == calendar);

            if (selectedContentTypes.Count > 0 && selectedContentTypes.Count < contentTypeCount)
            {
                entries = entries.Where(e => e.Type.HasValue && selectedContentTypes.Contains(e.Type.Value.ToString()));
            }

            if (selectedAges.Count > 0 && selectedAges.Count < ageCount)
            {
                entries = entries.Where(e => e.Age.HasValue && selectedAges.Contains(e.Age.Value.ToString()));
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                entries = entries.Where(s => (s.Title != null && s.Title.Contains(searchString, StringComparison.OrdinalIgnoreCase)) ||
                                             (s.Description != null && s.Description.Contains(searchString, StringComparison.OrdinalIgnoreCase)));
            }

            return sortField switch
            {
                "Title" => entries.OrderBy(e => e.Title).ThenBy(e => e.Year).ToList(),
                "Published" => entries
                    .OrderBy(e => e.GetPublishedYear() ?? int.MaxValue)
                    .ThenBy(e => e.Year)
                    .ThenBy(e => e.Title)
                    .ToList(),
                _ => entries.OrderBy(e => e.Year).ThenBy(e => e.Title).ToList()
            };
        }

        public static string GetEra(int year) => GetEra(year, SettingCalendar.Gregorian);

        public static string GetEra(int year, SettingCalendar calendar)
        {
            if (calendar == SettingCalendar.AfterGuild) return year < 0 ? "Before Guild" : "After Guild";
            if (calendar == SettingCalendar.MiddleEarth) return year < 0 ? "Second Age" : "Third Age";
            if (year <= -3000) return "Prehistory";
            if (year <= -1200) return "Bronze Age";
            if (year <= -550) return "Iron Age";
            if (year <= 1) return "Early Classical";
            if (year <= 476) return "Latter Classical";
            if (year <= 1000) return "Early Medieval";
            if (year <= 1250) return "High Medieval";
            if (year <= 1491) return "Late Medieval";
            if (year <= 1788) return "Renaissance";
            if (year <= 1945) return "Modern";
            if (year <= 2030) return "Contemporary";
            if (year > 2030) return "Future";
            return "Unknown";
        }

        public static string GetEnumDisplayName(Enum? enumValue)
        {
            if (enumValue == null) return "-";
            return enumValue.GetType()
                            .GetMember(enumValue.ToString())
                            .First()
                            .GetCustomAttribute<DisplayAttribute>()?.GetName() ?? enumValue.ToString();
        }

        private static bool IsSupersededByCatalog(
            YearEntry entry,
            HashSet<string> gamesWithSettingYear,
            HashSet<string> booksWithSettingYear,
            HashSet<string> mediaWithSettingYear)
        {
            if (entry.Type == ContentType.GameMission)
            {
                return false;
            }

            if (entry.Type == ContentType.Game
                && !string.IsNullOrEmpty(entry.GameID)
                && gamesWithSettingYear.Contains(entry.GameID))
            {
                return true;
            }

            if (entry.Type == ContentType.Book
                && !string.IsNullOrEmpty(entry.BookTitle)
                && booksWithSettingYear.Contains(entry.BookTitle))
            {
                return true;
            }

            if ((entry.Type == ContentType.Movie || entry.Type == ContentType.Series || entry.Type == ContentType.Episode)
                && !string.IsNullOrEmpty(entry.MediaID)
                && mediaWithSettingYear.Contains(entry.MediaID))
            {
                return true;
            }

            return false;
        }
    }
}
