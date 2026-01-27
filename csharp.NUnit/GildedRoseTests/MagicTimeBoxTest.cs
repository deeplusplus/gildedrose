using GildedRoseKata;
using NUnit.Framework;

namespace GildedRoseTests;

public class MagicTimeBoxTest
{
    [Test]
    public void MagicTimeBoxGetsTheQualityForZeroDaysElapsed()
    {
        int expectedQualityForDay = 10;
        Item item = new Item() { Quality = expectedQualityForDay};

        MagicTimeBox magicTimeBox = new MagicTimeBox(item, TimeMagicSpellbook.GetQualityForLegendaryItem);

        int actualQualityForDay = magicTimeBox.GetQualityForDay(0);

        Assert.That(expectedQualityForDay, Is.EqualTo(actualQualityForDay));
    }
}