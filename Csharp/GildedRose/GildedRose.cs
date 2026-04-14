using GildedRoseKata.Models;
using System;
using System.Collections.Generic;

namespace GildedRoseKata;

public class GildedRose
{
    public const int ItemMaxQuality = 40;
    IList<ExtendedItem> Items;

    public GildedRose(IList<ExtendedItem> Items)
    {
        this.Items = Items;
    }

    /// <summary>
    /// This method forces that the input items have valid values.
    /// </summary>
    public void EnforceValidItems()
    {
        foreach (var item in Items)
        {
            if (item.Quality > ItemMaxQuality)
            {
                Console.WriteLine($"{item.Name} has an initial quality of {item.Quality}, but the maximum allowed is {ItemMaxQuality}. Setting to max.");
                item.Quality = ItemMaxQuality;
            }
        }
    }

    public void UpdateQuality()
    {
        foreach (var item in Items)
        {
            if (item.IsLegendary)
            {
                // These don't need selling and don't change in quality
                continue;
            }

            item.SellIn -= 1;

            var qualityChange = DetermineQualityChange(item);

            item.Quality += qualityChange;

            if (item.Quality < 0)
            {
                // Quality cannot be negative
                item.Quality = 0;
            }
            else if (item.Quality > ItemMaxQuality)
            {
                // Some items can appreciate in value
                item.Quality = ItemMaxQuality;
            }
        }
    }

    private static int DetermineQualityChange(ExtendedItem item)
    {
        if (item.IsBackstagePass)
        {
            if (item.SellIn < 0)
            {
                // Worthless once concert is finished
                return -item.Quality;
            }
            else if (item.SellIn < 3)
            {
                return 4;
            }
            else if (item.SellIn < 8)
            {
                return 3;
            }

            // Otherwise appreciates by 1
            return 1;
        }

        if (item.SellIn < 0)
        {
            // Out of date items degrade twice as fast
            return item.IsConjured
                ? -4 // And conjured items twice as fast again
                : -2;
        }
        else if (item.AppreciatesInQuality)
        {
            return 1;
        }

        // Regular items degrade in quality each day
        return item.IsConjured
            ? -2 // And conjured items degrade twice as fast
            : -1;
    }
}