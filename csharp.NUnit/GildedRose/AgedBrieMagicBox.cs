using System;
using System.ComponentModel.DataAnnotations;

namespace GildedRoseKata;

public class AgedBrieMagicBox : IMagicBox
{
    private readonly string _initialName;
    private readonly int _initialQuality;
    private readonly int _initialSellIn;

    public AgedBrieMagicBox(Item item)
    {
        _initialName = item.Name;
        _initialQuality = item.Quality;
        _initialSellIn = item.SellIn;
    }

    public Item GetItem()
    {
        return new Item() { Name = _initialName, Quality = _initialQuality, SellIn = _initialSellIn};
    }

    public string GetName()
    {
        return _initialName;
    }

    public int GetQuality(int days)
    {
        int quality;

        if(_initialSellIn - days >= 0)
            quality =  _initialQuality + days;
        else
            quality = (2*days) + _initialQuality - _initialSellIn;
        
        return Math.Min(quality, 50);
    }

    public int GetSellInForDay(int days)
    {
        return _initialSellIn - days;
    }

    public string GetStringForDay(int days)
    {
        return $"{GetName()}, {GetSellInForDay(days)}, {GetQuality(days)}";
    }
}