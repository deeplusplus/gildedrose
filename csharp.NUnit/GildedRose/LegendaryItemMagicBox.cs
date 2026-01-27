using System;

namespace GildedRoseKata;

public class LegendaryItemMagicBox : IMagicBox
{
    private readonly String _initialName;
    private readonly int _initialSellIn;
    private readonly int _initialQuality;

    public LegendaryItemMagicBox(Item item)
    {
        _initialQuality = item.Quality;
        _initialSellIn = item.SellIn;
        _initialName = item.Name;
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
        return _initialQuality;
    }

    public int GetSellInForDay(int days)
    {
        return _initialSellIn;
    }

    public string GetStringForDay(int days)
    {
         return $"{GetName()}, {GetSellInForDay(days)}, {GetQuality(days)}";
    }
}