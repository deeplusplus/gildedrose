using System;
using System.ComponentModel;

namespace GildedRoseKata;

public class MagicTimeBox
{
    public readonly string _name;
    public readonly int _initialQuality;
    public readonly int _initialSellIn;
    public readonly GetQualityForDayDelegate _timeMagicDelegate;

    public MagicTimeBox(Item item, GetQualityForDayDelegate timeMagic)
    {
        _name = item.Name;
        _initialQuality = item.Quality;
        _initialSellIn = item.SellIn;
        _timeMagicDelegate = timeMagic;
    }

    public int GetQualityForDay(int day)
    {
        return _timeMagicDelegate(day, _initialSellIn, _initialQuality);
    }
}