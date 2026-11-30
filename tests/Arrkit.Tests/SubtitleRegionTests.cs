using Arrkit.Subtitles;

namespace Arrkit.Tests;

[TestClass]
public class SubtitleRegionTests
{
    private static List<OcrCaption> Read(params string[] texts) =>
        texts.Select((t, i) => new OcrCaption(i + 1, TimeSpan.FromSeconds(i * 5), TimeSpan.FromSeconds(i * 5 + 3), false, t, t)).ToList();

    private static readonly string[] Plain =
    [
        "Where are you going?", "Home, to my family.", "I told you already.", "Give me the keys.", "Not tonight.",
        "We should leave now."
    ];

    [TestMethod]
    public void English_BritishSpelling()
    {
        var guess = SubtitleRegion.Guess("eng", [..Plain, "What's your favourite colour?", "Ask your mum."]);
        Assert.IsNotNull(guess);
        Assert.AreEqual("GB", guess.Region);
        Assert.AreEqual("British spelling", guess.Label);
        CollectionAssert.AreEquivalent(new[] { "colour", "favourite", "mum" }, guess.Evidence.ToArray());
    }

    [TestMethod]
    public void English_AmericanSpelling()
    {
        var guess = SubtitleRegion.Guess("en-US", [..Plain, "Meet me at the theater.", "My mom's gray car."]);
        Assert.AreEqual("US", guess?.Region);
    }

    [TestMethod]
    public void English_OneWordIsNotEnough()
    {
        Assert.IsNull(SubtitleRegion.Guess("eng", [..Plain, "Nice colour."]));
        Assert.IsNull(SubtitleRegion.Guess("eng", [..Plain, "My favourite colour.", "Your favorite color."]), "a tie is unclear");
    }

    [TestMethod]
    public void French_QuebecWords()
    {
        var guess = SubtitleRegion.Guess("fre", ["On se voit en fin de semaine.", "Envoie-moi un courriel."]);
        Assert.AreEqual("CA", guess?.Region);
        Assert.AreEqual("Québec French", guess?.Label);
        Assert.AreEqual("fin de semaine, courriel", guess?.Words);
    }

    [TestMethod]
    public void OtherLanguages_NoGuess()
    {
        Assert.IsNull(SubtitleRegion.Guess("ger", ["Meine Lieblingsfarbe.", "colour favourite mum"]));
        Assert.IsNull(SubtitleRegion.Guess(null, ["colour favourite mum"]));
    }

    [TestMethod]
    [DataRow("fre", "fr")]
    [DataRow("fra", "fr")]
    [DataRow("fr-CA", "fr")]
    [DataRow("eng", "en")]
    [DataRow("en-GB", "en")]
    [DataRow("ger", "ger")]
    public void BaseLanguage(string code, string expected) => Assert.AreEqual(expected, SubtitleRegion.BaseLanguage(code));

    [TestMethod]
    public void Classifier_FillsTheRegionWhenGivenTheLanguage()
    {
        var sample = Read([..Plain, "What's your favourite colour?", "Ask your mum.", "It's in the centre."]);
        var guess = SubtitleClassifier.Guess(sample, false, "eng");
        Assert.AreEqual("GB", guess.Region?.Region);
        Assert.IsNull(guess.French);

        var french = SubtitleClassifier.Guess(Read([..Plain, "On se voit en fin de semaine.", "Envoie un courriel.", "Le stationnement."]), false, "fre");
        Assert.AreEqual("CA", french.Region?.Region);
        Assert.AreEqual("CA", french.French?.Region, "the French hint Ripparr reads stays filled");

        Assert.IsNull(SubtitleClassifier.Guess(sample, false).Region, "the old call leaves it out");
    }
}
