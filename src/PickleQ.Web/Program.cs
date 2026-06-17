using Microsoft.EntityFrameworkCore;
using PickleQ.Application;
using PickleQ.Application.Common.Interfaces;
using PickleQ.Infrastructure;
using PickleQ.Infrastructure.Persistence;
using PickleQ.Web;
using PickleQ.Web.Components;
using PickleQ.Web.Realtime;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// One notifier instance serves both the publisher port and the UI subscriptions.
builder.Services.AddSingleton<SessionNotifier>();
builder.Services.AddSingleton<ISessionEventPublisher>(sp => sp.GetRequiredService<SessionNotifier>());

var app = builder.Build();

// Create schema + seed demo data (InMemory by default; see appsettings for Postgres).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    await DevSeeder.SeedAsync(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
   .AddInteractiveServerRenderMode();

app.Run();
