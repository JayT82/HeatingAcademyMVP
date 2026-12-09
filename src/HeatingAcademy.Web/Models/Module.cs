namespace HeatingAcademy.Web.Models;

public sealed class Curriculum { public List<Level> Levels { get; set; } = []; public Gamification Gamification { get; set; } = new(); }
public sealed class Level { public int Number { get; set; } public string Name { get; set; } = ""; public List<Module> Modules { get; set; } = []; }
public sealed class Module { public string Id { get; set; } = ""; public int Number { get; set; } public string Name { get; set; } = ""; public string Summary { get; set; } = ""; public List<string> Learn { get; set; } = []; public List<string> Features { get; set; } = []; public int Xp { get; set; } = 50; public List<ContentBlock> Content { get; set; } = []; public Quiz? Quiz { get; set; } }

// Een les bestaat uit een rij content-blokken van verschillend type.
// Type bepaalt welke velden gebruikt worden: "text", "list", "table", "formula", "example",
// "click-reveal" (klik een item aan om de uitleg te tonen) en "slider" (schuifje met drempelwaarde,
// toont BelowText of AboveText) of "select-slider" (schuifje dat door Options stapt).
public sealed class ContentBlock
{
    public string Type { get; set; } = "text";
    public string? Title { get; set; }
    public string? Text { get; set; }
    public List<string> Items { get; set; } = [];
    public List<string> Headers { get; set; } = [];
    public List<List<string>> Rows { get; set; } = [];
    public string? Formula { get; set; }
    public List<FormulaVar> Vars { get; set; } = [];
    public string? Result { get; set; }
    public List<ContentEntry> Entries { get; set; } = [];
    public double Min { get; set; }
    public double Max { get; set; }
    public double Step { get; set; } = 1;
    public double Default { get; set; }
    public string? Unit { get; set; }
    public double Threshold { get; set; }
    public string? BelowText { get; set; }
    public string? AboveText { get; set; }
    public List<ContentEntry> Options { get; set; } = [];
    // "case-simulator": CaseId verwijst naar een rekenmodel + schuifjes die in app.js zijn gedefinieerd.
    public string? CaseId { get; set; }
}

public sealed class FormulaVar { public string Symbol { get; set; } = ""; public string Desc { get; set; } = ""; public string Unit { get; set; } = ""; }
public sealed class ContentEntry { public string Label { get; set; } = ""; public string Detail { get; set; } = ""; }

public sealed class Quiz { public string Question { get; set; } = ""; public List<QuizAnswer> Answers { get; set; } = []; public string FeedbackCorrect { get; set; } = ""; public string FeedbackWrong { get; set; } = ""; }
public sealed class QuizAnswer { public string Text { get; set; } = ""; public bool Correct { get; set; } }

public sealed class Gamification { public List<Badge> Badges { get; set; } = []; public List<Rank> Ranks { get; set; } = []; }
public sealed record Badge(string Name, string Icon, string Description);
public sealed record Rank(int Level, string Name);
