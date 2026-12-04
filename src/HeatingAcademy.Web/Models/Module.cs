namespace HeatingAcademy.Web.Models;

public sealed class Curriculum { public List<Level> Levels { get; set; } = []; public Gamification Gamification { get; set; } = new(); }
public sealed class Level { public int Number { get; set; } public string Name { get; set; } = ""; public List<Module> Modules { get; set; } = []; }
public sealed class Module { public string Id { get; set; } = ""; public int Number { get; set; } public string Name { get; set; } = ""; public string Summary { get; set; } = ""; public List<string> Learn { get; set; } = []; public List<string> Features { get; set; } = []; public int Xp { get; set; } = 50; }
public sealed class Gamification { public List<Badge> Badges { get; set; } = []; public List<Rank> Ranks { get; set; } = []; }
public sealed record Badge(string Name, string Icon, string Description);
public sealed record Rank(int Level, string Name);
