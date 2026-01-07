namespace FruitShop.Core.Models;

public class Order
{
    private readonly List<OrderLine> _lines = new();

    public IReadOnlyList<OrderLine> Lines => _lines;

    public void AddLine(Fruit fruit, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(fruit);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        _lines.Add(new OrderLine(fruit, quantity));
    }

    public decimal CalculateTotal()
    {
        return _lines.Sum(line => line.CalculateLineTotal());
    }
}
