namespace Arrkit.Demo.Data;

/// <summary>Made-up data for the demo pages. Nothing here touches a real library.</summary>
public static class Sample
{
    public sealed record Download(string Name, string Where, bool Folder, string Verdict, string Client, string Arr, int? SeededHours, double SizeGb, DateTime Changed, string Leaves);

    public sealed record LibraryFile(int Id, string Title, int Year, string Kind, string Category, string Resolution, string Codec, string Hdr, string Audio, string Languages, double SizeGb, DateTime Added);

    public sealed record Track(int Index, string Type, string Codec, string Language, string Name, string Details, bool Default, bool Forced);

    public sealed record Job(string Title, string Kind, string Step, int StepNumber, int StepCount, double Progress, string Eta);

    public sealed record HistoryEntry(string Title, string Description, DateTime When, string Status);

    private static readonly DateTime Now = new(2026, 11, 29, 9, 30, 0);

    public static readonly IReadOnlyList<Download> Downloads =
    [
        new("Movie.B.2023.1080p.WEB-DL-GRP", "Torrents / radarr", true, "Seeding done", "Stopped", "Radarr", 72, 9, Now.AddDays(-4), "now"),
        new("ubuntu-26.04-desktop-amd64.iso", "Torrents · disc", false, "Seeding done", "Stopped", "", 72, 6, Now.AddDays(-9), "never"),
        new("Concert.2022.UHD.BluRay.ISO-GRP", "Torrents / manual · 1 archive", true, "Active", "Seeding", "", 60, 50, Now.AddDays(-3), "never"),
        new("Movie.A.2024.2160p.UHD.BluRay.REMUX-GRP", "Torrents / radarr", true, "Active", "Seeding", "Radarr", 52, 61, Now.AddDays(-2), "in 20 hours"),
        new(".recycle", "Downloads", true, "Protected", "", "", null, 2, Now.AddDays(-20), ""),
        new("Concert (2015)", "Discs · disc", true, "Manual", "", "", null, 0.08, Now.AddHours(-3), "never"),
        new("Film (2021).mkv", "Import", false, "Manual", "", "", null, 0.02, Now.AddHours(-3), "never"),
        new("film.iso", "Downloads · disc", false, "Manual", "", "", null, 45, Now.AddDays(-5), "never"),
        new("Job.D.2025.1080p", "Usenet, incomplete", true, "Active", "In the queue", "", null, 1, Now.AddHours(-5), ""),
        new("Home.Video.2019.mkv", "Import", false, "Manual", "", "", null, 7, Now.AddDays(-15), "never"),
        new("Show.S02.1080p.WEB-DL-GRP", "Usenet / sonarr", true, "Imported", "Done", "Sonarr", null, 24.6, Now.AddDays(-1), "in 2 days"),
    ];

    private static readonly string[] Words = ["Silent", "River", "Northern", "Glass", "Last", "Paper", "Iron", "Winter", "Hidden", "Golden", "Long", "Night", "Distant", "Broken", "Summer", "Harbour", "Shadow", "City", "Garden", "Signal"];
    private static readonly string[] Nouns = ["Line", "Road", "House", "Light", "Station", "Coast", "Letter", "Bridge", "Song", "Season", "Machine", "Forest", "Promise", "Island", "Hour"];
    private static readonly (string Res, string Codec, string Hdr, string Audio, double Size)[] Formats =
    [
        ("2160p", "HEVC", "DV HDR10", "TrueHD Atmos 7.1", 62),
        ("2160p", "HEVC", "HDR10", "DTS-HD MA 5.1", 48),
        ("2160p", "HEVC", "DV HDR10Plus", "TrueHD Atmos 7.1", 71),
        ("1080p", "AVC", "SDR", "DTS-HD MA 5.1", 28),
        ("1080p", "AVC", "SDR", "E-AC-3 5.1", 6),
        ("1080p", "HEVC", "SDR", "E-AC-3 Atmos 5.1", 4),
        ("720p", "AVC", "SDR", "AC-3 5.1", 2.2),
        ("480p", "MPEG-2", "SDR", "AC-3 2.0", 5.5),
    ];
    private static readonly string[] Categories = ["live-action", "live-action", "live-action", "animated", "anime"];
    private static readonly string[] Languages = ["English", "English, French", "French, English", "Japanese, English", "English, French, Spanish"];

    /// <summary>5,000 films and episodes, the same every run.</summary>
    public static readonly IReadOnlyList<LibraryFile> Library = MakeLibrary(5000);

    private static List<LibraryFile> MakeLibrary(int count)
    {
        var random = new Random(42);
        List<LibraryFile> files = [with(capacity: count)];
        for (var i = 1; i <= count; i++)
        {
            var title = $"The {Words[random.Next(Words.Length)]} {Nouns[random.Next(Nouns.Length)]}";
            var episode = random.Next(3) == 0;
            if (episode)
            {
                title += $" S{random.Next(1, 6):00}E{random.Next(1, 13):00}";
            }

            var format = Formats[random.Next(Formats.Length)];
            files.Add(new LibraryFile(
                i, title, random.Next(1962, 2027), episode ? "Episode" : "Film", Categories[random.Next(Categories.Length)],
                format.Res, format.Codec, format.Hdr, format.Audio, Languages[random.Next(Languages.Length)],
                Math.Round(format.Size * (episode ? 0.12 : 1) * (0.7 + random.NextDouble() * 0.6), 2),
                Now.AddMinutes(-random.Next(0, 60 * 24 * 900))));
        }

        return files;
    }

    public static readonly IReadOnlyList<Track> Tracks =
    [
        new(0, "Video", "HEVC", "", "2160p - HEVC - Dolby Vision Profile 7 FEL HDR10", "3840×2160 · 23.976 fps · 58.2 Mb/s", true, false),
        new(1, "Audio", "TrueHD", "English", "English - TrueHD Atmos 7.1", "48 kHz · 24-bit · 4.6 Mb/s", true, false),
        new(2, "Audio", "AC-3", "English", "English - AC-3 5.1", "640 kb/s (compatibility core)", false, false),
        new(3, "Audio", "DTS-HD MA", "French", "French - DTS-HD MA 5.1 (Dub)", "48 kHz · 24-bit · 3.1 Mb/s", false, false),
        new(4, "Audio", "AC-3", "English", "English - AC-3 2.0 (Commentary with the director)", "192 kb/s", false, false),
        new(5, "Subtitles", "PGS", "English", "English (Forced) - PGS", "28 captions", false, true),
        new(6, "Subtitles", "SRT", "English", "English - SRT", "1,412 captions", false, false),
        new(7, "Subtitles", "PGS", "English", "English (SDH) - PGS", "1,598 captions", false, false),
        new(8, "Subtitles", "SRT", "French", "French - SRT", "1,377 captions", false, false),
    ];

    public static readonly IReadOnlyList<Job> Jobs =
    [
        new("The Northern Line (2019)", "Rip", "Remuxing the main title", 3, 5, 64, "12 min"),
        new("Concert (2015)", "Remux", "Converting subtitles (OCR)", 2, 4, 31, "25 min"),
        new("Show S02 disc 3", "Rip", "Waiting for the drive", 1, 5, 0, ""),
        new("The Glass Harbour (2021)", "Remux", "Done", 4, 4, 100, ""),
    ];

    public static readonly IReadOnlyList<HistoryEntry> History =
    [
        new("Ripped The Glass Harbour (2021)", "Main title, 3 audio, 6 subtitles, 61.2 GB", Now.AddMinutes(-42), "done"),
        new("Converted PGS to SRT", "English and French, 2 tracks, 1 needed a manual check", Now.AddHours(-2), "done"),
        new("Moved to /movies/live-action", "Radarr told, Jellyfin scan started", Now.AddHours(-2).AddMinutes(-5), "done"),
        new("Rip failed: Silent Coast disc 2", "Read error at 41%, the disc is scratched", Now.AddHours(-6), "failed"),
        new("Downloaded Show S02 1080p", "Imported by Sonarr", Now.AddDays(-1), "done"),
    ];

    public static string Ago(DateTime when)
    {
        var span = Now - when;
        return span.TotalMinutes < 60 ? $"{(int)span.TotalMinutes} min ago"
            : span.TotalHours < 24 ? Plural((int)span.TotalHours, "hour") + " ago"
            : Plural((int)span.TotalDays, "day") + " ago";
    }

    private static string Plural(int n, string word) => n == 1 ? $"1 {word}" : $"{n} {word}s";

    public static string Size(double gb) => gb >= 1 ? $"{gb:0.00} GB" : $"{gb * 1024:0.0} MB";
}
