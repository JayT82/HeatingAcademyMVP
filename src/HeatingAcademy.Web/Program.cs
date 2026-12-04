using System.Text.Json;
using HeatingAcademy.Web.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
var app = builder.Build();
var path = Path.Combine(app.Environment.ContentRootPath, "Data", "curriculum.json");
var curriculum = JsonSerializer.Deserialize<Curriculum>(File.ReadAllText(path), new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapGet("/api/curriculum", () => Results.Ok(curriculum));
app.MapGet("/api/modules/{id}", (string id) => curriculum.Levels.SelectMany(x => x.Modules).FirstOrDefault(x => x.Id == id) is { } module ? Results.Ok(module) : Results.NotFound());
app.MapGet("/api/calculators/qv", (double power, double deltaT) => deltaT > 0 ? Results.Ok(new { formula = "qv = (0.86 × P) / ΔT", value = Math.Round(0.86 * power / deltaT, 3), unit = "l/h" }) : Results.BadRequest(new { message = "ΔT moet groter zijn dan 0." }));
app.MapGet("/api/calculators/kv", (double flow, double deltaP) => deltaP > 0 ? Results.Ok(new { formula = "Kv = qv / √Δp", value = Math.Round(flow / Math.Sqrt(deltaP), 3), unit = "m³/h" }) : Results.BadRequest(new { message = "Δp moet groter zijn dan 0." }));
app.Run();
