using GildedRoseKata;
using NUnit.Framework;
using NUnit.Framework.Internal.Commands;

namespace GildedRoseTests;

class AgedBrieMagicBoxTests
{
    [TestCase(0, 0, 3, 0)]
    [TestCase(1, 0, 3, 1)]
    [TestCase(2, 0, 3, 2)]
    [TestCase(3, 0, 3, 3)]
    public void AgedBrieIncreasesInQualityBy1PriorToAndAtSellIn(int givenDay, int givenQuality, int givenSellIn, int expectedQuality)
    {
        Item testItem = new Item() { Name = "Brie Cheese", Quality = givenQuality, SellIn = givenSellIn};

        IMagicBox agedBrieBox = new AgedBrieMagicBox(testItem);

        Assert.That(agedBrieBox.GetQuality(givenDay), Is.EqualTo(expectedQuality));
    }

    [TestCase(0, 0, 3, 0)]
    [TestCase(1, 0, 3, 1)]
    [TestCase(2, 0, 3, 2)]
    [TestCase(3, 0, 3, 3)]
    [TestCase(4, 0, 3, 5)]
    [TestCase(5, 0, 3, 7)]
    [TestCase(6, 0, 3, 9)]
    [TestCase(7, 0, 3, 11)]
    public void AgedBrieIncreasesInQualityBy2AfterSellIn(int givenDay, int givenQuality, int givenSellIn, int expectedQuality)
    {
        Item testItem = new Item() { Name = "Brie Cheese", Quality = givenQuality, SellIn = givenSellIn};

        IMagicBox agedBrieBox = new AgedBrieMagicBox(testItem);

        Assert.That(agedBrieBox.GetQuality(givenDay), Is.EqualTo(expectedQuality));
    }

    [Test]
    public void AgedBrieQualityNeverExceeds50()
    {
        Item testItem = new Item() { Name = "Brie Cheese", Quality = 1000, SellIn = 999};

        IMagicBox agedBrieBox = new AgedBrieMagicBox(testItem);

        Assert.That(agedBrieBox.GetQuality(1), Is.EqualTo(50));
    }

    [TestCase(0, 0, 2, 0, 2)]
    [TestCase(1, 0, 2, 1, 1)]
    [TestCase(2, 0, 2, 2, 0)]
    public void AgedBrieTransitionsFromDifferentQualityImprovementRates(int givenDay, int givenQuality, int givenSellIn, int expectedQuality, int expectedSellInForDay)
    {
        Item testItem = new Item() { Name = "Brie Cheese", Quality = givenQuality, SellIn = givenSellIn};

        IMagicBox agedBrieBox = new AgedBrieMagicBox(testItem);

        Assert.That(agedBrieBox.GetQuality(givenDay), Is.EqualTo(expectedQuality));
        Assert.That(agedBrieBox.GetSellInForDay(givenDay), Is.EqualTo(expectedSellInForDay));
    }
}