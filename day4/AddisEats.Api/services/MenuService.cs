using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class MenuService : IMenuService
{
    private static readonly object _lock = new();
    private static int _nextId = 4;

    private static readonly List<MenuItem> _items =
    [
        new() { Id = 1, Name = "Beyaynetu", Category = "Fasting", PriceEtb = 250.00m, IsFasting = true },
        new() { Id = 2, Name = "Shiro Tegamino", Category = "Fasting", PriceEtb = 220.00m, IsFasting = true },
        new() { Id = 3, Name = "Special Tibs", Category = "Meat", PriceEtb = 480.00m, IsFasting = false }
    ];

    public IReadOnlyList<MenuItem> GetAll(string? category, int pageSize)
    {
        lock (_lock)
        {
            IEnumerable<MenuItem> query = _items;

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(item =>
                    item.Category.Equals(category.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            return query.Take(pageSize).ToList();
        }
    }

    public MenuItem? GetById(int id)
    {
        lock (_lock)
        {
            return _items.FirstOrDefault(item => item.Id == id);
        }
    }

    public MenuItem Create(CreateMenuItemRequest request)
    {
        lock (_lock)
        {
            var item = new MenuItem
            {
                Id = _nextId++,
                Name = request.Name.Trim(),
                Category = request.Category.Trim(),
                PriceEtb = request.PriceEtb,
                IsFasting = request.IsFasting
            };

            _items.Add(item);
            return item;
        }
    }
}