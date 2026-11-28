=using AddisEats.OrderBook.Models;

// 1. Hold a menu
var menu = new List<MenuItem>
{
    new(1, "Doro Wat", "Traditional", 480m),
    new(2, "Shiro Tegabino", "Traditional", 220m),
    new(3, "Special Kitfo", "Traditional", 550m),
    new(4, "Chicken Burger", "Fast Food", 340m),
    new(5, "Margherita Pizza", "Fast Food", 420m),
    new(6, "Fresh Avocado Juice", "Drinks", 110m),
    new(7, "Macchiato", "Drinks", 45m)
};

Console.WriteLine("=== Addis Eats Menu ===");
menu.ForEach(m => Console.WriteLine($"#{m.Id} {m.Name} [{m.Category}] - {m.PriceEtb:N2} ETB"));

// 2. Verify empty OrderBook safety before adding orders
var orderBook = new OrderBook();
Console.WriteLine($"\nBusiest category (empty book): {orderBook.GetBusiestCategory()}");

// 3. Place orders against the menu
orderBook.AddOrder(new Order
{
    Id = 1,
    Customer = "Selam",
    Area = "Bole",
    Lines = new List<OrderLine>
    {
        new(menu[0], 2), // 960m
        new(menu[5], 2)  // 220m
    }
});

orderBook.AddOrder(new Order
{
    Id = 2,
    Customer = "Dawit",
    Area = "Kazanchis",
    Lines = new List<OrderLine>
    {
        new(menu[3], 3), // 1020m
        new(menu[6], 3)  // 135m
    }
});

orderBook.AddOrder(new Order
{
    Id = 3,
    Customer = "Hanna",
    Area = "Bole",
    Lines = new List<OrderLine>
    {
        new(menu[2], 3), // 1650m
        new(menu[5], 1)  // 110m
    }
});

orderBook.AddOrder(new Order
{
    Id = 4,
    Customer = "Bereket",
    Area = "Piassa",
    Lines = new List<OrderLine>
    {
        new(menu[1], 4)  // 880m
    }
});

orderBook.AddOrder(new Order
{
    Id = 5,
    Customer = "Mekdes",
    Area = "Bole",
    Lines = new List<OrderLine>
    {
        new(menu[4], 1), // 420m
        new(menu[6], 2)  // 90m
    }
});

orderBook.AddOrder(new Order
{
    Id = 6,
    Customer = "Yonas",
    Area = "Kazanchis",
    Lines = new List<OrderLine>
    {
        new(menu[1], 2), // 440m
        new(menu[5], 2)  // 220m
    }
});

// 4. Report: Orders in Bole by total descending
Console.WriteLine("\n=== Bole Orders (Total Descending) ===");
orderBook.GetOrdersByArea("Bole")
    .ForEach(o => Console.WriteLine($"Order #{o.Id} ({o.Customer}) - {o.Total:N2} ETB"));

// 5. Report: Total ETB revenue & Busiest category
Console.WriteLine($"\nTotal Revenue:    {orderBook.GetTotalRevenue():N2} ETB");
Console.WriteLine($"Busiest Category: {orderBook.GetBusiestCategory()}");

// 6. Report: Pagination (5 per page)
Console.WriteLine("\n=== Page 1 (5 per page) ===");
orderBook.GetPage(1).ForEach(o => Console.WriteLine($"Order #{o.Id} - {o.Customer} ({o.Total:N2} ETB)"));

Console.WriteLine("\n=== Page 2 (5 per page) ===");
orderBook.GetPage(2).ForEach(o => Console.WriteLine($"Order #{o.Id} - {o.Customer} ({o.Total:N2} ETB)"));

// 7. Verify ArgumentException on non-positive price or quantity
Console.WriteLine("\n=== Validation Checks ===");
try
{
    var badItem = new MenuItem(99, "Invalid Dish", "Test", 0m);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Caught invalid price: {ex.Message}");
}

try
{
    var badLine = new OrderLine(menu[0], -1);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Caught invalid quantity: {ex.Message}");
}
