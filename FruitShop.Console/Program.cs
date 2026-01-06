using FruitShop.Core.Models;
using FruitShop.Core.Pricing;

// Define fruits with their pricing strategies
var apple = new Fruit("Apple", new PerKgPricing(2.00m));
var banana = new Fruit("Banana", new PerItemPricing(0.30m));
var cherry = new Fruit("Cherry", new BulkDiscountPricing(5.00m, 2.0m, 10));

// Create an order
var order = new Order();
order.AddLine(apple, 1.5m);   // 1.5 kg of apples
order.AddLine(banana, 6);     // 6 bananas
order.AddLine(cherry, 2.5m);  // 2.5 kg of cherries (qualifies for bulk discount)

// Print order details
Console.WriteLine("=== Fruit Shop Order ===\n");

foreach (var line in order.Lines)
{
    var unitDescription = line.Fruit.PricingStrategy.Description;
    var lineTotal = line.CalculateLineTotal();
    Console.WriteLine($"{line.Fruit.Name}: {line.Quantity} @ {unitDescription} = ${lineTotal:F2}");
}

Console.WriteLine($"\n--- Total: ${order.CalculateTotal():F2} ---");
