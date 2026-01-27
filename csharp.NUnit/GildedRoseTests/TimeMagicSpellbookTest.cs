using GildedRoseKata;
using NUnit.Framework;

namespace GildedRoseTests;

public class TimeMagicSpellbookTests
{
    [TestCase(0, 1, 1, 1)]
    [TestCase(1, 2, 3, 3)]
    [TestCase(900, 5, 100, 100)]
    public void TestLegendaryTimeMagicDoesNotChangeQualityEver(int days, int sellIn, int quality, int expectedQualityForDay)
    {
        int actualQualityForDay = TimeMagicSpellbook.GetQualityForLegendaryItem(days, sellIn, quality);

        Assert.That(expectedQualityForDay, Is.EqualTo(actualQualityForDay));
    }

    [TestCase(0, 10, 10, 10)]
    [TestCase(1, 10, 10, 9)]
    [TestCase(2, 10, 10, 8)]
    [TestCase(3, 10, 10, 7)]
    public void TestStandardItemMagicDeterioratesByOneQualityPerDay(int days, int sellIn, int quality, int expectedQualityForDay)
    {
        int actualQualityForDay = TimeMagicSpellbook.GetQualityForStandardItem(days, sellIn, quality);

        Assert.That(expectedQualityForDay, Is.EqualTo(actualQualityForDay));
    }

    [TestCase(100, 10, 0, 0)]
    public void TestStandardItemMagicDoesNotDeterioratePast0Quality(int days, int sellIn, int quality, int expectedQualityForDay)
    {
        int actualQualityForDay = TimeMagicSpellbook.GetQualityForStandardItem(days, sellIn, quality);

        Assert.That(expectedQualityForDay, Is.EqualTo(actualQualityForDay));
    }

    [TestCase(0, 3, 10, 10)]
    [TestCase(1, 3, 10, 9)]
    [TestCase(2, 3, 10, 8)]
    [TestCase(3, 3, 10, 7)]
    [TestCase(4, 3, 10, 5)]
    [TestCase(5, 3, 10, 3)]
    [TestCase(6, 3, 10, 1)]
    [TestCase(7, 3, 10, 0)]
    public void TestStandardItemMagicDeterioratesByTwoQualityPerDayAfterSellByDate(int days, int sellIn, int quality, int expectedQualityForDay)
    {
        int actualQualityForDay = TimeMagicSpellbook.GetQualityForStandardItem(days, sellIn, quality);

        Assert.That(actualQualityForDay, Is.EqualTo(expectedQualityForDay));
    }

    [TestCase(0, 5, 4, 4)]
    [TestCase(1, 5, 4, 5)]
    [TestCase(2, 5, 4, 6)]
    [TestCase(3, 5, 4, 7)]
    public void TestAgedBrieItemMagicIncreasesByOneQualityEveryDay(int days, int sellIn, int quality, int expectedQualityForDay)
    {
        int actualQualityForDay = TimeMagicSpellbook.GetQualityForAgedBrieItem(days, sellIn, quality);

        Assert.That(actualQualityForDay, Is.EqualTo(expectedQualityForDay));
    }

    [TestCase(1000, 0, 8, 50)]
    public void TestAgedBrieItemMagicDoesNotCauseQualityToExceed50(int days, int sellIn, int quality, int expectedQualityForDay)
    {
        int actualQualityForDay = TimeMagicSpellbook.GetQualityForAgedBrieItem(days, sellIn, quality);

        Assert.That(actualQualityForDay, Is.EqualTo(expectedQualityForDay));
    }

    [TestCase(0, 15, 5, 5)]
    [TestCase(1, 15, 5, 6)]
    [TestCase(2, 15, 5, 7)]
    public void TestBackstagePassItemMagicIncreasesBy1QualityWhenDaysThereAreMoreThan10DaysTillTheConcert(int days, int sellIn, int quality, int expectedQualityForDay)
    {
        int actualQualityForDay = TimeMagicSpellbook.GetQualityForBackStagePasses(days, sellIn, quality);

        Assert.That(actualQualityForDay, Is.EqualTo(expectedQualityForDay));
    }

    [TestCase(0, 15, 5, 5)]
    [TestCase(1, 15, 5, 6)]
    [TestCase(2, 15, 5, 7)]
    [TestCase(3, 15, 5, 8)]
    [TestCase(4, 15, 5, 9)]
    [TestCase(5, 15, 5, 10)]
    [TestCase(6, 15, 5, 12)]
    [TestCase(7, 15, 5, 14)]
    [TestCase(8, 15, 5, 16)]
    public void TestBackstagePassItemMagicIncreasesBy2QualityWhenThereAreBetween10And5DaysLeftTillTheConcert(int days, int sellIn, int quality, int expectedQualityForDay)
    {
        int actualQualityForDay = TimeMagicSpellbook.GetQualityForBackStagePasses(days, sellIn, quality);

        Assert.That(actualQualityForDay, Is.EqualTo(expectedQualityForDay));
    }

    [TestCase(9, 15, 5, 18)]
    [TestCase(10, 15, 5, 20)]
    [TestCase(11, 15, 5, 23)]
    [TestCase(12, 15, 5, 26)]
    [TestCase(13, 15, 5, 29)]
    [TestCase(14, 15, 5, 32)]
    public void TestBackstagePassItemMagicIncreasesBy3QualityWhenThereAreBetween5DayAnd1DaysLeftTillTheConcert(int days, int sellIn, int quality, int expectedQualityForDay)
    {
        int actualQualityForDay = TimeMagicSpellbook.GetQualityForBackStagePasses(days, sellIn, quality);

        Assert.That(actualQualityForDay, Is.EqualTo(expectedQualityForDay));
    }

    [TestCase(0, 10, 10, 10)]
    [TestCase(1, 10, 10, 9)]
    [TestCase(2, 10, 10, 8)]
    [TestCase(3, 10, 10, 7)]
    public void TestConjuredItemMagicDeterioratesByOneQualityPerDayPriorToSellIn(int days, int sellIn, int quality, int expectedQualityForDay)
    {
        int actualQualityForDay = TimeMagicSpellbook.GetQualityForConjuredItem(days, sellIn, quality);

        Assert.That(expectedQualityForDay, Is.EqualTo(actualQualityForDay));
    }

    [TestCase(0, 3, 10, 10)]
    [TestCase(1, 3, 10, 9)]
    [TestCase(2, 3, 10, 8)]
    [TestCase(3, 3, 10, 7)]
    [TestCase(4, 3, 10, 5)]
    [TestCase(5, 3, 10, 3)]
    public void TestConjuredItemMagicDeterioratesByTwoQualityPerDayAfterSellIn(int days, int sellIn, int quality, int expectedQualityForDay)
    {
        int actualQualityForDay = TimeMagicSpellbook.GetQualityForConjuredItem(days, sellIn, quality);

        Assert.That(actualQualityForDay, Is.EqualTo(expectedQualityForDay));
    }

    [TestCase(1000, 10, 10, 0)]
    public void TestConjuredItemMagicCannotDeteriorateBelow0Quality(int days, int sellIn, int quality, int expectedQualityForDay)
    {
        int actualQualityForDay = TimeMagicSpellbook.GetQualityForConjuredItem(days, sellIn, quality);

        Assert.That(expectedQualityForDay, Is.EqualTo(actualQualityForDay));
    }

}