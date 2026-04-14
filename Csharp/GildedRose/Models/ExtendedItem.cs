namespace GildedRoseKata.Models
{
    public class ExtendedItem : Item
    {
        public bool AppreciatesInQuality { get; set; } = false;

        public bool IsBackstagePass { get; set; } = false;

        public bool IsLegendary { get; set; } = false;

        public bool IsConjured { get; set; } = false;
    }
}
