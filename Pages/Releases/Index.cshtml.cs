using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ASP_site.Data;
using ASP_site.Models;
using ASP_site.Helpers;

namespace ASP_site.Pages.Releases
{
    public class IndexModel : PageModel
    {
        private readonly GameContext _context;

        public IndexModel(GameContext context)
        {
            _context = context;
            AllKinds = Enum.GetValues<ReleaseKind>().ToDictionary(k => k.ToString(), k => FormatKind(k));
            SelectedKinds = new List<string>();
            SortOptions = new SelectList(new List<SelectListItem>
            {
                new SelectListItem { Value = "Date", Text = "Date" },
                new SelectListItem { Value = "Title", Text = "Title" }
            }, "Value", "Text");
        }

        public List<ReleaseEvent> Events { get; set; } = new();
        public Dictionary<string, string> AllKinds { get; }
        public SelectList SortOptions { get; }

        [BindProperty(SupportsGet = true)]
        public List<string> SelectedKinds { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SortField { get; set; } = "Date";

        public async Task OnGetAsync()
        {
            SearchString = SearchText.Normalize(SearchString);
            var defaultKinds = new[] { nameof(ReleaseKind.Game), nameof(ReleaseKind.Book), nameof(ReleaseKind.Media), nameof(ReleaseKind.CollectedEdition) };
            if (SelectedKinds == null || !SelectedKinds.Any())
            {
                SelectedKinds = defaultKinds.ToList();
            }

            var selected = SelectedKinds
                .Select(k => Enum.TryParse<ReleaseKind>(k, out var kind) ? kind : (ReleaseKind?)null)
                .Where(k => k.HasValue)
                .Select(k => k!.Value)
                .ToHashSet();

            var events = new List<ReleaseEvent>();

            if (selected.Contains(ReleaseKind.Game))
            {
                var games = await _context.Games.AsNoTracking().ToListAsync();
                foreach (var game in games)
                {
                    if (game.ReleaseDates.Length > 0)
                    {
                        foreach (var date in ReleaseDate.Flatten(game.ReleaseDates))
                        {
                            if (date.Year is not int year)
                            {
                                continue;
                            }
                            var platformNames = date.LinePlatforms.Length > 0
                                ? date.LinePlatforms.Select(ReleaseDate.FormatPlatform)
                                : date.Platform is Platform platform
                                    ? new[] { ReleaseDate.FormatPlatform(platform) }
                                    : Array.Empty<string>();
                            var detailParts = new List<string>();
                            if (platformNames.Any())
                            {
                                detailParts.Add(string.Join(", ", platformNames));
                            }
                            if (!string.IsNullOrEmpty(date.Collection))
                            {
                                detailParts.Add(date.Collection);
                            }
                            detailParts.Add(ReleaseDate.FormatReleaseType(date.ReleaseVersion));
                            detailParts.Add(ReleaseDate.FormatRegion(date.Region));
                            events.Add(new ReleaseEvent
                            {
                                Year = year,
                                Month = date.Month,
                                Day = date.Day,
                                Title = string.IsNullOrEmpty(date.Name) ? game.Name : date.Name,
                                Kind = ReleaseKind.Game,
                                Detail = string.Join(" · ", detailParts),
                                Href = $"/Games/{Uri.EscapeDataString(game.GameID)}"
                            });
                        }
                    }
                    else if (game.Year.HasValue)
                    {
                        events.Add(new ReleaseEvent
                        {
                            Year = game.Year.Value,
                            Title = game.Name,
                            Kind = ReleaseKind.Game,
                            Href = $"/Games/{Uri.EscapeDataString(game.GameID)}"
                        });
                    }
                }
            }

            if (selected.Contains(ReleaseKind.Book))
            {
                var books = await _context.Books.AsNoTracking().ToListAsync();
                foreach (var book in books.Where(b => b.PublicationYear.HasValue))
                {
                    events.Add(new ReleaseEvent
                    {
                        Year = book.PublicationYear!.Value,
                        Month = book.PublicationMonth,
                        Title = book.Title,
                        Kind = ReleaseKind.Book,
                        Detail = book.Author,
                        Href = $"/Books/{Uri.EscapeDataString(book.Title)}"
                    });
                }
            }

            if (selected.Contains(ReleaseKind.Media))
            {
                var media = await _context.Media.AsNoTracking().ToListAsync();
                foreach (var item in media.Where(m => m.ReleaseYear > 0))
                {
                    events.Add(new ReleaseEvent
                    {
                        Year = item.ReleaseYear,
                        Month = item.ReleaseMonth,
                        Day = item.ReleaseDay,
                        Title = item.Title,
                        Kind = ReleaseKind.Media,
                        Detail = item.MediaType.ToString(),
                        Href = $"/Media/{Uri.EscapeDataString(item.MediaID)}"
                    });
                }
            }

            if (selected.Contains(ReleaseKind.CollectedEdition))
            {
                var editions = await _context.CollectedEditions.AsNoTracking().ToListAsync();
                foreach (var edition in editions.Where(e => e.ReleaseYear.HasValue))
                {
                    events.Add(new ReleaseEvent
                    {
                        Year = edition.ReleaseYear!.Value,
                        Month = edition.ReleaseMonth,
                        Day = edition.ReleaseDay,
                        Title = edition.Title,
                        Kind = ReleaseKind.CollectedEdition,
                        Detail = string.IsNullOrEmpty(edition.Format) ? edition.Line : $"{edition.Line} · {edition.Format}"
                    });
                }
            }

            if (selected.Contains(ReleaseKind.ComicIssue))
            {
                var issues = await _context.ComicIssues.AsNoTracking().ToListAsync();
                foreach (var issue in issues.Where(i => i.PublishYear.HasValue))
                {
                    events.Add(new ReleaseEvent
                    {
                        Year = issue.PublishYear!.Value,
                        Month = issue.PublishMonth,
                        Title = $"{issue.SeriesTitle} #{issue.IssueNumber}",
                        Kind = ReleaseKind.ComicIssue,
                        Detail = issue.Author
                    });
                }
            }

            if (!string.IsNullOrEmpty(SearchString))
            {
                events = events.Where(e =>
                    e.Title.Contains(SearchString, StringComparison.OrdinalIgnoreCase)
                    || (e.Detail != null && e.Detail.Contains(SearchString, StringComparison.OrdinalIgnoreCase))).ToList();
            }

            Events = SortField == "Title"
                ? events.OrderBy(e => e.Title).ThenBy(e => e.Year).ThenBy(e => e.Month ?? 0).ToList()
                : events.OrderBy(e => e.Year).ThenBy(e => e.Month ?? 0).ThenBy(e => e.Day ?? 0).ThenBy(e => e.Title).ToList();
        }

        public static string FormatKind(ReleaseKind kind) => kind switch
        {
            ReleaseKind.Game => "Game",
            ReleaseKind.Book => "Book",
            ReleaseKind.Media => "Movie / TV",
            ReleaseKind.ComicIssue => "Comic issue",
            ReleaseKind.CollectedEdition => "Collected edition",
            _ => kind.ToString()
        };

        public static string FormatDate(ReleaseEvent entry)
        {
            if (entry.Day.HasValue && entry.Month.HasValue)
            {
                return $"{ViewHelper.GetMonthName(entry.Month)} {entry.Day}, {entry.Year}";
            }
            if (entry.Month.HasValue)
            {
                return $"{ViewHelper.GetMonthName(entry.Month)} {entry.Year}";
            }
            return entry.Year.ToString();
        }
    }
}
