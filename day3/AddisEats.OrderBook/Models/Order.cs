namespace AddisEats.OrderBook.Models;

public class Order
{
    public int Id { get; init; }
    public string Customer { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public List<OrderLine> Lines { get; init; } = new();

    public decimal Total => Lines.Sum(line => line.LineTotal);
}
