using Microsoft.AspNetCore.Components.Routing;

namespace Arrkit.Shell;

/// <summary>A page in the app's menu.</summary>
public sealed record MenuLink(string Text, string Href, string Icon)
{
    public NavLinkMatch Match { get; init; } = NavLinkMatch.Prefix;

    /// <summary>Optional count shown as a badge (e.g. items to review); null or 0 hides it.</summary>
    public Func<int?>? Count { get; init; }
}

/// <summary>Starts a new group of links, with an optional label ("Library", "App").</summary>
public sealed record MenuHeading(string? Text);

/// <summary>One line of the menu: a link or a group heading (a C# 15 union).</summary>
public union MenuEntry(MenuLink, MenuHeading);

/// <summary>The menu as the shell draws it: groups of links.</summary>
public sealed record MenuGroup(string? Label, IReadOnlyList<MenuLink> Links);

public static class Menu
{
    /// <summary>Groups the entries under their headings; links before the first heading form an unlabelled group.</summary>
    public static IReadOnlyList<MenuGroup> Groups(IEnumerable<MenuEntry> entries)
    {
        List<MenuGroup> groups = [];
        string? label = null;
        List<MenuLink> links = [];
        foreach (var entry in entries)
        {
            switch (entry)
            {
                case MenuLink link:
                    links.Add(link);
                    break;
                case MenuHeading heading:
                    if (links.Count > 0 || label is not null)
                    {
                        groups.Add(new MenuGroup(label, links));
                    }

                    label = heading.Text;
                    links = [];
                    break;
            }
        }

        if (links.Count > 0 || label is not null)
        {
            groups.Add(new MenuGroup(label, links));
        }

        return groups;
    }

    /// <summary>The link the current address belongs to (the longest matching href wins).</summary>
    public static MenuLink? Current(IEnumerable<MenuEntry> entries, string relativePath)
    {
        var path = "/" + relativePath.Split('?', '#')[0].Trim('/');
        MenuLink? best = null;
        foreach (var entry in entries)
        {
            if (entry is not MenuLink link)
            {
                continue;
            }

            var href = "/" + link.Href.Trim('/');
            var matches = link.Match == NavLinkMatch.All || href == "/"
                ? path == href
                : path == href || path.StartsWith(href + "/", StringComparison.OrdinalIgnoreCase);
            if (matches && (best is null || href.Length > best.Href.Trim('/').Length + 1))
            {
                best = link;
            }
        }

        return best;
    }
}
