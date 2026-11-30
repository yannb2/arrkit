using Arrkit.Tracks;

namespace Arrkit.Tests;

[TestClass]
public class SpecialTracksTests
{
    [TestMethod]
    [DataRow("English - AC-3 2.0 (Isolated Score)", "Isolated Score")]
    [DataRow("Isolated score track", "Isolated Score")]
    [DataRow("Score Only - DTS-HD MA 5.1", "Isolated Score")]
    [DataRow("Score Track", "Isolated Score")]
    [DataRow("Music & Effects", "Music & Effects")]
    [DataRow("M&E 5.1", "Music & Effects")]
    [DataRow("English (SING ALONG)", "Sing-Along")]
    [DataRow("Singalong - PGS", "Sing-Along")]
    [DataRow("English [Trivia]", "Trivia")]
    [DataRow("Pop-up Trivia", "Trivia")]
    [DataRow("Pop up video", "Pop-Up")]
    public void Find_KnownWords(string name, string label)
    {
        Assert.AreEqual(label, SpecialTracks.Find(name)?.Label);
    }

    [TestMethod]
    [DataRow("English - TrueHD Atmos 7.1")]
    [DataRow("English (Commentary)")]
    [DataRow("Scores of people")]
    [DataRow("Commentary by the composer on the score")]
    [DataRow("Underscore")]
    [DataRow("")]
    [DataRow(null)]
    public void Find_OrdinaryNames(string? name)
    {
        Assert.IsNull(SpecialTracks.Find(name));
    }

    [TestMethod]
    public void Parse_UserList()
    {
        var kinds = SpecialTracks.Parse("# mine\n\nBonus View, PiP\n  Trivia , Trivia, Facts \nPiP\n");

        Assert.AreEqual(2, kinds.Count);
        Assert.AreEqual("Bonus View", SpecialTracks.Find("English - PiP", kinds)?.Label);
        CollectionAssert.AreEqual(new[] { "Trivia", "Facts" }, kinds[1].Words.ToArray());
        Assert.IsNull(SpecialTracks.Find("Isolated Score", kinds), "only the user's list counts");
    }

    [TestMethod]
    public void Defaults_FromText()
    {
        Assert.AreEqual(8, SpecialTracks.Defaults.Count);
        Assert.AreEqual("Isolated Score", SpecialTracks.Defaults[0].Label);
    }
}
