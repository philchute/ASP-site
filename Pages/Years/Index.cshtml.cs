using ASP_site.Data;
using ASP_site.Models;

namespace ASP_site.Pages.Years
{
    public class IndexModel : SettingTimelineModel
    {
        public IndexModel(GameContext context) : base(context)
        {
            Heading = "Years";
            Calendar = SettingCalendar.Gregorian;
        }

        public Task OnGetAsync() => LoadAsync();
    }
}
