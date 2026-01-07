namespace FruitShop.Core.Models;

public class OrderLine
{
    public Fruit Fruit { get; }
    public decimal Quantity { get; }

    public OrderLine(Fruit fruit, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(fruit);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        Fruit = fruit;
        Quantity = quantity;
    }

    public decimal CalculateLineTotal() => Fruit.CalculatePrice(Quantity);
}
