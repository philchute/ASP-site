using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Linq;
using ASP_site.Models;
using ASP_site.Data;
using ASP_site.Helpers;
using System.ComponentModel.DataAnnotations;
using System;
using System.Reflection;
using System.Text;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ASP_site.Pages.Events
{
    public class IndexModel : PageModel
    {
        public const int CalendarChipLimit = 3;

        private static readonly string[] DefaultCategoryGroups = { "Esports", "Racing", "Sports" };

        private readonly GameContext _context;
        private TimeZoneInfo _eastern = TimeZoneInfo.Utc;
        private TimeZoneInfo _displayZone = TimeZoneInfo.Utc;

        public Dictionary<string, string> AllCategoryGroups { get; private set; }
        public Dictionary<string, string> AllCategories { get; private set; }
        public Dictionary<string, string> AllPlatforms { get; private set; }

        public IndexModel(GameContext context)
        {
            _context = context;
            EventList = new List<Event>();
            EventViews = new List<EventView>();
            CalendarDays = new List<CalendarCell>();

            AllCategoryGroups = Enum.GetValues(typeof(EventCategoryGroup))
                .Cast<EventCategoryGroup>()
                .ToDictionary(e => e.ToString(), e => e.ToString());
            AllCategories = Enum.GetValues(typeof(EventCategory))
                .Cast<EventCategory>()
                .ToDictionary(e => e.ToString(), e => GetEnumDisplayName(e));
            AllPlatforms = Enum.GetValues(typeof(WatchPlatform))
                .Cast<WatchPlatform>()
                .ToDictionary(e => e.ToString(), e => e.ToString());

            SortOptions = new SelectList(new List<SelectListItem>
            {
                new SelectListItem { Value = "Day", Text = "Date" },
                new SelectListItem { Value = "Name", Text = "Name" }
            }, "Value", "Text");

            TimeZoneOptions = new SelectList(new List<SelectListItem>
            {
                new SelectListItem { Value = "ET", Text = "Eastern (ET)" },
                new SelectListItem { Value = "CT", Text = "Central (CT)" },
                new SelectListItem { Value = "MT", Text = "Mountain (MT)" },
                new SelectListItem { Value = "PT", Text = "Pacific (PT)" },
                new SelectListItem { Value = "UTC", Text = "UTC" },
                new SelectListItem { Value = "local", Text = "Browser local" }
            }, "Value", "Text");

            SelectedCategoryGroups = new List<string>();
            SelectedCategories = new List<string>();
            SelectedPlatforms = new List<string>();
            OfferedCategoryGroups = new List<string>();
            OfferedCategories = new List<string>();
            OfferedPlatforms = new List<string>();
            LegendGroups = new List<EventCategoryGroup>();
        }

        public IList<Event> EventList { get; set; }
        public IList<EventView> EventViews { get; set; }
        public IList<CalendarCell> CalendarDays { get; set; }
        public IReadOnlyDictionary<DateOnly, List<EventView>> EventsByDay { get; private set; } =
            new Dictionary<DateOnly, List<EventView>>();

        public DateOnly TodayInZone { get; private set; }
        public DateOnly CalendarMonthStart { get; private set; }
        public string TzSuffix { get; private set; } = "ET";
        public string TimeZoneLabel { get; private set; } = "Eastern";

        public bool IsCalendarView => string.Equals(View, "calendar", StringComparison.OrdinalIgnoreCase);

        [BindProperty(SupportsGet = true)]
        public List<string> SelectedCategoryGroups { get; set; }

        [BindProperty(SupportsGet = true)]
        public List<string> SelectedCategories { get; set; }

        [BindProperty(SupportsGet = true)]
        public List<string> SelectedPlatforms { get; set; }

        [BindProperty(SupportsGet = true)]
        public List<string> OfferedCategoryGroups { get; set; }

        [BindProperty(SupportsGet = true)]
        public List<string> OfferedCategories { get; set; }

        [BindProperty(SupportsGet = true)]
        public List<string> OfferedPlatforms { get; set; }

        public IReadOnlyList<EventCategoryGroup> LegendGroups { get; private set; }

        [BindProperty(SupportsGet = true)]
        public bool ShowPastEvents { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SortField { get; set; } = "Day";
        public SelectList? SortOptions { get; set; }
        public SelectList? TimeZoneOptions { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? View { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Tz { get; set; } = "ET";

        [BindProperty(SupportsGet = true)]
        public string? TzIana { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Range { get; set; } = "all";

        [BindProperty(SupportsGet = true)]
        public int Year { get; set; }

        [BindProperty(SupportsGet = true)]
        public int Month { get; set; }

        public async Task OnGetAsync()
        {
            await LoadPageAsync();
        }

        public async Task<IActionResult> OnGetExportAsync()
        {
            await LoadEventViewsAsync(IsCalendarView);
            var csv = BuildCsv();
            return File(Encoding.UTF8.GetBytes(csv), "text/csv", "events.csv");
        }

        public async Task<IActionResult> OnGetEventsPdfAsync()
        {
            await LoadEventViewsAsync(IsCalendarView);
            QuestPDF.Settings.EnableDebugging = false;
            var generated = DateTime.Now.ToString("yyyy-MM-dd");
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(1, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(9));
                    page.Header()
                        .Column(c =>
                        {
                            c.Item().Text("Events")
                                .SemiBold().FontSize(18).FontColor(Colors.Black);
                            c.Item().Text($"Generated {generated} · {EventViews.Count} events (times in {TzSuffix})")
                                .FontSize(10).FontColor(Colors.Grey.Darken1);
                        });
                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(x =>
                        {
                            if (!EventViews.Any())
                            {
                                x.Item().Text("No events match your filters.").Italic().FontColor(Colors.Grey.Darken1);
                                return;
                            }
                            foreach (var row in EventViews)
                            {
                                var evt = row.Event;
                                var watchStr = FormatWatch(evt);
                                x.Item().PaddingVertical(4)
                                    .Column(c =>
                                    {
                                        c.Item().Text(evt.Name ?? "-").Bold().FontSize(10).FontColor(Colors.Black);
                                        c.Item().Text($"{row.DateText} · {row.TimeText} · {row.Status} · {watchStr} · {row.CategoryText}")
                                            .FontSize(8).FontColor(Colors.Grey.Darken1);
                                        if (!string.IsNullOrEmpty(evt.Description))
                                            c.Item().PaddingTop(2).Text(evt.Description).FontSize(8).FontColor(Colors.Grey.Darken2);
                                    });
                                x.Item().LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten2);
                            }
                        });
                    page.Footer()
                        .AlignCenter()
                        .Text(x => { x.Span("Events"); x.Span(" · "); x.CurrentPageNumber(); });
                });
            });
            var stream = new MemoryStream();
            document.GeneratePdf(stream);
            stream.Position = 0;
            return File(stream, "application/pdf", "events.pdf");
        }

        private async Task LoadPageAsync()
        {
            await LoadEventViewsAsync(IsCalendarView);
            if (IsCalendarView)
            {
                BuildCalendarDays();
            }
        }

        private async Task LoadEventViewsAsync(bool forCalendar)
        {
            EnsureFilterDefaults();
            ResolveZones();
            EnsureCalendarMonth();

            var postedOfferedGroups = OfferedCategoryGroups?.ToList() ?? new List<string>();
            var postedOfferedCategories = OfferedCategories?.ToList() ?? new List<string>();
            var postedOfferedPlatforms = OfferedPlatforms?.ToList() ?? new List<string>();
            var postedGroups = SelectedCategoryGroups?.ToList() ?? new List<string>();
            var postedCategories = SelectedCategories?.ToList() ?? new List<string>();
            var postedPlatforms = SelectedPlatforms?.ToList() ?? new List<string>();

            var facetBounds = GetListFetchBounds();
            var facetEvents = await QueryEventsAsync(facetBounds.Min, facetBounds.Max, applySelection: false, applySearch: false);
            var facetViews = ApplyDisplayDateFilter(facetEvents.Select(ToView).ToList(), forCalendar: false);

            var visibleGroups = InEnumOrder(AllCategoryGroups.Keys, DistinctKeys(facetViews, e => e.CategoryGroup?.ToString()));
            var visibleCategories = InEnumOrder(AllCategories.Keys, DistinctKeys(facetViews, e => e.Category?.ToString()));
            var visiblePlatforms = InEnumOrder(AllPlatforms.Keys, DistinctKeys(facetViews, e => e.Platform?.ToString()));

            SelectedCategoryGroups = MergeFacetSelection(postedOfferedGroups, postedGroups, visibleGroups, DefaultCategoryGroups);
            SelectedCategories = MergeFacetSelection(postedOfferedCategories, postedCategories, visibleCategories);
            SelectedPlatforms = MergeFacetSelection(postedOfferedPlatforms, postedPlatforms, visiblePlatforms);
            OfferedCategoryGroups = visibleGroups;
            OfferedCategories = visibleCategories;
            OfferedPlatforms = visiblePlatforms;

            List<EventView> views;
            if (forCalendar)
            {
                var bounds = GetCalendarFetchBounds();
                var events = await QueryEventsAsync(bounds.Min, bounds.Max, applySelection: true, applySearch: true);
                views = ApplyDisplayDateFilter(events.Select(ToView).ToList(), forCalendar: true);
            }
            else
            {
                views = facetViews.Where(v => IncludeEvent(v.Event)).ToList();
            }

            EventViews = SortViews(views);
            EventList = EventViews.Select(v => v.Event).ToList();
            LegendGroups = Enum.GetValues<EventCategoryGroup>()
                .Where(g => EventViews.Any(v => v.Event.CategoryGroup == g))
                .ToList();
        }

        private void EnsureFilterDefaults()
        {
            SearchString = SearchText.Normalize(SearchString);
            SelectedCategoryGroups ??= new List<string>();
            SelectedCategories ??= new List<string>();
            SelectedPlatforms ??= new List<string>();
            OfferedCategoryGroups ??= new List<string>();
            OfferedCategories ??= new List<string>();
            OfferedPlatforms ??= new List<string>();
            if (string.IsNullOrWhiteSpace(View))
            {
                View = "list";
            }
            if (string.IsNullOrWhiteSpace(Tz))
            {
                Tz = "ET";
            }
            if (string.IsNullOrWhiteSpace(Range))
            {
                Range = "all";
            }
            if (string.IsNullOrWhiteSpace(SortField))
            {
                SortField = "Day";
            }
        }

        private void ResolveZones()
        {
            _eastern = FindTimeZone("America/New_York", "Eastern Standard Time");
            _displayZone = ResolveDisplayZone(Tz, TzIana);
            var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, _displayZone);
            TodayInZone = DateOnly.FromDateTime(now);
            TzSuffix = GetTzSuffix(Tz, _displayZone, now);
            TimeZoneLabel = GetTimeZoneLabel(Tz, _displayZone);
        }

        private void EnsureCalendarMonth()
        {
            var anchor = GetRangeWindow()?.Start ?? TodayInZone;
            if (Year < 1 || Month < 1 || Month > 12)
            {
                Year = anchor.Year;
                Month = anchor.Month;
            }
            CalendarMonthStart = new DateOnly(Year, Month, 1);
        }

        private (DateOnly? Min, DateOnly? Max) GetCalendarFetchBounds()
        {
            var monthEnd = CalendarMonthStart.AddMonths(1).AddDays(-1);
            var min = CalendarMonthStart.AddDays(-1);
            var max = monthEnd.AddDays(1);
            var window = GetRangeWindow();
            if (window != null)
            {
                var rangeMin = window.Value.Start.AddDays(-1);
                var rangeMax = window.Value.End.AddDays(1);
                if (rangeMin < min) min = rangeMin;
                if (rangeMax > max) max = rangeMax;
            }
            return (min, max);
        }

        private (DateOnly? Min, DateOnly? Max) GetListFetchBounds()
        {
            var window = GetRangeWindow();
            if (window != null)
            {
                return (window.Value.Start.AddDays(-1), window.Value.End.AddDays(1));
            }
            if (!ShowPastEvents)
            {
                return (TodayInZone.AddDays(-1), null);
            }
            return (null, null);
        }

        private (DateOnly Start, DateOnly End)? GetRangeWindow()
        {
            var key = (Range ?? "all").Trim().ToLowerInvariant();
            return key switch
            {
                "today" => (TodayInZone, TodayInZone),
                "weekend" => GetWeekendWindow(TodayInZone),
                "week" => (TodayInZone, TodayInZone.AddDays(6)),
                _ => null
            };
        }

        private static (DateOnly Start, DateOnly End) GetWeekendWindow(DateOnly today)
        {
            DateOnly saturday;
            if (today.DayOfWeek == DayOfWeek.Saturday)
            {
                saturday = today;
            }
            else if (today.DayOfWeek == DayOfWeek.Sunday)
            {
                saturday = today.AddDays(-1);
            }
            else
            {
                saturday = today.AddDays(6 - (int)today.DayOfWeek);
            }
            return (saturday, saturday.AddDays(1));
        }

        private async Task<List<Event>> QueryEventsAsync(DateOnly? minDay, DateOnly? maxDay, bool applySelection, bool applySearch)
        {
            IQueryable<Event> query = _context.Events.AsQueryable();

            if (minDay.HasValue)
            {
                var min = minDay.Value;
                query = query.Where(e => (e.EndDay ?? e.Day) >= min);
            }
            if (maxDay.HasValue)
            {
                var max = maxDay.Value;
                query = query.Where(e => e.Day <= max);
            }

            if (applySelection)
            {
                if (IsEmptyNarrowing(SelectedCategoryGroups, OfferedCategoryGroups)
                    || IsEmptyNarrowing(SelectedCategories, OfferedCategories)
                    || IsEmptyNarrowing(SelectedPlatforms, OfferedPlatforms))
                {
                    query = query.Where(e => false);
                }
                else
                {
                    if (SelectionIsNarrowed(SelectedCategoryGroups, OfferedCategoryGroups))
                    {
                        query = query.Where(e => e.CategoryGroup.HasValue && SelectedCategoryGroups.Contains(e.CategoryGroup.Value.ToString()));
                    }
                    if (SelectionIsNarrowed(SelectedCategories, OfferedCategories))
                    {
                        query = query.Where(e => e.Category.HasValue && SelectedCategories.Contains(e.Category.Value.ToString()));
                    }
                    if (SelectionIsNarrowed(SelectedPlatforms, OfferedPlatforms))
                    {
                        query = query.Where(e => e.Platform.HasValue && SelectedPlatforms.Contains(e.Platform.Value.ToString()));
                    }
                }
            }
            if (applySearch && !string.IsNullOrEmpty(SearchString))
            {
                query = query.Where(e =>
                    (e.Name != null && e.Name.Contains(SearchString, StringComparison.OrdinalIgnoreCase)) ||
                    (e.Description != null && e.Description.Contains(SearchString, StringComparison.OrdinalIgnoreCase)));
            }

            return await query.ToListAsync();
        }

        private List<EventView> ApplyDisplayDateFilter(List<EventView> views, bool forCalendar)
        {
            var window = GetRangeWindow();
            IEnumerable<EventView> filtered = views;

            if (window != null)
            {
                filtered = filtered.Where(v => Overlaps(v.DisplayDay, v.DisplayEndDay, window.Value.Start, window.Value.End));
            }
            else if (forCalendar)
            {
                var monthEnd = CalendarMonthStart.AddMonths(1).AddDays(-1);
                filtered = filtered.Where(v => Overlaps(v.DisplayDay, v.DisplayEndDay, CalendarMonthStart, monthEnd));
            }
            else if (!ShowPastEvents)
            {
                filtered = filtered.Where(v => v.DisplayEndDay >= TodayInZone);
            }

            return filtered.ToList();
        }

        private List<EventView> SortViews(List<EventView> views)
        {
            if (string.Equals(SortField, "Name", StringComparison.OrdinalIgnoreCase))
            {
                return views
                    .OrderBy(v => v.Event.Name)
                    .ThenBy(v => v.DisplayDay)
                    .ThenBy(v => v.DisplayTime == null ? 1 : 0)
                    .ThenBy(v => v.DisplayTime)
                    .ToList();
            }

            views.Sort(CompareListEvents);
            return views;
        }

        /// <summary>
        /// Live events first, soonest ending time first. Other events stay in start order.
        /// </summary>
        public static int CompareListEvents(EventView a, EventView b)
        {
            var live = (a.IsLive ? 0 : 1).CompareTo(b.IsLive ? 0 : 1);
            if (live != 0) return live;

            if (a.IsLive && b.IsLive)
            {
                var endDay = a.DisplayEndDay.CompareTo(b.DisplayEndDay);
                if (endDay != 0) return endDay;
                var endTime = EndSortKey(a).CompareTo(EndSortKey(b));
                if (endTime != 0) return endTime;
                return string.Compare(a.Event.Name, b.Event.Name, StringComparison.OrdinalIgnoreCase);
            }

            var day = a.DisplayDay.CompareTo(b.DisplayDay);
            if (day != 0) return day;
            var missing = (a.DisplayTime == null ? 1 : 0).CompareTo(b.DisplayTime == null ? 1 : 0);
            if (missing != 0) return missing;
            if (a.DisplayTime.HasValue && b.DisplayTime.HasValue)
            {
                var time = a.DisplayTime.Value.CompareTo(b.DisplayTime.Value);
                if (time != 0) return time;
            }
            return string.Compare(a.Event.Name, b.Event.Name, StringComparison.OrdinalIgnoreCase);
        }

        private static TimeOnly EndSortKey(EventView view) => view.DisplayEndTime ?? TimeOnly.MaxValue;

        public static string FormatTimeRange(TimeOnly? start, TimeOnly? end, string? timeDisplay, string? suffix)
        {
            if (!string.IsNullOrEmpty(timeDisplay)) return timeDisplay;
            if (!start.HasValue) return string.Empty;
            var startText = start.Value.ToString("h:mm tt");
            var body = end.HasValue && end.Value != start.Value
                ? $"{startText} – {end.Value:h:mm tt}"
                : startText;
            return string.IsNullOrEmpty(suffix) ? body : $"{body} {suffix}";
        }

        public static string FormatEndText(DateOnly startDay, DateOnly endDay, TimeOnly? endTime, string? timeDisplay, string? suffix)
        {
            if (!string.IsNullOrEmpty(timeDisplay)) return string.Empty;
            if (endDay == startDay && !endTime.HasValue) return string.Empty;
            var parts = new List<string>();
            if (endDay != startDay)
                parts.Add(endDay.ToString("MMMM d, yyyy"));
            if (endTime.HasValue)
                parts.Add(Event.FormatTime(endTime, null, suffix));
            return parts.Count == 0 ? string.Empty : "Ends " + string.Join(" ", parts);
        }

        /// <summary>
        /// Keeps a checkbox off when it was offered and unchecked. A series that was not on the form starts checked.
        /// An empty offer is a first visit: every visible value is checked, unless <paramref name="firstLoadAllowList"/> limits that set.
        /// A posted selection with no offer is a bookmark and stays limited to what it named.
        /// </summary>
        public static List<string> MergeFacetSelection(
            IReadOnlyCollection<string>? offered,
            IReadOnlyCollection<string>? selected,
            IReadOnlyCollection<string> nowVisible,
            IReadOnlyCollection<string>? firstLoadAllowList = null)
        {
            var visible = nowVisible.Distinct(StringComparer.Ordinal).ToList();
            var offeredSet = offered ?? Array.Empty<string>();
            var selectedSet = selected ?? Array.Empty<string>();

            if (offeredSet.Count == 0)
            {
                if (selectedSet.Count > 0)
                    return visible.Where(v => selectedSet.Contains(v)).ToList();
                if (firstLoadAllowList == null)
                    return visible;
                var preferred = visible.Where(firstLoadAllowList.Contains).ToList();
                return preferred.Count > 0 ? preferred : visible;
            }

            var explicitlyOff = new HashSet<string>(offeredSet, StringComparer.Ordinal);
            explicitlyOff.ExceptWith(selectedSet);
            return visible.Where(v => !explicitlyOff.Contains(v)).ToList();
        }

        private static List<string> DistinctKeys(IEnumerable<EventView> views, Func<Event, string?> key)
        {
            return views
                .Select(v => key(v.Event))
                .Where(k => !string.IsNullOrEmpty(k))
                .Distinct(StringComparer.Ordinal)
                .Cast<string>()
                .ToList();
        }

        private static List<string> InEnumOrder(IEnumerable<string> enumOrder, IReadOnlyCollection<string> present)
        {
            var set = new HashSet<string>(present, StringComparer.Ordinal);
            return enumOrder.Where(set.Contains).ToList();
        }

        private bool IncludeEvent(Event evt)
        {
            if (!string.IsNullOrEmpty(SearchString))
            {
                var nameHit = evt.Name != null && evt.Name.Contains(SearchString, StringComparison.OrdinalIgnoreCase);
                var descriptionHit = evt.Description != null && evt.Description.Contains(SearchString, StringComparison.OrdinalIgnoreCase);
                if (!nameHit && !descriptionHit) return false;
            }
            if (!IncludeKey(evt.CategoryGroup?.ToString(), SelectedCategoryGroups, OfferedCategoryGroups)) return false;
            if (!IncludeKey(evt.Category?.ToString(), SelectedCategories, OfferedCategories)) return false;
            if (!IncludeKey(evt.Platform?.ToString(), SelectedPlatforms, OfferedPlatforms)) return false;
            return true;
        }

        private static bool IncludeKey(string? key, IReadOnlyList<string> selected, IReadOnlyList<string> offered)
        {
            if (!SelectionIsNarrowed(selected, offered)) return true;
            return key != null && selected.Contains(key);
        }

        private static bool IsEmptyNarrowing(IReadOnlyList<string> selected, IReadOnlyList<string> offered)
            => SelectionIsNarrowed(selected, offered) && selected.Count == 0;

        private static bool SelectionIsNarrowed(IReadOnlyList<string> selected, IReadOnlyList<string> offered)
        {
            if (offered.Count == 0) return false;
            if (selected.Count < offered.Count) return true;
            var set = new HashSet<string>(selected, StringComparer.Ordinal);
            return offered.Any(o => !set.Contains(o));
        }

        private void BuildCalendarDays()
        {
            var byDay = new Dictionary<DateOnly, List<EventView>>();
            foreach (var view in EventViews)
            {
                var last = view.DisplayEndDay < view.DisplayDay ? view.DisplayDay : view.DisplayEndDay;
                for (var day = view.DisplayDay; day <= last; day = day.AddDays(1))
                {
                    if (!byDay.TryGetValue(day, out var list))
                    {
                        list = new List<EventView>();
                        byDay[day] = list;
                    }
                    list.Add(view);
                }
            }
            foreach (var list in byDay.Values)
            {
                list.Sort(CompareDayEvents);
            }
            EventsByDay = byDay;

            var window = GetRangeWindow();
            var first = CalendarMonthStart;
            var gridStart = first.AddDays(-(int)first.DayOfWeek);
            var cells = new List<CalendarCell>(42);
            for (var i = 0; i < 42; i++)
            {
                var date = gridStart.AddDays(i);
                EventsByDay.TryGetValue(date, out var dayEvents);
                cells.Add(new CalendarCell
                {
                    Date = date,
                    IsCurrentMonth = date.Month == first.Month && date.Year == first.Year,
                    IsToday = date == TodayInZone,
                    IsWeekend = date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday,
                    IsInRange = window == null || (date >= window.Value.Start && date <= window.Value.End),
                    Events = dayEvents ?? new List<EventView>()
                });
            }
            CalendarDays = cells;
            if (cells.Count == 42 && cells.Skip(35).All(c => !c.IsCurrentMonth && c.Events.Count == 0))
            {
                CalendarDays = cells.Take(35).ToList();
            }
        }

        private static int CompareDayEvents(EventView a, EventView b)
        {
            var live = (a.IsLive ? 0 : 1).CompareTo(b.IsLive ? 0 : 1);
            if (live != 0) return live;
            if (a.IsLive && b.IsLive)
            {
                var endDay = a.DisplayEndDay.CompareTo(b.DisplayEndDay);
                if (endDay != 0) return endDay;
                var endTime = EndSortKey(a).CompareTo(EndSortKey(b));
                if (endTime != 0) return endTime;
            }
            else
            {
                var aMissing = a.DisplayTime == null ? 1 : 0;
                var bMissing = b.DisplayTime == null ? 1 : 0;
                var missing = aMissing.CompareTo(bMissing);
                if (missing != 0) return missing;
                if (a.DisplayTime.HasValue && b.DisplayTime.HasValue)
                {
                    var time = a.DisplayTime.Value.CompareTo(b.DisplayTime.Value);
                    if (time != 0) return time;
                }
            }
            return string.Compare(a.Event.Name, b.Event.Name, StringComparison.OrdinalIgnoreCase);
        }

        private static bool Overlaps(DateOnly start, DateOnly end, DateOnly windowStart, DateOnly windowEnd)
            => start <= windowEnd && end >= windowStart;

        public EventView ToView(Event evt)
        {
            var categoryText = evt.CategoryGroup?.ToString() ?? "-";
            if (evt.Category.HasValue && evt.Category != EventCategory.Other)
            {
                categoryText += $" / {GetEnumDisplayName(evt.Category)}";
            }

            var dateOnly = !string.IsNullOrEmpty(evt.TimeDisplay) || !evt.SortTime.HasValue;
            DateOnly displayDay;
            TimeOnly? displayTime;
            DateOnly displayEndDay;
            TimeOnly? displayEndTime;
            DateTime? startUtc = null;
            DateTime? endUtc = null;

            if (dateOnly)
            {
                displayDay = evt.Day;
                displayTime = evt.SortTime;
                displayEndDay = evt.EndDay ?? evt.Day;
                displayEndTime = null;
            }
            else
            {
                var converted = ConvertFromEastern(evt.Day, evt.SortTime!.Value, _eastern, _displayZone);
                displayDay = converted.Day;
                displayTime = converted.Time;
                startUtc = converted.Utc;

                if (evt.EndTime.HasValue)
                {
                    var end = ConvertFromEastern(evt.EndDay ?? evt.Day, evt.EndTime.Value, _eastern, _displayZone);
                    displayEndDay = end.Day;
                    displayEndTime = end.Time;
                    endUtc = end.Utc;
                }
                else
                {
                    displayEndDay = evt.EndDay ?? displayDay;
                    displayEndTime = null;
                }
            }

            if (displayEndDay < displayDay)
                displayEndDay = displayDay;

            var status = GetStatus(evt.IsPointInTime, dateOnly, displayDay, displayEndDay, startUtc, endUtc);
            return new EventView
            {
                Event = evt,
                DisplayDay = displayDay,
                DisplayEndDay = displayEndDay,
                DisplayTime = displayTime,
                DisplayEndTime = displayEndTime,
                TimeText = FormatTimeRange(displayTime, displayEndTime, evt.TimeDisplay, TzSuffix),
                ChipTimeText = Event.FormatTime(displayTime, evt.TimeDisplay, suffix: null),
                EndText = FormatEndText(displayDay, displayEndDay, displayEndTime, evt.TimeDisplay, TzSuffix),
                DateText = Event.FormatDateRange(displayDay, displayEndDay),
                CategoryText = categoryText,
                WatchText = FormatWatch(evt),
                UtcIso = startUtc?.ToString("yyyy-MM-ddTHH:mm:ssZ") ?? GetUtcIsoForEvent(evt),
                Status = status
            };
        }

        private EventTiming GetStatus(bool point, bool dateOnly, DateOnly displayDay, DateOnly displayEndDay, DateTime? startUtc, DateTime? endUtc)
        {
            var nowUtc = DateTime.UtcNow;
            if (point)
            {
                if (startUtc.HasValue)
                    return nowUtc < startUtc.Value ? EventTiming.Upcoming : EventTiming.Ended;
                return TodayInZone <= displayDay ? EventTiming.Upcoming : EventTiming.Ended;
            }

            if (dateOnly || !startUtc.HasValue)
            {
                if (TodayInZone < displayDay) return EventTiming.Upcoming;
                if (TodayInZone > displayEndDay) return EventTiming.Ended;
                return EventTiming.Live;
            }

            if (nowUtc < startUtc.Value) return EventTiming.Upcoming;
            if (endUtc.HasValue)
                return nowUtc < endUtc.Value ? EventTiming.Live : EventTiming.Ended;
            if (TodayInZone > displayEndDay) return EventTiming.Ended;
            return EventTiming.Live;
        }

        public static (DateOnly Day, TimeOnly Time, DateTime Utc) ConvertFromEastern(DateOnly day, TimeOnly time, TimeZoneInfo destZone)
        {
            return ConvertFromEastern(day, time, FindTimeZone("America/New_York", "Eastern Standard Time"), destZone);
        }

        public static (DateOnly Day, TimeOnly Time, DateTime Utc) ConvertFromEastern(DateOnly day, TimeOnly time, TimeZoneInfo eastern, TimeZoneInfo destZone)
        {
            var etDt = new DateTime(day.Year, day.Month, day.Day, time.Hour, time.Minute, 0, DateTimeKind.Unspecified);
            var utc = TimeZoneInfo.ConvertTimeToUtc(etDt, eastern);
            var destDt = TimeZoneInfo.ConvertTimeFromUtc(utc, destZone);
            return (DateOnly.FromDateTime(destDt), TimeOnly.FromDateTime(destDt), utc);
        }

        public static TimeZoneInfo ResolveDisplayZone(string? tz, string? tzIana)
        {
            var key = (tz ?? "ET").Trim();
            if (key.Equals("local", StringComparison.OrdinalIgnoreCase))
            {
                if (!string.IsNullOrWhiteSpace(tzIana))
                {
                    return FindTimeZone(tzIana, tzIana);
                }
                return FindTimeZone("America/New_York", "Eastern Standard Time");
            }

            return key.ToUpperInvariant() switch
            {
                "CT" => FindTimeZone("America/Chicago", "Central Standard Time"),
                "MT" => FindTimeZone("America/Denver", "Mountain Standard Time"),
                "PT" => FindTimeZone("America/Los_Angeles", "Pacific Standard Time"),
                "UTC" => TimeZoneInfo.Utc,
                _ => FindTimeZone("America/New_York", "Eastern Standard Time")
            };
        }

        public static TimeZoneInfo FindTimeZone(string ianaId, string windowsId)
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(ianaId);
            }
            catch (TimeZoneNotFoundException)
            {
                try
                {
                    return TimeZoneInfo.FindSystemTimeZoneById(windowsId);
                }
                catch (TimeZoneNotFoundException)
                {
                    return TimeZoneInfo.Utc;
                }
            }
            catch (InvalidTimeZoneException)
            {
                return TimeZoneInfo.Utc;
            }
        }

        public static string GetTzSuffix(string? tz, TimeZoneInfo zone, DateTime at)
        {
            var key = (tz ?? "ET").Trim().ToUpperInvariant();
            return key switch
            {
                "ET" => "ET",
                "CT" => "CT",
                "MT" => "MT",
                "PT" => "PT",
                "UTC" => "UTC",
                _ => AbbreviationFor(zone, at)
            };
        }

        public static string GetTimeZoneLabel(string? tz, TimeZoneInfo zone)
        {
            var key = (tz ?? "ET").Trim().ToUpperInvariant();
            return key switch
            {
                "ET" => "Eastern",
                "CT" => "Central",
                "MT" => "Mountain",
                "PT" => "Pacific",
                "UTC" => "UTC",
                "LOCAL" => string.IsNullOrEmpty(zone.Id) ? "local" : zone.Id.Replace('_', ' '),
                _ => zone.Id
            };
        }

        private static string AbbreviationFor(TimeZoneInfo zone, DateTime at)
        {
            if (zone.Id == "UTC" || zone.Equals(TimeZoneInfo.Utc)) return "UTC";
            var name = zone.IsDaylightSavingTime(at) ? zone.DaylightName : zone.StandardName;
            var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2 && parts.All(p => p.Length > 0 && char.IsLetter(p[0])))
            {
                return string.Concat(parts.Select(p => char.ToUpperInvariant(p[0])));
            }
            return name.Length <= 5 ? name : "local";
        }

        public static string FormatWatch(Event evt)
        {
            if (!string.IsNullOrEmpty(evt.Channel) && evt.Platform.HasValue) return $"{evt.Channel} ({evt.Platform})";
            if (!string.IsNullOrEmpty(evt.Channel)) return evt.Channel;
            if (evt.Platform.HasValue) return evt.Platform.Value.ToString();
            return "-";
        }

        public static string ChipClass(EventCategoryGroup? group)
        {
            return group switch
            {
                EventCategoryGroup.Esports => "event-chip-esports",
                EventCategoryGroup.Racing => "event-chip-racing",
                EventCategoryGroup.Sports => "event-chip-sports",
                EventCategoryGroup.Local => "event-chip-local",
                _ => "event-chip-other"
            };
        }

        private string BuildCsv()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Name,Date,End date,Time ({TzSuffix}),End time ({TzSuffix}),Status,Platform,Channel,Category,Description,Link,Watch link");
            foreach (var row in EventViews)
            {
                var evt = row.Event;
                var platformStr = evt.Platform?.ToString() ?? "";
                var channelStr = evt.Channel ?? "";
                var startTime = Event.FormatTime(row.DisplayTime, evt.TimeDisplay, TzSuffix);
                var endTime = row.DisplayEndTime.HasValue ? Event.FormatTime(row.DisplayEndTime, null, TzSuffix) : "";
                sb.AppendLine($"{EscapeCsv(evt.Name ?? "")},{row.DisplayDay:yyyy-MM-dd},{row.DisplayEndDay:yyyy-MM-dd},{EscapeCsv(startTime)},{EscapeCsv(endTime)},{row.Status},{platformStr},{EscapeCsv(channelStr)},{EscapeCsv(row.CategoryText)},{EscapeCsv(evt.Description ?? "")},{EscapeCsv(evt.Link ?? "")},{EscapeCsv(evt.WatchLink ?? "")}");
            }
            return sb.ToString();
        }

        private static string EscapeCsv(string value)
        {
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            return value;
        }

        public string GetExportQueryString(string? handler = null) => GetFilterQueryString(handler: handler);

        public string GetFilterQueryString(
            string? handler = null,
            string? view = null,
            string? range = null,
            int? year = null,
            int? month = null,
            string? tz = null)
        {
            var q = new List<string>();
            if (!string.IsNullOrEmpty(handler)) q.Add($"handler={handler}");

            var viewVal = view ?? View ?? "list";
            q.Add($"View={Uri.EscapeDataString(viewVal)}");

            var tzVal = tz ?? Tz ?? "ET";
            q.Add($"Tz={Uri.EscapeDataString(tzVal)}");
            if (tzVal.Equals("local", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(TzIana))
            {
                q.Add($"TzIana={Uri.EscapeDataString(TzIana)}");
            }

            var rangeVal = range ?? Range ?? "all";
            if (!string.IsNullOrEmpty(rangeVal) && !rangeVal.Equals("all", StringComparison.OrdinalIgnoreCase))
            {
                q.Add($"Range={Uri.EscapeDataString(rangeVal)}");
            }

            var yearVal = year ?? Year;
            var monthVal = month ?? Month;
            if (yearVal > 0 && monthVal > 0)
            {
                q.Add($"Year={yearVal}");
                q.Add($"Month={monthVal}");
            }

            if (!string.IsNullOrEmpty(SearchString)) q.Add($"SearchString={Uri.EscapeDataString(SearchString)}");
            if (ShowPastEvents) q.Add("ShowPastEvents=true");
            if (!string.IsNullOrEmpty(SortField)) q.Add($"SortField={Uri.EscapeDataString(SortField)}");
            foreach (var g in SelectedCategoryGroups ?? Enumerable.Empty<string>()) q.Add($"SelectedCategoryGroups={Uri.EscapeDataString(g)}");
            foreach (var c in SelectedCategories ?? Enumerable.Empty<string>()) q.Add($"SelectedCategories={Uri.EscapeDataString(c)}");
            foreach (var p in SelectedPlatforms ?? Enumerable.Empty<string>()) q.Add($"SelectedPlatforms={Uri.EscapeDataString(p)}");
            foreach (var g in OfferedCategoryGroups ?? Enumerable.Empty<string>()) q.Add($"OfferedCategoryGroups={Uri.EscapeDataString(g)}");
            foreach (var c in OfferedCategories ?? Enumerable.Empty<string>()) q.Add($"OfferedCategories={Uri.EscapeDataString(c)}");
            foreach (var p in OfferedPlatforms ?? Enumerable.Empty<string>()) q.Add($"OfferedPlatforms={Uri.EscapeDataString(p)}");
            return q.Any() ? "?" + string.Join("&", q) : "";
        }

        public DateOnly PreviousMonth => CalendarMonthStart.AddMonths(-1);
        public DateOnly NextMonth => CalendarMonthStart.AddMonths(1);

        public DateOnly GetRangeAnchor(string rangeKey)
        {
            return (rangeKey ?? "all").Trim().ToLowerInvariant() switch
            {
                "weekend" => GetWeekendWindow(TodayInZone).Start,
                "today" or "week" => TodayInZone,
                _ => TodayInZone
            };
        }

        public bool IsRange(string rangeKey) =>
            string.Equals(Range ?? "all", rangeKey, StringComparison.OrdinalIgnoreCase);

        public static string GetEnumDisplayName(Enum? enumValue)
        {
            if (enumValue == null) return "-";
            return enumValue.GetType()
                .GetMember(enumValue.ToString())
                .FirstOrDefault()
                ?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? enumValue.ToString();
        }

        /// <summary>Returns UTC ISO string for ET Day+SortTime. Null when not applicable.</summary>
        public static string? GetUtcIsoForEvent(Event evt)
        {
            if (!evt.SortTime.HasValue) return null;
            try
            {
                var eastern = FindTimeZone("America/New_York", "Eastern Standard Time");
                var dt = new DateTime(evt.Day.Year, evt.Day.Month, evt.Day.Day, evt.SortTime.Value.Hour, evt.SortTime.Value.Minute, 0, DateTimeKind.Unspecified);
                var utc = TimeZoneInfo.ConvertTimeToUtc(dt, eastern);
                return utc.ToString("yyyy-MM-ddTHH:mm:ssZ");
            }
            catch { return null; }
        }

        public enum EventTiming
        {
            Live,
            Upcoming,
            Ended
        }

        public class EventView
        {
            public required Event Event { get; set; }
            public DateOnly DisplayDay { get; set; }
            public DateOnly DisplayEndDay { get; set; }
            public TimeOnly? DisplayTime { get; set; }
            public TimeOnly? DisplayEndTime { get; set; }
            public string TimeText { get; set; } = string.Empty;
            public string ChipTimeText { get; set; } = string.Empty;
            public string DateText { get; set; } = string.Empty;
            public string CategoryText { get; set; } = string.Empty;
            public string WatchText { get; set; } = string.Empty;
            public string? UtcIso { get; set; }
            public string EndText { get; set; } = string.Empty;
            public EventTiming Status { get; set; }
            public bool IsLive => Status == EventTiming.Live;
            public bool IsUpcoming => Status == EventTiming.Upcoming;
            public string StatusClass => Status switch
            {
                EventTiming.Live => "event-status event-status-live",
                EventTiming.Upcoming => "event-status event-status-upcoming",
                _ => "event-status event-status-ended"
            };
        }

        public class CalendarCell
        {
            public DateOnly Date { get; set; }
            public bool IsCurrentMonth { get; set; }
            public bool IsToday { get; set; }
            public bool IsWeekend { get; set; }
            public bool IsInRange { get; set; } = true;
            public List<EventView> Events { get; set; } = new();
        }
    }
}
