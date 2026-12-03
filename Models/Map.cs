using System.ComponentModel.DataAnnotations;

namespace ASP_site.Models
{
    public enum MapType
    {
        Defuse,
        Assassination,
        HostageRescue,
        CaptureTheFlag,
        AttackVsDefend,
        OneFlag,
        ReverseCtf,
        ControlPoint,
        Fun,
        Uncategorized
    }

    public class MapGameInfo
    {
        public string? GameID { get; set; }
        public string? FileName { get; set; }
        public string? Author { get; set; } = "";
        public string? Description { get; set; } = "";
        public List<int> SuggestedTeamSizes { get; set; } = new List<int>();
    }

    public class Map
    {
        [Key]
        public required string MapID { get; set; }
        public bool IsCompetitive { get; set; } = false;
        public MapType? Type { get; set; }
        public string? Description { get; set; } = "";
        public List<MapGameInfo> GameInfo { get; set; } = new List<MapGameInfo>();

        public static List<Link> GetLinks(Map map, List<Link> allLinks)
        {
            return allLinks.Where(l => l.MapID == map.MapID).ToList();
        }
    }
}