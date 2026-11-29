namespace Arrkit.Shell;

/// <summary>Who the app is: shown in the sidebar header and the browser tab.</summary>
/// <param name="Name">Display name, e.g. "Ripparr".</param>
/// <param name="Icon">Lucide icon name for the logo tile when there is no <see cref="LogoUrl"/>.</param>
/// <param name="Version">App version shown under the name.</param>
public sealed record AppInfo(string Name, string Icon, string Version)
{
    /// <summary>Optional logo image (e.g. "logo.svg" in the app's wwwroot), shown instead of the icon tile.</summary>
    public string? LogoUrl { get; init; }

    /// <summary>Tailwind classes for the icon tile.</summary>
    public string TileClass { get; init; } = "bg-teal-600 text-white";
}
