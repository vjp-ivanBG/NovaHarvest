using NovaHarvest.Web.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// Un único contador compartido durante la vida del servidor.
builder.Services.AddSingleton<SiteStats>();

var app = builder.Build();

app.UseRequestLocalization("es-ES");

app.MapStaticAssets();
app.MapRazorPages();

app.Run();
