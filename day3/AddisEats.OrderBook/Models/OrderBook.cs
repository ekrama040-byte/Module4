namespace AddisEats.OrderBook.Models;

public class OrderBook
{
    private readonly List<Order> _orders = new();

    public void AddOrder(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        _orders.Add(order);
    }

    // 1. Orders for an area by total descending
    public List<Order> GetOrdersByArea(string area) =>
        _orders
            .Where(o => o.Area.Equals(area, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(o => o.Total)
            .ToList();

    // 2. Total ETB revenue across all orders
    public decimal GetTotalRevenue() =>
        _orders.Sum(o => o.Total);

    // 3. Busiest category by total item quantity (safe on empty OrderBook)
    public string GetBusiestCategory() =>
        _orders
            .SelectMany(o => o.Lines)
            .GroupBy(line => line.Item.Category)
            .OrderByDescending(group => group.Sum(line => line.Quantity))
            .Select(group => group.Key)
            .FirstOrDefault() ?? "No orders yet";

    // 4. Page N at 5 per page (deterministic ordering prevents duplicates across pages)
    public List<Order> GetPage(int pageNumber)
    {
        if (pageNumber < 1)
        {
            throw new ArgumentException("Page number must be 1 or greater.", nameof(pageNumber));
        }

        const int pageSize = 5;
        return _orders
            .OrderBy(o => o.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();
    }
}
