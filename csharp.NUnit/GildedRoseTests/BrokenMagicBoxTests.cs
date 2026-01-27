using System;
using GildedRoseKata;
using NUnit.Framework;

namespace GildedRoseTest;

class BrokenMagicBoxTests
{
    [Test]
    public void BrokenMagicBoxTakesAnItemAndToStringsToNameSellInAndQuality()
    {
        Item testItem = new Item { Name = "Monkey's Paw", Quality = 10, SellIn = 10};
        String expectedString = $"{testItem.Name}, {testItem.SellIn}, {testItem.Quality}";

        BrokenMagicBox brokenMagicBox = new BrokenMagicBox(testItem);

        Assert.That(brokenMagicBox.GetStringForDay(99), Is.EqualTo(expectedString));
    }
}