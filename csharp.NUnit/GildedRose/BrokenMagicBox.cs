
namespace GildedRoseKata;

public class BrokenMagicBox : IMagicBox
{
    private Item _item;

    public Item GetItem()
    {
        return new Item { Name = _item.Name, Quality = _item.Quality, SellIn = _item.SellIn};
    }

    public BrokenMagicBox(Item item)
    {
        _item = item;
    }


    public string GetStringForDay(int day)
    {
        return $"{_item.Name}, {_item.SellIn}, {_item.Quality}";
    }

    public string GetName()
    {
        throw new System.NotImplementedException();
    }

    public int GetSellInForDay(int days)
    {
        throw new System.NotImplementedException();
    }

    public int GetQuality(int days)
    {
        throw new System.NotImplementedException();
    }
}
