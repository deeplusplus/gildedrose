using System;
using System.ComponentModel.DataAnnotations;

namespace GildedRoseKata;

public static class TimeMagicSpellbook
{
    public static int GetQualityForAgedBrieItem(int days, int sellIn, int quality)
    {
        if(sellIn - days >= 0)
            return Math.Min(50, quality + days);
        else
            return Math.Min(50, (2 * days) + quality - sellIn);
    }

    public static int GetQualityForBackStagePasses(int days, int sellIn, int quality)
    {
        int unlimitedQuality;
        if(sellIn - days < 0)
        {
            unlimitedQuality = 0;
        }    
        else if (days == 0)
        {
            unlimitedQuality = quality;
        }
        else if (sellIn - days <= 5)
        {
            unlimitedQuality = quality + sellIn + (5 - (sellIn - days)) * 3;
        }
        else if (sellIn - days <= 10)
        {
            unlimitedQuality = quality + (sellIn - 10) + (10 - (sellIn - days)) * 2;
        }
        else 
            unlimitedQuality = quality + days;

        return Math.Min(unlimitedQuality, 50);
        
    }

    public static int GetQualityForConjuredItem(int days, int sellIn, int quality)
    {
        if(sellIn - days >= 0)
            return (-1 * days) + quality;
        return Math.Max(0, (-2 * days) + quality + sellIn);
    }

    public static int GetQualityForLegendaryItem(int day, int sellIn, int quality)
    {
        return quality;
    }

    public static int GetQualityForStandardItem(int day, int sellIn, int quality)
    {
        int unlimitedQuality;
        if(day <= sellIn)
            unlimitedQuality =(-1 * day) + quality;
        else
            unlimitedQuality = (-2 * day) + quality + sellIn;

        return Math.Max(0, unlimitedQuality);
    }
}