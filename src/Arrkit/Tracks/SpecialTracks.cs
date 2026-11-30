using System.Text.RegularExpressions;

namespace Arrkit.Tracks;

/// <summary>
/// One kind of special track: what the name writes (<see cref="Label"/>) and the words
/// that mean it in a release's names (<see cref="Words"/>, the label included).
/// </summary>
public sealed record SpecialTrackKind(string Label, IReadOnlyList<string> Words)
{
    /// <summary>The words as <see cref="SpecialTracks.Find"/> compares them, worked out once.</summary>
    internal IReadOnlyList<string> Keys { get; } = Words.Select(SpecialTracks.Key).Where(k => k.Length > 0).ToList();
}

/// <summary>
/// Tracks MKV has no flag for: an isolated score or a music-and-effects mix in audio, a
/// sing-along, trivia or pop-up track in subtitles. Their name is the only place that says
/// what they are, so a remux keeps the word and the checks leave them alone. The list is
/// text the user can edit, one kind per line: the label first, then other words for it,
/// separated by commas. Lines starting with # are notes.
/// </summary>
public static class SpecialTracks
{
    public const string DefaultText =
        """
        # One kind per line: what the name writes first, then other words for it.
        # "Score" alone is left out: a commentary "on the score" is no isolated score.
        Isolated Score, Isolated Music, Score Only, Music Only, Score Track
        Instrumental
        Music & Effects, Music and Effects, M&E
        Sing-Along, Singalong, Sing Along
        Karaoke
        Lyrics, Song Lyrics
        Trivia, Trivia Track, Fact Track
        Pop-Up, Pop Up, Popup
        """;

    public static IReadOnlyList<SpecialTrackKind> Defaults { get; } = Parse(DefaultText);

    /// <summary>Reads the settings text. Blank lines and # notes are skipped, repeated words kept once.</summary>
    public static IReadOnlyList<SpecialTrackKind> Parse(string? text)
    {
        var kinds = new List<SpecialTrackKind>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var raw in (text ?? "").Split('\n'))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            var words = line.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(w => Key(w).Length > 0 && seen.Add(Key(w)))
                .ToList();
            if (words.Count > 0)
            {
                kinds.Add(new SpecialTrackKind(words[0], words));
            }
        }

        return kinds;
    }

    /// <summary>
    /// The kind a track name says the track is, or null. Words match whole, ignoring case,
    /// dashes and spacing ("SING ALONG" and "Sing-along" are the same word). When several match,
    /// the longest word wins, then the kind listed first.
    /// </summary>
    public static SpecialTrackKind? Find(string? name, IReadOnlyList<SpecialTrackKind>? kinds = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return null;
        }

        var text = " " + Key(name) + " ";
        return (kinds ?? Defaults)
            .SelectMany(k => k.Keys.Select(w => (Kind: k, Word: w)))
            .Where(x => text.Contains(" " + x.Word + " ", StringComparison.Ordinal))
            .OrderByDescending(x => x.Word.Length)
            .Select(x => x.Kind)
            .FirstOrDefault();
    }

    // Lower case, "&" kept, every other non-letter a space, so words compare whole.
    internal static string Key(string text)
    {
        var spaced = Regex.Replace(text.ToLowerInvariant(), @"[^\p{L}\p{N}&]+", " ");
        spaced = Regex.Replace(spaced, @"\s*&\s*", " & ");
        return Regex.Replace(spaced, @"\s+", " ").Trim();
    }
}
