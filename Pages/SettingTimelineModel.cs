using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ASP_site.Data;
using ASP_site.Helpers;
using ASP_site.Models;

namespace ASP_site.Pages
{
    public class SettingTimelineModel : PageModel
    {
        private readonly GameContext _context;

        public SettingTimelineModel(GameContext context)
        {
            _context = context;
            TimelineEntries = new List<YearEntry>();
            AllContentTypes = Enum.GetValues<ContentType>()
                .ToDictionary(e => e.ToString(), e => e.ToString());
            SortOptions = new SelectList(new List<SelectListItem>
            {
                new SelectListItem { Value = "Year", Text = "Year" },
                new SelectListItem { Value = "Title", Text = "Title" },
                new SelectListItem { Value = "Published", Text = "Published" }
            }, "Value", "Text");
            SelectedContentTypes = new List<string>();
            SelectedAgeAppropriateness = new List<string>();
        }

        public string Heading { get; set; } = "Years";
        public SettingCalendar Calendar { get; set; } = SettingCalendar.Gregorian;

        public Dictionary<string, string> AllContentTypes { get; }
        public IList<YearEntry> TimelineEntries { get; set; }
        public SelectList SortOptions { get; }

        [BindProperty(SupportsGet = true)]
        public List<string> SelectedContentTypes { get; set; }

        [BindProperty(SupportsGet = true)]
        public List<string> SelectedAgeAppropriateness { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SortField { get; set; } = "Year";

        public static string GetEra(int year) => YearTimeline.GetEra(year);

        public static string GetEra(int year, SettingCalendar calendar) => YearTimeline.GetEra(year, calendar);

        public static string GetEnumDisplayName(Enum? enumValue) => YearTimeline.GetEnumDisplayName(enumValue);

        protected async Task LoadAsync()
        {
            SearchString = SearchText.Normalize(SearchString);
            if (SelectedContentTypes == null || !SelectedContentTypes.Any())
            {
                SelectedContentTypes = AllContentTypes.Keys.ToList();
            }

            if (SelectedAgeAppropriateness == null || !SelectedAgeAppropriateness.Any())
            {
                SelectedAgeAppropriateness = Enum.GetNames(typeof(AgeAppropriateness)).ToList();
            }

            TimelineEntries = await YearTimeline.LoadAsync(
                _context,
                Calendar,
                SelectedContentTypes,
                AllContentTypes.Count,
                SelectedAgeAppropriateness,
                Enum.GetNames(typeof(AgeAppropriateness)).Length,
                SearchString,
                SortField);
        }
    }
}
