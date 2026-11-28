namespace AddisEats.OrderBook.Models;

public record OrderLine
{
    public MenuItem Item { get; init; }
    public int Quantity { get; init; }
    public decimal LineTotal => Item.PriceEtb * Quantity;

    public OrderLine(MenuItem item, int quantity)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (quantity <= 0)
        {
            throw new ArgumentException("Order line quantity must be at least 1.", nameof(quantity));
        }

        Item = item;
        Quantity = quantity;
    }
}
