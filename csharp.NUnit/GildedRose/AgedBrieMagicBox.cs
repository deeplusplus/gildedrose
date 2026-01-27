namespace GildedRoseKata;

public class AgedBrieMagicBox : IMagicBox
{
    private readonly string _name;
    private readonly int _initialQuality;
    private readonly int _initialSellIn;

    public AgedBrieMagicBox(Item item)
    {
        _name = item.Name;
        _initialQuality = item.Quality;
        _initialSellIn = item.SellIn;
    }

    public Item GetItem()
    {
        return new Item() { Name = _name, Quality = _initialQuality, SellIn = _initialSellIn};
    }

    public string GetStringForDay(int day)
    {
        return $"";
    }
}