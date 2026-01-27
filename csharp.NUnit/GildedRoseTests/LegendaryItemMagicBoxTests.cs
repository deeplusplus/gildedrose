
using GildedRoseKata;
using NUnit.Framework;

namespace GildedRoseTests;

public class LegendaryItemMagicBoxTests
{
    [TestCase(1),
    TestCase(10),
    TestCase(100)]
    public void LegendaryItemMagicBoxAlwaysHasSameSellInAndQuality(int givenDays)
    {
        Item testItem = new Item() { Name = "The One Ring", Quality = 10000, SellIn = -777 };
        IMagicBox legendaryMagicBox = new LegendaryItemMagicBox(testItem);

        Assert.That(legendaryMagicBox.GetQuality(givenDays), Is.EqualTo(testItem.Quality));
        Assert.That(legendaryMagicBox.GetSellInForDay(givenDays), Is.EqualTo(testItem.SellIn));
        Assert.That(legendaryMagicBox.GetName(), Is.EqualTo(testItem.Name));
        Assert.That(legendaryMagicBox.GetStringForDay(givenDays), Is.EqualTo($"{testItem.Name}, {testItem.SellIn}, {testItem.Quality}"));
    }
    
}