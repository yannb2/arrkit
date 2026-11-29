using System.Text.RegularExpressions;

namespace Arrkit.Library;

/// <summary>
/// The disc country codes the apps use: Ripparr's Country box, the DISC_COUNTRY tag and the rename-only country custom
/// formats in Radarr and Sonarr (homelab create_rename_cfs.py), which put [GBR] in a file name. ISO 3166 three letters.
/// </summary>
public static partial class Countries
{
    /// <summary>Every code, in the order of the Country box and the custom formats.</summary>
    public static readonly IReadOnlyList<string> Codes =
        ["USA", "GBR", "DEU", "FRA", "ITA", "ESP", "NLD", "SWE", "NOR", "DNK", "FIN", "POL", "CZE", "AUS", "CAN", "JPN", "KOR", "HKG", "TWN", "CHN"];

    // Other spellings of a code that release names use.
    private static readonly Dictionary<string, string> Aliases = new(StringComparer.OrdinalIgnoreCase) { ["UK"] = "GBR", ["GER"] = "DEU" };

    /// <summary>
    /// The code for a typed or tagged value: "gbr" and "UK" give GBR, "GER" gives DEU. Null when it is empty or not a
    /// code the custom formats know.
    /// </summary>
    public static string? Normalize(string? value)
    {
        var text = value?.Trim() ?? "";
        if (Aliases.TryGetValue(text, out var real))
        {
            return real;
        }

        return Codes.FirstOrDefault(c => c.Equals(text, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Each code a release or file name holds, as the custom formats read it: a whole word in upper case (so "Can" or
    /// "ita" in a title is not one), GER read as DEU. In the order found, each once.
    /// </summary>
    public static List<string> InName(string name)
    {
        return WordRegex().Matches(name).Select(m => m.Value == "GER" ? "DEU" : m.Value).Distinct().ToList();
    }

    /// <summary>A code as the custom formats read it in a name: a whole word in upper case, GER for DEU.</summary>
    [GeneratedRegex("(?<![A-Za-z0-9])(USA|GBR|DEU|GER|FRA|ITA|ESP|NLD|SWE|NOR|DNK|FIN|POL|CZE|AUS|CAN|JPN|KOR|HKG|TWN|CHN)(?![A-Za-z0-9])")]
    public static partial Regex WordRegex();
}
