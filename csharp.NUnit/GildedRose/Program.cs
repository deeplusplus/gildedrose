using System;
using System.Collections.Generic;

namespace GildedRoseKata;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("OMGHAI!!");

        IList<MagicTimeBox> items = new List<MagicTimeBox>
        {
            new MagicTimeBox(new Item {Name = "+5 Dexterity Vest", SellIn = 10, Quality = 20}, TimeMagicSpellbook.GetQualityForStandardItem),
            new MagicTimeBox(new Item {Name = "Aged Brie", SellIn = 2, Quality = 0}, TimeMagicSpellbook.GetQualityForAgedBrieItem),
            new MagicTimeBox(new Item {Name = "Elixir of the Mongoose", SellIn = 5, Quality = 7}, TimeMagicSpellbook.GetQualityForStandardItem),
            new MagicTimeBox(new Item {Name = "Sulfuras, Hand of Ragnaros", SellIn = 0, Quality = 80}, TimeMagicSpellbook.GetQualityForLegendaryItem),
            new MagicTimeBox(new Item {Name = "Sulfuras, Hand of Ragnaros", SellIn = -1, Quality = 80}, TimeMagicSpellbook.GetQualityForLegendaryItem),
            new MagicTimeBox(new Item
            {
                Name = "Backstage passes to a TAFKAL80ETC concert",
                SellIn = 15,
                Quality = 20
            }, TimeMagicSpellbook.GetQualityForBackStagePasses),
            new MagicTimeBox(new Item
            {
                Name = "Backstage passes to a TAFKAL80ETC concert",
                SellIn = 10,
                Quality = 49
            }, TimeMagicSpellbook.GetQualityForBackStagePasses),
            new MagicTimeBox(new Item
            {
                Name = "Backstage passes to a TAFKAL80ETC concert",
                SellIn = 5,
                Quality = 49
            }, TimeMagicSpellbook.GetQualityForBackStagePasses),
            new MagicTimeBox(
            new Item {Name = "Conjured Mana Cake", SellIn = 3, Quality = 6}, TimeMagicSpellbook.GetQualityForConjuredItem)
        };

        // var app = new GildedRose(items);

        int days = 2;
        if (args.Length > 0)
        {
            days = int.Parse(args[0]) + 1;
        }

        string name;
        int sellIn;

        for (var i = 0; i < days; i++)
        {
            Console.WriteLine("-------- day " + i + " --------");
            Console.WriteLine("name, sellIn, quality");
            for (var j = 0; j < items.Count; j++)
            {
                name = items[j]._name;
                sellIn = items[j]._name.Contains("Sulfuras") ? items[j]._initialSellIn : items[j]._initialSellIn - i;
                Console.WriteLine(name + ", " + sellIn + ", " + items[j].GetQualityForDay(i));
            }
            Console.WriteLine("");
            // app.UpdateQuality();
        }
    }
}