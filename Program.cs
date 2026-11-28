using LifeManager.Components;
using LifeManager.Data;
using LifeManager.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents().AddInteractiveServerComponents();

builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=lifemanager.db"));

// Singletons are safe here: they only use IDbContextFactory (a fresh DbContext per call).
builder.Services.AddSingleton<HabitService>();
builder.Services.AddSingleton<ReminderService>();
builder.Services.AddSingleton<ReminderNotifier>();
builder.Services.AddHostedService<ReminderWorker>();

var app = builder.Build();

// Create the SQLite database on first run.
using (var scope = app.Services.CreateScope())
{
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();
    using var db = factory.CreateDbContext();
    db.Database.EnsureCreated();
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
