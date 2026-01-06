using FruitShop.Core.Models;
using FruitShop.Core.Pricing;

namespace FruitShop.Tests;

public class OrderTests
{
    [Fact]
    public void Order_EmptyOrder_TotalIsZero()
    {
        // Arrange
        var order = new Order();

        // Act
        var total = order.CalculateTotal();

        // Assert
        Assert.Equal(0m, total);
    }

    [Fact]
    public void Order_SingleLine_CalculatesCorrectTotal()
    {
        // Arrange
        var apple = new Fruit("Apple", new PerKgPricing(2.00m));
        var order = new Order();
        order.AddLine(apple, 1.5m);

        // Act
        var total = order.CalculateTotal();

        // Assert
        Assert.Equal(3.00m, total);
    }

    [Fact]
    public void Order_MultipleLines_CalculatesCorrectTotal()
    {
        // Arrange
        var apple = new Fruit("Apple", new PerKgPricing(2.00m));
        var banana = new Fruit("Banana", new PerItemPricing(0.30m));
        var cherry = new Fruit("Cherry", new BulkDiscountPricing(5.00m, 2.0m, 10));

        var order = new Order();
        order.AddLine(apple, 1.5m);   // $3.00
        order.AddLine(banana, 6);     // $1.80
        order.AddLine(cherry, 2.5m);  // $11.25

        // Act
        var total = order.CalculateTotal();

        // Assert
        Assert.Equal(16.05m, total);
    }

    [Fact]
    public void Order_AddLine_AddsToLinesList()
    {
        // Arrange
        var apple = new Fruit("Apple", new PerKgPricing(2.00m));
        var order = new Order();

        // Act
        order.AddLine(apple, 1.5m);

        // Assert
        Assert.Single(order.Lines);
        Assert.Equal("Apple", order.Lines[0].Fruit.Name);
        Assert.Equal(1.5m, order.Lines[0].Quantity);
    }
}
