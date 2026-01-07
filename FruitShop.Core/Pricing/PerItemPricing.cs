namespace FruitShop.Core.Pricing;

public class PerItemPricing : IPricingStrategy
{
    private readonly decimal _pricePerItem;

    public PerItemPricing(decimal pricePerItem)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(pricePerItem);

        _pricePerItem = pricePerItem;
    }

    public decimal CalculatePrice(decimal quantity) => quantity * _pricePerItem;

    public string Description => $"${_pricePerItem:F2} per item";
}
