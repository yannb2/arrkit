using Arrkit.Subtitles;

namespace Arrkit.Tests;

[TestClass]
public class CaptionMarksTests
{
    [TestMethod]
    public void PlainLine_HasNoMarks()
    {
        Assert.AreEqual(0, CaptionMarks.Of("Where are you going?", "eng").Count);
        Assert.AreEqual(0, CaptionMarks.Of("   ", "eng").Count);
    }

    [TestMethod]
    public void SdhLine()
    {
        var marks = CaptionMarks.Of("[door slams]", "eng");
        Assert.AreEqual("sdh", marks.Single().Kind);
    }

    [TestMethod]
    public void CommentaryLine()
    {
        var marks = CaptionMarks.Of("We shot this scene in one take.", "eng");
        Assert.IsTrue(marks.Any(m => m.Kind == "commentary"));
    }

    [TestMethod]
    public void FrenchRegionWords()
    {
        var quebec = CaptionMarks.Of("Envoie-moi un courriel en fin de semaine.", "fre");
        var mark = quebec.Single(m => m.Kind == "CA");
        Assert.AreEqual("Québec: fin de semaine, courriel", mark.Label);

        Assert.IsTrue(CaptionMarks.Of("On se voit ce week-end ?", "fr-FR").Any(m => m.Kind == "FR"));
    }

    [TestMethod]
    public void EnglishRegionWords_OnlyOnEnglishTracks()
    {
        Assert.AreEqual("British: colour", CaptionMarks.Of("What colour is it?", "eng").Single().Label);
        Assert.AreEqual(0, CaptionMarks.Of("What colour is it?", "ger").Count, "no region words for other languages");
    }
}
