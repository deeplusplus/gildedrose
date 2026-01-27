using GildedRoseKata;
using NUnit.Framework;
using NUnit.Framework.Internal.Commands;

namespace GildedRoseTests;

public class StandardItemMagicBoxTests
{
    [TestCase(100, 50)]
    [TestCase(-88, 0)]
    public void StandardItemQualityQualityNeverExceeds50OrDiminishesBelow0(int givenQuality, int expectedQuality)
    {
        Item testItem = new Item(){ Name = "Test Item", Quality = givenQuality, SellIn = 88};

        IMagicBox standardItemMagicBox = new StandardItemMagicBox(testItem);

        Assert.That(standardItemMagicBox.GetQuality(0), Is.EqualTo(expectedQuality));
    }

    [TestCase(0, 5, 10, 10)]
    [TestCase(1, 5, 10, 9)]
    [TestCase(2, 5, 10, 8)]
    [TestCase(3, 5, 10, 7)]
    [TestCase(4, 5, 10, 6)]
    [TestCase(5, 5, 10, 5)]
    public void StandardItemQualityQualityDeterioratesBy1BeforeAndAtSellIn(int givenDay, int givenSellIn, int givenQuality, int expectedQuality)
    {
        Item testItem = new Item(){ Name = "Test Item", Quality = givenQuality, SellIn = givenSellIn};

        IMagicBox standardItemMagicBox = new StandardItemMagicBox(testItem);

        Assert.That(standardItemMagicBox.GetQuality(givenDay), Is.EqualTo(expectedQuality));
    }

    [TestCase(0, 5, 10, 10)]
    [TestCase(1, 5, 10, 9)]
    [TestCase(2, 5, 10, 8)]
    [TestCase(3, 5, 10, 7)]
    [TestCase(4, 5, 10, 6)]
    [TestCase(5, 5, 10, 5)]
    [TestCase(6, 5, 10, 3)]
    [TestCase(7, 5, 10, 1)]
    [TestCase(8, 5, 10, 0)]
    public void StandardItemQualityQualityDeterioratesBy2AfterSellIn(int givenDay, int givenSellIn, int givenQuality, int expectedQuality)
    {
        Item testItem = new Item(){ Name = "Test Item", Quality = givenQuality, SellIn = givenSellIn};

        IMagicBox standardItemMagicBox = new StandardItemMagicBox(testItem);

        Assert.That(standardItemMagicBox.GetQuality(givenDay), Is.EqualTo(expectedQuality));
    }

    [Test]
    public void StandardItemSellInReflectsPassageOfTime()
    {
        Item testItem = new Item(){ Name = "Test Item", Quality = 123, SellIn = 10};

        IMagicBox standardItemMagicBox = new StandardItemMagicBox(testItem);

        Assert.That(standardItemMagicBox.GetSellInForDay(5), Is.EqualTo(testItem.SellIn - 5));
    }
}