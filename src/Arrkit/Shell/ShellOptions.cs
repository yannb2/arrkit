namespace Arrkit.Shell;

/// <summary>Where the menu lives.</summary>
public enum ShellNav
{
    /// <summary>A sidebar on the left (the v1 layout).</summary>
    Sidebar,

    /// <summary>A bar across the top with the pages as pills.</summary>
    TopBar,
}

/// <summary>How the sidebar sits on the page.</summary>
public enum SidebarStyle
{
    /// <summary>Flush with the left edge, full height.</summary>
    Sidebar,

    /// <summary>A card floating over the background, with a gap around it.</summary>
    Floating,

    /// <summary>The page is a rounded card set into the sidebar's background.</summary>
    Inset,
}

/// <summary>What the sidebar does when you collapse it.</summary>
public enum SidebarCollapse
{
    /// <summary>Shrinks to a strip of icons (with tooltips).</summary>
    Icons,

    /// <summary>Shrinks to rounded icon pills.</summary>
    Pills,

    /// <summary>Always open.</summary>
    None,
}

/// <summary>The colour set.</summary>
public enum Look
{
    /// <summary>BlazorBlueprint's neutral greys with a blue accent.</summary>
    New,

    /// <summary>Close to the v1 apps: navy background, Bootstrap blue, tighter rows.</summary>
    Classic,
}

/// <summary>The shell's layout; an app sets its defaults in <c>AddArrkitShell</c>, and the demo app changes them live.</summary>
public sealed class ShellOptions
{
    public ShellNav Nav { get; set; } = ShellNav.Sidebar;
    public SidebarStyle Style { get; set; } = SidebarStyle.Sidebar;
    public SidebarCollapse Collapse { get; set; } = SidebarCollapse.Icons;
    public Look Look { get; set; } = Look.Classic;

    public ShellOptions Copy() => (ShellOptions)MemberwiseClone();
}

/// <summary>The shell's options for one browser tab (circuit); raises <see cref="Changed"/> when they change.</summary>
public sealed class ShellState(ShellOptions defaults)
{
    public ShellOptions Options { get; } = defaults.Copy();

    public event Action? Changed;

    public void Update(Action<ShellOptions> change)
    {
        change(Options);
        Changed?.Invoke();
    }
}
