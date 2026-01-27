using GildedRoseKata;
using NUnit.Framework;

namespace GildedRoseTests;

public class AgedBrieMagicBoxTests
{
    [TestCase(0, 5, 0)]
    [TestCase(1, 4, 1)]
    [TestCase(2, 3, 2)]
    public void IncreaseInQualityByOneForDaysOnOrBeforeSellIn(int day, int expectedSellin, int expectedQuality)
    {
        Item testItem = new Item() { Name = "Baked Brie", Quality = 0, SellIn = 5};

        IMagicBox agedBrieMagicBox = new AgedBrieMagicBox(testItem);

        Assert.That(agedBrieMagicBox.GetStringForDay(day), Is.EqualTo($"{testItem.Name}, {expectedSellin}, {expectedQuality}"));
    }
}