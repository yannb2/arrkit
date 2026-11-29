using Arrkit.Library;

namespace Arrkit.Tests;

[TestClass]
public sealed class CountriesTests
{
    [TestMethod]
    [DataRow("GBR", "GBR")]
    [DataRow(" gbr ", "GBR")]
    [DataRow("UK", "GBR")]
    [DataRow("GER", "DEU")]
    [DataRow("deu", "DEU")]
    [DataRow("", null)]
    [DataRow(null, null)]
    [DataRow("Great Britain", null)]
    [DataRow("BEL", null)]
    public void Normalize(string? value, string? expected)
    {
        Assert.AreEqual(expected, Countries.Normalize(value));
    }

    [TestMethod]
    public void InNameReadsUpperCaseWholeWords()
    {
        CollectionAssert.AreEqual(new[] { "GBR" }, Countries.InName("Heat (1995) [2160p][HEVC][BD Remux][GBR]-YBRIP"));
        CollectionAssert.AreEqual(new[] { "DEU" }, Countries.InName("Heat.1995.GER.2160p.UHD.BluRay-GRP"));
        CollectionAssert.AreEqual(new[] { "GBR", "DEU" }, Countries.InName("Heat.1995.GBR.DEU.GBR.2160p"));
        Assert.AreEqual(0, Countries.InName("Yes We Can (2020) Italian Job USAF").Count);
    }
}
