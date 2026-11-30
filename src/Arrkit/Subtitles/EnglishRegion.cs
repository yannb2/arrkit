namespace Arrkit.Subtitles;

/// <summary>
/// Guesses whether English subtitles were written for the US or for the UK from how they spell
/// ("color" / "colour", "center" / "centre") and a few words one side uses ("mom" / "mum",
/// "sidewalk" / "pavement"). A disc labels both "eng". Canadian subtitles mostly spell the British
/// way, so "GB" means British spelling, not certainly a UK track. A hint, never applied by itself.
/// </summary>
public static class EnglishRegion
{
    private static readonly string[] UsWords =
    [
        "color", "colors", "colored", "favorite", "favorites", "neighbor", "neighbors", "neighborhood",
        "honor", "honored", "humor", "behavior", "labor", "flavor", "center", "centers", "theater", "theaters",
        "gray", "mom", "moms", "apartment", "elevator", "sidewalk", "vacation", "traveled", "traveling",
        "canceled", "jewelry", "pajamas", "mustache", "defense", "offense", "realize", "realized", "organize",
        "organized", "apologize", "apologized"
    ];

    private static readonly string[] GbWords =
    [
        "colour", "colours", "coloured", "favourite", "favourites", "neighbour", "neighbours", "neighbourhood",
        "honour", "honoured", "humour", "behaviour", "labour", "flavour", "centre", "centres", "theatre", "theatres",
        "grey", "mum", "mums", "lorry", "pavement", "travelled", "travelling", "cancelled", "jewellery",
        "pyjamas", "moustache", "defence", "offence", "realise", "realised", "organise", "organised",
        "apologise", "apologised", "programme", "cheque", "arse", "bloody", "rubbish", "whilst", "amongst"
    ];

    /// <summary>At least this many different words of one side, and more than of the other.</summary>
    public const int Needed = 2;

    /// <summary>"US", "GB" or null when unclear, with the words found on each side.</summary>
    public static (string? Region, IReadOnlyList<string> Us, IReadOnlyList<string> Gb) Guess(IEnumerable<string> captions)
    {
        var text = " " + FrenchRegion.Plain(string.Join(" ", captions)) + " ";
        var us = UsWords.Where(w => text.Contains(" " + w + " ", StringComparison.Ordinal)).ToList();
        var gb = GbWords.Where(w => text.Contains(" " + w + " ", StringComparison.Ordinal)).ToList();
        var region = us.Count >= Needed && us.Count > gb.Count ? "US"
            : gb.Count >= Needed && gb.Count > us.Count ? "GB"
            : null;
        return (region, us, gb);
    }
}

/// <summary>What a subtitle track's words say about its region: "CA" with "Québec French" and the words.</summary>
public sealed record RegionGuess(string Region, string Label, IReadOnlyList<string> Evidence)
{
    /// <summary>"fin de semaine, courriel" for the page.</summary>
    public string Words => string.Join(", ", Evidence);
}

/// <summary>
/// One call for every language with a region check: French (Québec or France) and English (US or
/// British spelling). Null for other languages and when the words are unclear.
/// </summary>
public static class SubtitleRegion
{
    public static RegionGuess? Guess(string? languageCode, IEnumerable<string> captions)
    {
        switch (BaseLanguage(languageCode))
        {
            case "fr":
                var french = FrenchRegion.Guess(captions);
                return french.Region switch
                {
                    "CA" => new RegionGuess("CA", "Québec French", french.Quebec),
                    "FR" => new RegionGuess("FR", "France French", french.France),
                    _ => null
                };
            case "en":
                var english = EnglishRegion.Guess(captions);
                return english.Region switch
                {
                    "US" => new RegionGuess("US", "American spelling", english.Us),
                    "GB" => new RegionGuess("GB", "British spelling", english.Gb),
                    _ => null
                };
            default:
                return null;
        }
    }

    /// <summary>"fr" for fre, fra, fr and fr-CA; "en" for eng, en and en-US; the code otherwise.</summary>
    public static string BaseLanguage(string? code)
    {
        var lower = (code ?? "").Trim().ToLowerInvariant();
        var primary = lower.Split('-')[0];
        return primary switch
        {
            "fre" or "fra" or "frc" => "fr",
            "eng" => "en",
            _ => primary
        };
    }
}
