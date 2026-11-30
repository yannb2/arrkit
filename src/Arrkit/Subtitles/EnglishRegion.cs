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
/// Everything the region check read on a French or English track, clear or not, so a page can say
/// it ran: the words found for each side and, for French, how ? and ! are spaced.
/// <see cref="Guess"/> is null when nothing points clearly one way.
/// </summary>
public sealed record RegionReading(RegionGuess? Guess, string Summary);

/// <summary>
/// One call for every language with a region check: French (Québec or France) and English (US or
/// British spelling). Null for other languages and when the words are unclear.
/// </summary>
public static class SubtitleRegion
{
    /// <summary>At least this many ? and ! after a word before their spacing counts.</summary>
    public const int PunctuationNeeded = 20;

    /// <summary>The share of them that has to be spaced one way.</summary>
    public const double PunctuationShare = 0.85;

    public static RegionGuess? Guess(string? languageCode, IEnumerable<string> captions) =>
        Read(languageCode, captions)?.Guess;

    /// <summary>
    /// What the check read, for French and English tracks; null for other languages. French goes
    /// by its words first; when they are unclear, by its punctuation: France typesets a space
    /// before ? and ! ("Quoi ?"), Québec usually does not ("Quoi?"). OCR can drop a narrow space,
    /// so the Québec side of that clue is the weaker one, and the evidence says so.
    /// </summary>
    public static RegionReading? Read(string? languageCode, IEnumerable<string> captions)
    {
        var texts = captions as IReadOnlyList<string> ?? captions.ToList();
        switch (BaseLanguage(languageCode))
        {
            case "fr":
            {
                var french = FrenchRegion.Guess(texts);
                var (spaced, tight) = FrenchRegion.Punctuation(texts);
                var marks = spaced + tight;
                var guess = french.Region switch
                {
                    "CA" => new RegionGuess("CA", "Québec French", french.Quebec),
                    "FR" => new RegionGuess("FR", "France French", french.France),
                    _ when marks >= PunctuationNeeded && spaced >= marks * PunctuationShare =>
                        new RegionGuess("FR", "France French", [$"a space before ? and ! ({spaced} of {marks})"]),
                    _ when marks >= PunctuationNeeded && tight >= marks * PunctuationShare =>
                        new RegionGuess("CA", "Québec French",
                            [$"no space before ? and ! ({tight} of {marks}; unless the OCR dropped them)"]),
                    _ => null
                };
                var summary = $"Québec words: {List(french.Quebec)}. France words: {List(french.France)}. " +
                              (marks == 0
                                  ? "No ? or ! to read the spacing from."
                                  : $"A space before ? and ! in {spaced} of {marks}" +
                                    (marks < PunctuationNeeded ? $" (too few to count, {PunctuationNeeded} needed)." : "."));
                return new RegionReading(guess, summary);
            }
            case "en":
            {
                var english = EnglishRegion.Guess(texts);
                var guess = english.Region switch
                {
                    "US" => new RegionGuess("US", "American spelling", english.Us),
                    "GB" => new RegionGuess("GB", "British spelling", english.Gb),
                    _ => null
                };
                return new RegionReading(guess,
                    $"American spelling: {List(english.Us)}. British spelling: {List(english.Gb)}.");
            }
            default:
                return null;
        }
    }

    private static string List(IReadOnlyList<string> words) => words.Count == 0 ? "none" : string.Join(", ", words);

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
