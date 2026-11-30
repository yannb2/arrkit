namespace Arrkit.Subtitles;

/// <summary>
/// Why one caption counts for a track check: SDH text, commentary words, or region words.
/// <see cref="Kind"/> is "sdh", "commentary" or the region ("CA", "FR", "US", "GB");
/// <see cref="Label"/> is what a page shows ("SDH", "Québec: courriel").
/// </summary>
public sealed record CaptionMark(string Kind, string Label);

/// <summary>
/// What the SDH, commentary and region checks see in each caption, so a page that lists every
/// caption of a track can mark the lines behind a guess and filter on them. Same rules as
/// <see cref="SubtitleClassifier"/> and <see cref="SubtitleRegion"/>, one caption at a time.
/// </summary>
public static class CaptionMarks
{
    /// <param name="text">The caption's text (OCR text for a picture track).</param>
    /// <param name="languageCode">The track's language as the file has it (fre, fr-CA, eng...): region words only for French and English.</param>
    public static IReadOnlyList<CaptionMark> Of(string text, string? languageCode)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return [];
        }

        var marks = new List<CaptionMark>();
        if (SdhCleaner.HasSdh(text))
        {
            marks.Add(new CaptionMark("sdh", "SDH"));
        }

        if (SubtitleClassifier.TalksAboutMaking(text))
        {
            marks.Add(new CaptionMark("commentary", "Commentary words"));
        }

        switch (SubtitleRegion.BaseLanguage(languageCode))
        {
            case "fr":
            {
                var french = FrenchRegion.Guess([text]);
                Add(marks, "CA", "Québec", french.Quebec);
                Add(marks, "FR", "France", french.France);
                break;
            }
            case "en":
            {
                var english = EnglishRegion.Guess([text]);
                Add(marks, "US", "US", english.Us);
                Add(marks, "GB", "British", english.Gb);
                break;
            }
        }

        return marks;
    }

    private static void Add(List<CaptionMark> marks, string kind, string side, IReadOnlyList<string> words)
    {
        if (words.Count > 0)
        {
            marks.Add(new CaptionMark(kind, $"{side}: {string.Join(", ", words)}"));
        }
    }
}
