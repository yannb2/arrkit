using Arrkit.Demo.Components;
using Arrkit.Shell;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddArrkitShell(shell => shell.Look = Look.Classic);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error", createScopeForErrors: true);
}

app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
