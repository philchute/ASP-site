using System.ComponentModel.DataAnnotations;

namespace ASP_site.Models
{
    public enum EventCategoryGroup { Esports, Racing, Sports, Local }
    public enum EventCategory
    {
        [Display(Name = "Apex Legends")] ApexLegends,
        [Display(Name = "Call of Duty")] CallOfDuty,
        [Display(Name = "Counter-Strike")] CounterStrike,
        [Display(Name = "Dota 2")] Dota2,
        [Display(Name = "Fighting Games")] FightingGames,
        Fortnite,
        [Display(Name = "League of Legends")] LeagueOfLegends,
        [Display(Name = "Overwatch 2")] Overwatch2,
        PUBG,
        [Display(Name = "Rainbow Six Siege")] RainbowSixSiege,
        [Display(Name = "Rocket League")] RocketLeague,
        Trackmania,
        Valorant,
        Chess,
        NASCAR,
        F1,
        IndyCar,
        Soccer,
        Olympics,
        Other
    }
    public enum WatchPlatform { BroadcastTV, CableTV, Free, Paid }

    public class Event
    {
        [Key]
        [Required]
        public int ID { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        [Required]
        public DateOnly Day { get; set; }
        /// <summary>Last day, inclusive, in Eastern. Null means the event ends on <see cref="Day"/>.</summary>
        public DateOnly? EndDay { get; set; }
        /// <summary>Time in Eastern, used for sorting. Null for TBD/unknown.</summary>
        public TimeOnly? SortTime { get; set; }
        /// <summary>End clock time in Eastern. Null with <see cref="EndDay"/> means each covered date is all day. Null with no <see cref="EndDay"/> means a point in time.</summary>
        public TimeOnly? EndTime { get; set; }
        /// <summary>Custom display (e.g. "TBD", "sunset"). When set, overrides helper formatting.</summary>
        public string? TimeDisplay { get; set; }
        public string? Link { get; set; }
        public WatchPlatform? Platform { get; set; }
        public string? Channel { get; set; }
        public EventCategoryGroup? CategoryGroup { get; set; }
        public EventCategory? Category { get; set; }

        /// <summary>Inclusive last day. Falls back to <see cref="Day"/> when <see cref="EndDay"/> is unset.</summary>
        public DateOnly EffectiveEndDay => EndDay ?? Day;

        /// <summary>No end day and no end time, so the event is never shown as live.</summary>
        public bool IsPointInTime => !EndDay.HasValue && !EndTime.HasValue;

        /// <summary>Formats SortTime as "7:00 PM ET" (or custom suffix). Use TimeDisplay when set for values like "TBD" or "sunset".</summary>
        public static string FormatTime(TimeOnly? sortTime, string? timeDisplay, string? suffix = "ET")
        {
            if (!string.IsNullOrEmpty(timeDisplay)) return timeDisplay;
            if (!sortTime.HasValue) return string.Empty;
            var formatted = sortTime.Value.ToString("h:mm tt");
            return string.IsNullOrEmpty(suffix) ? formatted : $"{formatted} {suffix}";
        }

        /// <summary>Formats a start/end clock as "2:00 PM – 4:00 PM ET". TimeDisplay replaces the range when set.</summary>
        public static string FormatTimeRange(TimeOnly? start, TimeOnly? end, string? timeDisplay, string? suffix = "ET")
        {
            if (!string.IsNullOrEmpty(timeDisplay)) return timeDisplay;
            if (!start.HasValue) return string.Empty;
            if (!end.HasValue || end.Value == start.Value) return FormatTime(start, null, suffix);
            var range = $"{start.Value:h:mm tt} – {end.Value:h:mm tt}";
            return string.IsNullOrEmpty(suffix) ? range : $"{range} {suffix}";
        }

        /// <summary>Single day as "Sunday, November 30, 2026", or a span as "Nov 24 – Dec 12, 2026".</summary>
        public static string FormatDateRange(DateOnly start, DateOnly end)
        {
            if (end < start) end = start;
            if (start == end) return start.ToString("dddd, MMMM d, yyyy");
            if (start.Year == end.Year) return $"{start:MMM d} – {end:MMM d, yyyy}";
            return $"{start:MMM d, yyyy} – {end:MMM d, yyyy}";
        }
    }
}
