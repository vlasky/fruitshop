using FruitShop.Core.Models;
using FruitShop.Core.Pricing;

namespace FruitShop.Tests;

public class ValidationTests
{
    [Fact]
    public void Fruit_NullName_ThrowsArgumentException()
    {
        // Arrange
        var pricing = new PerKgPricing(2.00m);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new Fruit(null!, pricing));
    }

    [Fact]
    public void Fruit_EmptyName_ThrowsArgumentException()
    {
        // Arrange
        var pricing = new PerKgPricing(2.00m);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Fruit("", pricing));
    }

    [Fact]
    public void Fruit_WhitespaceName_ThrowsArgumentException()
    {
        // Arrange
        var pricing = new PerKgPricing(2.00m);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Fruit("   ", pricing));
    }

    [Fact]
    public void Fruit_NullPricingStrategy_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new Fruit("Apple", null!));
    }

    [Fact]
    public void OrderLine_NullFruit_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new OrderLine(null!, 1.0m));
    }

    [Fact]
    public void OrderLine_NegativeQuantity_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var apple = new Fruit("Apple", new PerKgPricing(2.00m));

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new OrderLine(apple, -1.0m));
    }

    [Fact]
    public void OrderLine_ZeroQuantity_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var apple = new Fruit("Apple", new PerKgPricing(2.00m));

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new OrderLine(apple, 0m));
    }

    [Fact]
    public void Order_AddLine_NullFruit_ThrowsArgumentNullException()
    {
        // Arrange
        var order = new Order();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => order.AddLine(null!, 1.0m));
    }

    [Fact]
    public void Order_AddLine_NegativeQuantity_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var apple = new Fruit("Apple", new PerKgPricing(2.00m));
        var order = new Order();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => order.AddLine(apple, -5m));
    }

    [Fact]
    public void Order_AddLine_ZeroQuantity_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var apple = new Fruit("Apple", new PerKgPricing(2.00m));
        var order = new Order();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => order.AddLine(apple, 0m));
    }

    [Fact]
    public void PerItemPricing_NegativePrice_ThrowsArgumentOutOfRangeException()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new PerItemPricing(-0.50m));
    }

    [Fact]
    public void PerKgPricing_NegativePrice_ThrowsArgumentOutOfRangeException()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new PerKgPricing(-2.00m));
    }

    [Fact]
    public void BulkDiscountPricing_NegativePrice_ThrowsArgumentOutOfRangeException()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new BulkDiscountPricing(-5.00m, 2.0m, 10));
    }

    [Fact]
    public void BulkDiscountPricing_NegativeThreshold_ThrowsArgumentOutOfRangeException()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new BulkDiscountPricing(5.00m, -2.0m, 10));
    }

    [Fact]
    public void BulkDiscountPricing_ZeroThreshold_ThrowsArgumentOutOfRangeException()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new BulkDiscountPricing(5.00m, 0m, 10));
    }

    [Fact]
    public void BulkDiscountPricing_NegativeDiscountPercent_ThrowsArgumentOutOfRangeException()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new BulkDiscountPricing(5.00m, 2.0m, -10));
    }

    [Fact]
    public void BulkDiscountPricing_DiscountPercentOver100_ThrowsArgumentOutOfRangeException()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new BulkDiscountPricing(5.00m, 2.0m, 150));
    }
}
