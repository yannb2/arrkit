using BlazorBlueprint.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Arrkit.Shell;

public static class ShellServices
{
    /// <summary>
    /// Registers the shared shell: BlazorBlueprint (toasts, dialogs, theme), the default layout and
    /// the colour set. Call once in Program.cs, then use <c>&lt;ArrkitHead /&gt;</c> in App.razor and
    /// <c>&lt;ArrkitShell&gt;</c> in MainLayout.razor.
    /// </summary>
    public static IServiceCollection AddArrkitShell(this IServiceCollection services, Action<ShellOptions>? configure = null)
    {
        var defaults = new ShellOptions();
        configure?.Invoke(defaults);
        services.AddSingleton(defaults);
        services.AddScoped<ShellState>();
        services.AddBlazorBlueprintComponents(configureTheme: theme =>
        {
            theme.DefaultBaseColor = BaseColor.Zinc;
            theme.DefaultPrimaryColor = PrimaryColor.Blue;
            theme.DetectSystemPreference = true;
        });
        return services;
    }
}
