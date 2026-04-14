using GildedRoseKata.Models;
using System;
using System.Collections.Generic;

namespace GildedRoseKata;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("OMGHAI!");

        IList<ExtendedItem> items = new List<ExtendedItem>
        {
            new ExtendedItem {
                Name = "+5 Dexterity Vest",
                SellIn = 10,
                Quality = 20,
            },
            new ExtendedItem {
                Name = "Aged Brie",
                SellIn = 2,
                Quality = 0,
                AppreciatesInQuality = true,
            },
            new ExtendedItem {
                Name = "Elixir of the Mongoose",
                SellIn = 5,
                Quality = 7,
            },
            new ExtendedItem {
                Name = "Sulfuras, Hand of Ragnaros",
                Quality = 80,
                IsLegendary = true,
            },
            new ExtendedItem {
                Name = "Sulfuras, Hand of Ragnaros",
                Quality = 80,
                IsLegendary = true,
            },
            new ExtendedItem
            {
                Name = "Backstage passes to a TAFKAL80ETC concert",
                SellIn = 15,
                Quality = 20,
                IsBackstagePass = true,
            },
            new ExtendedItem
            {
                Name = "Backstage passes to a TAFKAL80ETC concert",
                SellIn = 10,
                Quality = 49,
                IsBackstagePass = true,
            },
            new ExtendedItem
            {
                Name = "Backstage passes to a TAFKAL80ETC concert",
                SellIn = 5,
                Quality = 49,
                IsBackstagePass = true,
            },
            new ExtendedItem {
                Name = "Conjured Mana Cake",
                Quality = 6,
                IsConjured = true,
            }
        };

        var app = new GildedRose(items);
        app.EnforceValidItems();

        int days = 2;
        if (args.Length > 0)
        {
            days = int.Parse(args[0]) + 1;
        }

        for (var i = 0; i < days; i++)
        {
            Console.WriteLine("-------- day " + i + " --------");
            Console.WriteLine("name, sellIn, quality");
            for (var j = 0; j < items.Count; j++)
            {
                Console.WriteLine(items[j].Name + ", " + items[j].SellIn + ", " + items[j].Quality);
            }
            Console.WriteLine("");
            app.UpdateQuality();
        }
    }
}