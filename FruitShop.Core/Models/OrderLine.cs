namespace FruitShop.Core.Models;

public class OrderLine
{
    public Fruit Fruit { get; }
    public decimal Quantity { get; }

    public OrderLine(Fruit fruit, decimal quantity)
    {
        Fruit = fruit;
        Quantity = quantity;
    }

    public decimal CalculateLineTotal() => Fruit.CalculatePrice(Quantity);
}
