using FruitShop.Core.Pricing;

namespace FruitShop.Tests;

public class PricingStrategyTests
{
    [Fact]
    public void PerKgPricing_CalculatesCorrectPrice()
    {
        // Arrange
        var pricing = new PerKgPricing(2.00m);

        // Act
        var price = pricing.CalculatePrice(1.5m);

        // Assert
        Assert.Equal(3.00m, price);
    }

    [Fact]
    public void PerItemPricing_CalculatesCorrectPrice()
    {
        // Arrange
        var pricing = new PerItemPricing(0.30m);

        // Act
        var price = pricing.CalculatePrice(6);

        // Assert
        Assert.Equal(1.80m, price);
    }

    [Fact]
    public void BulkDiscountPricing_BelowThreshold_NoDiscount()
    {
        // Arrange
        var pricing = new BulkDiscountPricing(5.00m, 2.0m, 10);

        // Act
        var price = pricing.CalculatePrice(2.0m);

        // Assert
        Assert.Equal(10.00m, price);
    }

    [Fact]
    public void BulkDiscountPricing_AboveThreshold_AppliesDiscount()
    {
        // Arrange
        var pricing = new BulkDiscountPricing(5.00m, 2.0m, 10);

        // Act
        var price = pricing.CalculatePrice(2.5m);

        // Assert
        Assert.Equal(11.25m, price); // 2.5 * 5.00 * 0.90 = 11.25
    }

    [Fact]
    public void PerKgPricing_HasCorrectDescription()
    {
        // Arrange
        var pricing = new PerKgPricing(2.00m);

        // Act
        var description = pricing.Description;

        // Assert
        Assert.Equal("$2.00 per kg", description);
    }

    [Fact]
    public void PerItemPricing_HasCorrectDescription()
    {
        // Arrange
        var pricing = new PerItemPricing(0.30m);

        // Act
        var description = pricing.Description;

        // Assert
        Assert.Equal("$0.30 per item", description);
    }

    [Fact]
    public void BulkDiscountPricing_HasCorrectDescription()
    {
        // Arrange
        var pricing = new BulkDiscountPricing(5.00m, 2.0m, 10);

        // Act
        var description = pricing.Description;

        // Assert
        Assert.Equal("$5.00 per kg (10% off over 2.0 kg)", description);
    }
}
