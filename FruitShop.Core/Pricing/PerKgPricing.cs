namespace FruitShop.Core.Pricing;

public class PerKgPricing : IPricingStrategy
{
    private readonly decimal _pricePerKg;

    public PerKgPricing(decimal pricePerKg)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(pricePerKg);

        _pricePerKg = pricePerKg;
    }

    public decimal CalculatePrice(decimal quantity) => quantity * _pricePerKg;

    public string Description => $"${_pricePerKg:F2} per kg";
}
