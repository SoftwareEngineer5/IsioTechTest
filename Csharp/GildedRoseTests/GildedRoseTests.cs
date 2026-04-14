using AutoFixture;
using GildedRoseKata;
using GildedRoseKata.Models;
using Microsoft.VisualBasic;
using System.Collections.Generic;
using Xunit;

namespace GildedRoseTests;

public class GildedRoseTests
{
    public IFixture _fixture = new Fixture();

    [Fact]
    public void NameUnchanged()
    {
        // Arrange
        var itemName = "foo";
        IList<ExtendedItem> items = [
            new ExtendedItem { Name = itemName },
        ];
        GildedRose app = new(items);

        // Assert
        app.UpdateQuality();

        // Act
        Assert.Equal(itemName, items[0].Name);
    }

    [Fact]
    public void SellInDecreases()
    {
        // Arrange
        var initialSellIn = _fixture.Create<int>();
        IList<ExtendedItem> items = [
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = initialSellIn,
                Quality = _fixture.CreateInt(1, GildedRose.ItemMaxQuality),
            },
        ];
        GildedRose app = new(items);

        // Act
        app.UpdateQuality();

        // Assert
        Assert.Equal(initialSellIn - 1, items[0].SellIn);
    }

    [Fact]
    public void ItemDepreciatesWhenInDate()
    {
        // Arrange
        var initialQuality = _fixture.CreateInt(1, GildedRose.ItemMaxQuality);
        IList<ExtendedItem> items = [
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = _fixture.Create<int>(), // Fixture should always generate a positive integer
                Quality = initialQuality,
            },
        ];
        GildedRose app = new GildedRose(items);

        // Act
        app.UpdateQuality();

        // Assert
        Assert.Equal(initialQuality - 1, items[0].Quality);
    }

    [Fact]
    public void ItemDepreciatesQuicklyWhenOutOfDate()
    {
        // Arrange
        // Ensure quality at least 2 as it will decrease by 2
        var itemOneInitialQuality = _fixture.CreateInt(2, GildedRose.ItemMaxQuality);
        var itemTwoInitialQuality = _fixture.CreateInt(2, GildedRose.ItemMaxQuality);
        IList<ExtendedItem> items = [
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = 0, // Once the day is updated, this becomes negative, so we expect the quality to drop quickly at this point
                Quality = itemOneInitialQuality,
            },
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = -_fixture.Create<int>(), // Flip sign to get negative integer,
                Quality = itemTwoInitialQuality,
            },
        ];
        GildedRose app = new GildedRose(items);

        // Act
        app.UpdateQuality();

        // Assert
        Assert.Equal(itemOneInitialQuality - 2, items[0].Quality);
        Assert.Equal(itemTwoInitialQuality - 2, items[1].Quality);
    }

    [Fact]
    public void ItemCannotDepreciateToBelowZero()
    {
        // Arrange
        IList<ExtendedItem> items = [
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = _fixture.Create<int>(),
                Quality = 0,
            },
        ];
        GildedRose app = new GildedRose(items);

        // Act
        app.UpdateQuality();

        // Assert
        Assert.Equal(0, items[0].Quality);
    }

    [Fact]
    public void AppreciatingItemQualityIncreasesWhenInDate()
    {
        // Arrange
        var initialQuality = _fixture.CreateInt(1, GildedRose.ItemMaxQuality - 1);
        IList<ExtendedItem> items = [
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = _fixture.Create<int>(),
                Quality = initialQuality,
                AppreciatesInQuality = true,
            },
        ];
        GildedRose app = new GildedRose(items);

        // Act
        app.UpdateQuality();

        // Assert
        Assert.Equal(initialQuality + 1, items[0].Quality);
    }

    /// <summary>
    /// This test makes the assumption that, as appreciating items still have a sell in date, they should degrade in value
    /// like a regular item once this date is passed.
    /// </summary>
    [Fact]
    public void AppreciatingItemQualityDecreasesWhenOutOfDate()
    {
        // Arrange
        // Ensure quality at least 2 as it will decrease by 2
        var itemOneInitialQuality = _fixture.CreateInt(2, GildedRose.ItemMaxQuality);
        var itemTwoInitialQuality = _fixture.CreateInt(2, GildedRose.ItemMaxQuality);
        IList<ExtendedItem> items = [
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = 0, // Once the day is updated, this becomes negative, so we expect the quality to drop quickly at this point
                Quality = itemOneInitialQuality,
                AppreciatesInQuality = true,
            },
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = -_fixture.Create<int>(), // Flip sign to get negative integer,
                Quality = itemTwoInitialQuality,
                AppreciatesInQuality = true,
            },
        ];
        GildedRose app = new GildedRose(items);

        // Act
        app.UpdateQuality();

        // Assert
        Assert.Equal(itemOneInitialQuality - 2, items[0].Quality);
        Assert.Equal(itemTwoInitialQuality - 2, items[1].Quality);
    }

    [Fact]
    public void AppreciatingItemCannotExceedMaxQuality()
    {
        // Arrange
        IList<ExtendedItem> items = [
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = _fixture.Create<int>(),
                Quality = GildedRose.ItemMaxQuality,
                AppreciatesInQuality = true,
            },
        ];
        GildedRose app = new GildedRose(items);

        // Act
        app.UpdateQuality();

        // Assert
        Assert.Equal(GildedRose.ItemMaxQuality, items[0].Quality);
    }

    [Fact]
    public void BackStagePassIncreasesInQualityWhenMoreThanSevenDaysToSellIn()
    {
        // Arrange
        var itemOneInitialQuality = _fixture.CreateInt(1, GildedRose.ItemMaxQuality - 1);
        var itemTwoInitialQuality = _fixture.CreateInt(1, GildedRose.ItemMaxQuality - 1);
        IList<ExtendedItem> items = [
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = 9, // After day is incremented, will have 8 days to sell this in (i.e. we're at the limit)
                Quality = itemOneInitialQuality,
                IsBackstagePass = true,
            },
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = _fixture.CreateInt(9, 255), // Max is arbitrary
                Quality = itemTwoInitialQuality,
                IsBackstagePass = true,
            },
        ];
        GildedRose app = new GildedRose(items);

        // Act
        app.UpdateQuality();

        // Assert
        Assert.Equal(itemOneInitialQuality + 1, items[0].Quality);
        Assert.Equal(itemTwoInitialQuality + 1, items[1].Quality);
    }

    [Fact]
    public void BackStagePassIncreasesInQualityQuicklyWhenBetweenSevenAndThreeDaysToSellIn()
    {
        // Arrange
        var itemOneInitialQuality = _fixture.CreateInt(1, GildedRose.ItemMaxQuality - 3);
        var itemTwoInitialQuality = _fixture.CreateInt(1, GildedRose.ItemMaxQuality - 3);
        var itemThreeInitialQuality = _fixture.CreateInt(1, GildedRose.ItemMaxQuality - 3);
        IList<ExtendedItem> items = [
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = 8, // After day is incremented, this will give 7 days to sell this in (i.e. we're at the upper limit)
                Quality = itemOneInitialQuality,
                IsBackstagePass = true,
            },
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = _fixture.CreateInt(4, 8), // After day is incremented, will give between 3 and 7 days to sell this in
                Quality = itemTwoInitialQuality,
                IsBackstagePass = true,
            },
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = 4, // After day is incremented, will give 3 days to sell this in (i.e. we're at the lower limit)
                Quality = itemThreeInitialQuality,
                IsBackstagePass = true,
            },
        ];
        GildedRose app = new GildedRose(items);

        // Act
        app.UpdateQuality();

        // Assert
        Assert.Equal(itemOneInitialQuality + 3, items[0].Quality);
        Assert.Equal(itemTwoInitialQuality + 3, items[1].Quality);
        Assert.Equal(itemThreeInitialQuality + 3, items[2].Quality);
    }

    [Fact]
    public void BackStagePassIncreasesInQualityVeryQuicklyWhenLessThanTwoDaysToSellIn()
    {
        // Arrange
        var itemOneInitialQuality = _fixture.CreateInt(1, GildedRose.ItemMaxQuality - 4);
        var itemTwoInitialQuality = _fixture.CreateInt(1, GildedRose.ItemMaxQuality - 4);
        var itemThreeInitialQuality = _fixture.CreateInt(1, GildedRose.ItemMaxQuality - 4);
        IList<ExtendedItem> items = [
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = 3, // After day is incremented, this will give 2 days to sell this in (i.e. we're at the upper limit)
                Quality = itemOneInitialQuality,
                IsBackstagePass = true,
            },
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = _fixture.CreateInt(1, 3), // After day is incremented, will give between 0 and 2 days to sell this in
                Quality = itemTwoInitialQuality,
                IsBackstagePass = true,
            },
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = 1, // After day is incremented, will give 0 days to sell this in (i.e. we're at the lower limit)
                Quality = itemThreeInitialQuality,
                IsBackstagePass = true,
            },
        ];
        GildedRose app = new GildedRose(items);

        // Act
        app.UpdateQuality();

        // Assert
        Assert.Equal(itemOneInitialQuality + 4, items[0].Quality);
        Assert.Equal(itemTwoInitialQuality + 4, items[1].Quality);
        Assert.Equal(itemThreeInitialQuality + 4, items[2].Quality);
    }

    [Fact]
    public void BackStagePassIsWorthlessWhenNegativeDaysToSellIn()
    {
        // Arrange
        IList<ExtendedItem> items = [
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = 0,
                Quality = _fixture.CreateInt(1, GildedRose.ItemMaxQuality),
                IsBackstagePass = true,
            },
        ];
        GildedRose app = new GildedRose(items);

        // Act
        app.UpdateQuality();

        // Assert
        Assert.Equal(0, items[0].Quality);
    }

    [Fact]
    public void LegendaryItemDoesNotDepreciateOrNeedSelling()
    {
        // Arrange
        var initialSellIn = 0;
        var initialQuality = _fixture.CreateInt(1, GildedRose.ItemMaxQuality);
        IList<ExtendedItem> items = [
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = initialSellIn,
                Quality = initialQuality,
                IsLegendary = true,
            },
        ];
        GildedRose app = new GildedRose(items);

        // Act
        app.UpdateQuality();

        // Assert
        Assert.Equal(initialSellIn, items[0].SellIn);
        Assert.Equal(initialQuality, items[0].Quality);
    }

    [Fact]
    public void ConjuredItemsDepreciateTwiceAsFastWhenInDate()
    {
        // Arrange
        // Min quality is 2 for this test as we expect a change of 2
        var initialQuality = _fixture.CreateInt(2, GildedRose.ItemMaxQuality);
        IList<ExtendedItem> items = [
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = _fixture.Create<int>(), // Fixture should always generate a positive integer
                Quality = initialQuality,
                IsConjured = true,
            },
        ];
        GildedRose app = new GildedRose(items);

        // Act
        app.UpdateQuality();

        // Assert
        Assert.Equal(initialQuality - 2, items[0].Quality);
    }

    [Fact]
    public void ConjuredItemsDepreciateTwiceAsFastWhenOutOfDate()
    {
        // Arrange
        // Ensure quality at least 4 as it will decrease by 4
        var itemOneInitialQuality = _fixture.CreateInt(4, GildedRose.ItemMaxQuality);
        var itemTwoInitialQuality = _fixture.CreateInt(4, GildedRose.ItemMaxQuality);
        IList<ExtendedItem> items = [
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = 0, // Once the day is updated, this becomes negative, so we expect the quality to drop quickly at this point
                Quality = itemOneInitialQuality,
                IsConjured = true,
            },
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = -_fixture.Create<int>(), // Flip sign to get negative integer,
                Quality = itemTwoInitialQuality,
                IsConjured = true,
            },
        ];
        GildedRose app = new GildedRose(items);

        // Act
        app.UpdateQuality();

        // Assert
        Assert.Equal(itemOneInitialQuality - 4, items[0].Quality);
        Assert.Equal(itemTwoInitialQuality - 4, items[1].Quality);
    }

    [Fact]
    public void ItemsWithTooHighQualityAreCorrectedOnEnforceValidItems()
    {
        // Arrange
        IList<ExtendedItem> items = [
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = 0, // Once the day is updated, this becomes negative, so we expect the quality to drop quickly at this point
                Quality = GildedRose.ItemMaxQuality + 1,
            },
        ];
        GildedRose app = new GildedRose(items);

        // Act
        app.EnforceValidItems();

        // Assert
        Assert.Equal(GildedRose.ItemMaxQuality, items[0].Quality);
    }
}