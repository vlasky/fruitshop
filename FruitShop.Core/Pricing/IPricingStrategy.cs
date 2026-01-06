namespace FruitShop.Core.Pricing;

public interface IPricingStrategy
{
    decimal CalculatePrice(decimal quantity);
    string Description { get; }
}
