using GildedRoseKata.Models;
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

    public void UpdateQuality()
    {
        foreach (var item in Items)
        {
            item.SellIn -= 1;

            var qualityChange = -1;
            if (item.SellIn < 0)
            {
                // Out of date items degrade twice as fast
                qualityChange = -2;
            }
            else if (item.AppreciatesInQuality)
            {
                qualityChange = 1;
            }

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
}