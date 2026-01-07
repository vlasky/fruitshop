using FruitShop.Core.Pricing;

namespace FruitShop.Core.Models;

public class Fruit
{
    public string Name { get; }
    public IPricingStrategy PricingStrategy { get; }

    public Fruit(string name, IPricingStrategy pricingStrategy)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(pricingStrategy);

        Name = name;
        PricingStrategy = pricingStrategy;
    }

    public decimal CalculatePrice(decimal quantity) => PricingStrategy.CalculatePrice(quantity);
}
