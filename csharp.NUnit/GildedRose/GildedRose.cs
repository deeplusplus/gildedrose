using System.Collections.Generic;

namespace GildedRoseKata;

public class GildedRose
{
    IList<Item> Items;

    public GildedRose(IList<Item> Items)
    {
        this.Items = Items;
    }

    public static IMagicBox UpdateQuality(IMagicBox magicBox)
    {
        Item oldItem = magicBox.GetItem();
        if (oldItem.Name != "Aged Brie" && oldItem.Name != "Backstage passes to a TAFKAL80ETC concert" && oldItem.Quality > 0 && oldItem.Name != "Sulfuras, Hand of Ragnaros")
        {
            oldItem.Quality = oldItem.Quality - 1;
        }
        else
        {
            if (oldItem.Quality < 50)
            {
                oldItem.Quality = oldItem.Quality + 1;

                if (oldItem.Name == "Backstage passes to a TAFKAL80ETC concert" && oldItem.SellIn < 11 && oldItem.Quality < 50)
                {
                    oldItem.Quality = oldItem.Quality + 1;
                }

                if (oldItem.Name == "Backstage passes to a TAFKAL80ETC concert" && oldItem.SellIn < 6 && oldItem.Quality < 50)
                {
                    oldItem.Quality = oldItem.Quality + 1;
                }
            }
        }

        if (oldItem.Name != "Sulfuras, Hand of Ragnaros")
        {
            oldItem.SellIn = oldItem.SellIn - 1;
        }

        if (oldItem.SellIn < 0)
        {
            if (oldItem.Name != "Aged Brie")
            {
                if (oldItem.Name != "Backstage passes to a TAFKAL80ETC concert")
                {
                    if (oldItem.Quality > 0 && oldItem.Name != "Sulfuras, Hand of Ragnaros")
                    {
                        oldItem.Quality = oldItem.Quality - 1;
                    }
                }
                else
                {
                    oldItem.Quality = oldItem.Quality - oldItem.Quality;
                }
            }
            else
            {
                if (oldItem.Quality < 50)
                {
                    oldItem.Quality = oldItem.Quality + 1;
                }
            }
        }
        return new BrokenMagicBox(oldItem);
    }
}