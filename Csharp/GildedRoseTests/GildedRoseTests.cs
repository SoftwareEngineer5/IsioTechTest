using AutoFixture;
using GildedRoseKata;
using GildedRoseKata.Models;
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
                Quality = _fixture.Create<int>(),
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
        var initialQuality = _fixture.Create<int>();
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
        var itemOneInitialQuality = _fixture.Create<int>();
        var itemTwoInitialQuality = _fixture.Create<int>();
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
    public void AppreciatingItemQualityIncreases()
    {
        // Arrange
        IList<ExtendedItem> items = [
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = _fixture.Create<int>(),
                Quality = _fixture.Create<int>(),
            },
        ];
        GildedRose app = new GildedRose(items);

        // Act
        app.UpdateQuality();

        // Assert

    }

    [Fact]
    public void AppreciatingItemCannotExceedMaxQuality()
    {
        // Arrange
        IList<ExtendedItem> items = [
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = _fixture.Create<int>(),
                Quality = _fixture.Create<int>(),
            },
        ];
        GildedRose app = new GildedRose(items);

        // Act
        app.UpdateQuality();

        // Assert

    }

    [Fact]
    public void BackStagePassesIncreaseInQualityWhenMoreThanSevenDaysToSellIn()
    {
        // Arrange
        IList<ExtendedItem> items = [
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = _fixture.Create<int>(),
                Quality = _fixture.Create<int>(),
            },
        ];
        GildedRose app = new GildedRose(items);

        // Act
        app.UpdateQuality();

        // Assert

    }

    [Fact]
    public void BackStagePassesIncreaseInQualityQuicklyWhenBetweenSevenAndThreeDaysToSellIn()
    {
        // Arrange
        IList<ExtendedItem> items = [
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = _fixture.Create<int>(),
                Quality = _fixture.Create<int>(),
            },
        ];
        GildedRose app = new GildedRose(items);

        // Act
        app.UpdateQuality();

        // Assert

    }

    [Fact]
    public void BackStagePassesIncreaseInQualityVeryQuicklyWhenLessThanTwoDaysToSellIn()
    {
        // Arrange
        IList<ExtendedItem> items = [
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = _fixture.Create<int>(),
                Quality = _fixture.Create<int>(),
            },
        ];
        GildedRose app = new GildedRose(items);

        // Act
        app.UpdateQuality();

        // Assert

    }

    [Fact]
    public void BackStagePassesWorthlessWhenNegativeDaysToSellIn()
    {
        // Arrange
        IList<ExtendedItem> items = [
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = _fixture.Create<int>(),
                Quality = _fixture.Create<int>(),
            },
        ];
        GildedRose app = new GildedRose(items);

        // Act
        app.UpdateQuality();

        // Assert

    }

    [Fact]
    public void LegendaryItemDoesNotDepreciateOrNeedSelling()
    {
        // Arrange
        IList<ExtendedItem> items = [
            new ExtendedItem {
                Name = _fixture.Create<string>(),
                SellIn = _fixture.Create<int>(),
                Quality = _fixture.Create<int>(),
            },
        ];
        GildedRose app = new GildedRose(items);

        // Act
        app.UpdateQuality();

        // Assert

    }
}