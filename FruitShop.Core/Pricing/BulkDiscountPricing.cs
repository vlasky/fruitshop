namespace FruitShop.Core.Pricing;

public class BulkDiscountPricing : IPricingStrategy
{
    private readonly decimal _pricePerKg;
    private readonly decimal _discountThreshold;
    private readonly decimal _discountPercent;

    public BulkDiscountPricing(decimal pricePerKg, decimal discountThreshold, decimal discountPercent)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(pricePerKg);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(discountThreshold);
        ArgumentOutOfRangeException.ThrowIfNegative(discountPercent);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(discountPercent, 100);

        _pricePerKg = pricePerKg;
        _discountThreshold = discountThreshold;
        _discountPercent = discountPercent;
    }

    public decimal CalculatePrice(decimal quantity)
    {
        var basePrice = quantity * _pricePerKg;

        if (quantity > _discountThreshold)
        {
            return basePrice * (1 - _discountPercent / 100);
        }

        return basePrice;
    }

    public string Description => $"${_pricePerKg:F2} per kg ({_discountPercent}% off over {_discountThreshold} kg)";
}
