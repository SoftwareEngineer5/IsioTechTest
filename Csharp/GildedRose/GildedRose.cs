using GildedRoseKata.Models;
using System.Collections.Generic;

namespace GildedRoseKata;

public class GildedRose
{
    IList<ExtendedItem> Items;

    public GildedRose(IList<ExtendedItem> Items)
    {
        this.Items = Items;
    }

    public void UpdateQuality()
    {
        foreach (var item in Items)
        {

        }
    }
}