using System;

namespace GildedRoseKata;

public static class TimeMagicSpellbook
{
    public static int GetQualityForAgedBrieItem(int days, int sellIn, int quality)
    {
        return Math.Min(50, quality + days);
    }

    public static int GetQualityForBackStagePasses(int days, int sellIn, int quality)
    {
        if(sellIn - days < 0)
        {
            return 0;
        }    
        else if (sellIn - days <= 5)
        {
            return quality + sellIn + (5 - (sellIn - days)) * 3;
        }
        else if (sellIn - days <= 10)
        {
            return quality + (sellIn - 10) + (10 - (sellIn - days)) * 2;
        }
        else 
            return quality + days;
        
    }

    public static int GetQualityForConjuredItem(int days, int sellIn, int quality)
    {
        return Math.Max(0, -2 * days + quality);
    }

    public static int GetQualityForLegendaryItem(int day, int sellIn, int quality)
    {
        return quality;
    }

    public static int GetQualityForStandardItem(int day, int sellIn, int quality)
    {
        int unlimitedQuality = day <= sellIn ? (-1 * day) + quality :  (-2 * day) + quality + sellIn;

        return Math.Max(0, unlimitedQuality);
    }
}