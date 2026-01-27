using System;
using System.Collections.Generic;
using System.Linq;

namespace GildedRoseKata;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("OMGHAI!");

        IList<IMagicBox> magicBoxes = new List<IMagicBox>
        {
            new StandardItemMagicBox(new Item {Name = "+5 Dexterity Vest", SellIn = 10, Quality = 20}),
            new AgedBrieMagicBox(new Item {Name = "Aged Brie", SellIn = 2, Quality = 0}),
            new StandardItemMagicBox(new Item {Name = "Elixir of the Mongoose", SellIn = 5, Quality = 7}),
            new LegendaryItemMagicBox(new Item {Name = "Sulfuras, Hand of Ragnaros", SellIn = 0, Quality = 80}),
            new LegendaryItemMagicBox(new Item {Name = "Sulfuras, Hand of Ragnaros", SellIn = -1, Quality = 80}),
            new BrokenMagicBox(new Item
            {
                Name = "Backstage passes to a TAFKAL80ETC concert",
                SellIn = 15,
                Quality = 20
            }),
            new BrokenMagicBox(new Item
            {
                Name = "Backstage passes to a TAFKAL80ETC concert",
                SellIn = 10,
                Quality = 49
            }),
            new BrokenMagicBox(new Item
            {
                Name = "Backstage passes to a TAFKAL80ETC concert",
                SellIn = 5,
                Quality = 49
            }),
            // this conjured item does not work properly yet
            new BrokenMagicBox(new Item {Name = "Conjured Mana Cake", SellIn = 3, Quality = 6})
        };

        var app = new GildedRose(magicBoxes.Select(x => x.GetItem()).ToList());

        int days = 2;
        if (args.Length > 0)
        {
            days = int.Parse(args[0]) + 1;
        }

        for (var day = 0; day < days; day++)
        {
            Console.WriteLine("-------- day " + day + " --------");
            Console.WriteLine("name, sellIn, quality");
            for (var magicBoxIndex = 0; magicBoxIndex < magicBoxes.Count; magicBoxIndex++)
            {
                Console.WriteLine(magicBoxes[magicBoxIndex].GetStringForDay(day));
                if(magicBoxIndex != 3 && magicBoxIndex != 4 && magicBoxIndex != 0 && magicBoxIndex != 2 && magicBoxIndex != 1)
                    magicBoxes[magicBoxIndex] = GildedRose.UpdateQuality(magicBoxes[magicBoxIndex]);
            }
            Console.WriteLine("");
        }
    }
}