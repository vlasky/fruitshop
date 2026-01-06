# FruitShop

A fruit shop pricing system demonstrating the Strategy design pattern for flexible pricing models.

## Building and Running

```bash
# Build the solution
dotnet build

# Run the demo application
dotnet run --project FruitShop.Console

# Run the tests
dotnet test

# Clean build outputs
dotnet clean
```

## Project Structure

- **FruitShop.Core** - Class library containing domain models and pricing strategies
- **FruitShop.Console** - Demo console application showing example usage
- **FruitShop.Tests** - xUnit unit tests

## Design Decisions

### Strategy Pattern for Pricing

I chose the Strategy pattern to handle varying pricing models. Each pricing strategy implements `IPricingStrategy`:

```csharp
public interface IPricingStrategy
{
    decimal CalculatePrice(decimal quantity);
    string Description { get; }
}
```

Implementations:
- `PerKgPricing` - price based on weight
- `PerItemPricing` - price based on item count
- `BulkDiscountPricing` - per-kg pricing with a percentage discount above a quantity threshold

**Why Strategy?**
- **Substitution**: Fruits can use different pricing algorithms without changing the `Fruit` class
- **Open/Closed Principle**: New pricing models can be added without modifying existing code
- **Testability**: Each strategy can be tested in isolation

### Domain Model

- **Fruit** - Has a name and a pricing strategy. Delegates price calculation to its strategy.
- **OrderLine** - Represents a line item: a fruit and a quantity.
- **Order** - Contains order lines and calculates the total by summing line totals.

### Assumptions

- "Accept an order" is interpreted as a programmatic API (creating `Order` objects and adding lines) rather than interactive console input. This keeps the focus on domain logic and testability.

## Extending the System

### Adding a New Pricing Model

Create a new class implementing `IPricingStrategy`:

```csharp
public class TieredPricing : IPricingStrategy
{
    // Example: Different price per kg for different quantity ranges
    public decimal CalculatePrice(decimal quantity)
    {
        if (quantity > 5) return quantity * 1.50m;
        return quantity * 2.00m;
    }

    public string Description => "Tiered pricing";
}
```

Then use it when creating a fruit:

```csharp
var mango = new Fruit("Mango", new TieredPricing());
```

### Adding Order-Level Discounts (Loyalty, Combos)

For discounts that depend on the entire order (e.g., loyalty pricing, combination discounts), I would add an `IOrderDiscount` interface:

```csharp
public interface IOrderDiscount
{
    decimal CalculateDiscount(Order order);
}
```

The `Order` class would hold a list of order discounts and apply them after calculating the subtotal:

```csharp
public decimal CalculateTotal()
{
    var subtotal = _lines.Sum(line => line.CalculateLineTotal());
    var discounts = _orderDiscounts.Sum(d => d.CalculateDiscount(this));
    return subtotal - discounts;
}
```

This separates item-level pricing (Strategy) from order-level discounts, keeping responsibilities clean.

### Stacking Item-Level Discounts

If stacking multiple modifiers on a single item's pricing were needed (e.g., seasonal discount on top of bulk discount), the Decorator pattern could wrap pricing strategies:

```csharp
public class SeasonalDiscountDecorator : IPricingStrategy
{
    private readonly IPricingStrategy _inner;
    private readonly decimal _discountPercent;

    public SeasonalDiscountDecorator(IPricingStrategy inner, decimal discountPercent)
    {
        _inner = inner;
        _discountPercent = discountPercent;
    }

    public decimal CalculatePrice(decimal quantity)
    {
        return _inner.CalculatePrice(quantity) * (1 - _discountPercent / 100);
    }
}
```
