namespace ASP_site.Models;
public class Developer {
  public required string DeveloperID { get; set; }
  public required string Name { get; set; }
  public int? Year { get; set; }
  public int? AcquiredYear { get; set; }
  public string? Description { get; set; }
  public string AcquiredByID { get; set; } = "";
  public List<Developer> Children { get; set; } = new List<Developer>();
  public List<Game> Games { get; set; } = new List<Game>();

  public static List<Developer> GetAncestry(Developer developer, IReadOnlyDictionary<string, Developer> allDevelopers) {
    var ancestry = new List<Developer>();
    var seen = new HashSet<string> { developer.DeveloperID };
    var currentId = developer.AcquiredByID;
    while (!string.IsNullOrEmpty(currentId) && allDevelopers.TryGetValue(currentId, out var parent) && seen.Add(parent.DeveloperID)) {
      ancestry.Add(parent);
      currentId = parent.AcquiredByID;
    }
    ancestry.Reverse();
    return ancestry;
  }
}
