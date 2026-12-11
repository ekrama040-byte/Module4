using AddisEats.Api.Models;

namespace AddisEats.Api.Data;

public static class RestaurantSeed
{
    public static List<Restaurant> GetRestaurants() =>
    [
        // Bole (5)
        CreateRestaurant(1, "Yod Abyssinia", "Bole", "Traditional", 90.00m, 35, "+251911000001", 0.15m,
            ("Beyaynetu", "Fasting", 280.00m, true),
            ("Doro Wat", "Meat", 560.00m, false),
            ("Shiro Tegamino", "Fasting", 240.00m, true),
            ("Shekla Tibs", "Meat", 490.00m, false),
            ("Kitfo", "Meat", 530.00m, false),
            ("Tej Bottle", "Drinks", 180.00m, true)),

        CreateRestaurant(2, "Kategna Bole", "Bole", "Traditional", 85.00m, 30, "+251911000002", 0.14m,
            ("Special Kitfo", "Meat", 540.00m, false),
            ("Bozena Shiro", "Meat", 320.00m, false),
            ("Misir Wat", "Fasting", 230.00m, true),
            ("Derek Tibs", "Meat", 510.00m, false),
            ("Kategna Firfir", "Fasting", 250.00m, true),
            ("Fresh Avocado Juice", "Drinks", 160.00m, true)),

        CreateRestaurant(3, "2000 Habesha", "Bole", "Traditional", 95.00m, 40, "+251911000003", 0.15m,
            ("Mahberawi Platter", "Meat", 650.00m, false),
            ("Fasting Combo", "Fasting", 310.00m, true),
            ("Awaze Tibs", "Meat", 500.00m, false),
            ("Gomen Besiga", "Meat", 430.00m, false),
            ("Azifa Salad", "Fasting", 190.00m, true),
            ("Spiced Tea", "Drinks", 90.00m, true)),

        CreateRestaurant(4, "Sishu Burger", "Bole", "Burgers", 80.00m, 25, "+251911000004", 0.12m,
            ("Classic Cheeseburger", "Burgers", 420.00m, false),
            ("Double Sishu Burger", "Burgers", 560.00m, false),
            ("Crispy Chicken Burger", "Burgers", 440.00m, false),
            ("Veggie Bean Burger", "Fasting", 380.00m, true),
            ("Loaded Fries", "Sides", 210.00m, false),
            ("Vanilla Milkshake", "Drinks", 220.00m, false)),

        CreateRestaurant(5, "Natna Coffee & Kitchen", "Bole", "Cafe", 70.00m, 20, "+251911000005", 0.10m,
            ("Chechebsa", "Breakfast", 220.00m, false),
            ("Foul Special", "Fasting", 210.00m, true),
            ("Club Sandwich", "Sandwiches", 360.00m, false),
            ("Avocado Toast", "Fasting", 270.00m, true),
            ("Macchiato", "Drinks", 85.00m, false),
            ("Iced Latte", "Drinks", 150.00m, false)),

        // Kazanchis (3)
        CreateRestaurant(6, "Dashen Traditional", "Kazanchis", "Traditional", 75.00m, 30, "+251911000006", 0.13m,
            ("Key Wat", "Meat", 460.00m, false),
            ("Alicha Siga", "Meat", 450.00m, false),
            ("Beyaynetu", "Fasting", 260.00m, true),
            ("Quanta Firfir", "Meat", 390.00m, false),
            ("Shiro", "Fasting", 220.00m, true),
            ("Ambo Mineral Water", "Drinks", 70.00m, true)),

        CreateRestaurant(7, "Antica Pizzeria", "Kazanchis", "Italian", 85.00m, 35, "+251911000007", 0.14m,
            ("Margherita Pizza", "Pizza", 450.00m, false),
            ("Pepperoni Pizza", "Pizza", 520.00m, false),
            ("Veggie Primavera Pizza", "Fasting", 440.00m, true),
            ("Penne Arrabbiata", "Pasta", 390.00m, true),
            ("Garlic Bread", "Sides", 180.00m, true),
            ("Tiramisu", "Dessert", 260.00m, false)),

        CreateRestaurant(8, "Totot Kitchen", "Kazanchis", "Traditional", 70.00m, 25, "+251911000008", 0.12m,
            ("Yetsom Beyaynetu", "Fasting", 250.00m, true),
            ("Tibs Firfir", "Meat", 380.00m, false),
            ("Dulet", "Meat", 410.00m, false),
            ("Kik Alicha", "Fasting", 210.00m, true),
            ("Timatim Kurt", "Fasting", 170.00m, true),
            ("Mango Juice", "Drinks", 150.00m, true)),

        // Piassa (2)
        CreateRestaurant(9, "Castelli Restaurant", "Piassa", "Italian", 110.00m, 40, "+251911000009", 0.16m,
            ("Tagliatelle Bolognese", "Pasta", 580.00m, false),
            ("Spaghetti Pomodoro", "Fasting", 460.00m, true),
            ("Grilled Nile Perch", "Seafood", 620.00m, true),
            ("Lasagna", "Pasta", 590.00m, false),
            ("Minestrone Soup", "Fasting", 280.00m, true),
            ("Espresso", "Drinks", 95.00m, true)),

        CreateRestaurant(10, "Tomoca Piassa Bites", "Piassa", "Cafe", 65.00m, 20, "+251911000010", 0.10m,
            ("Tomoca Macchiato", "Drinks", 90.00m, false),
            ("Black Coffee", "Drinks", 75.00m, true),
            ("Croissant", "Bakery", 160.00m, false),
            ("Sambusa (3 pcs)", "Fasting", 150.00m, true),
            ("Cinnamon Roll", "Bakery", 190.00m, false),
            ("Fresh Orange Juice", "Drinks", 170.00m, true)),

        // Sarbet (2)
        CreateRestaurant(11, "Effoi Pizza Sarbet", "Sarbet", "Pizza", 90.00m, 30, "+251911000011", 0.13m,
            ("Awaze Chicken Pizza", "Pizza", 530.00m, false),
            ("Fasting Vegetable Pizza", "Fasting", 460.00m, true),
            ("Four Cheese Pizza", "Pizza", 510.00m, false),
            ("Beef Tibs Pizza", "Pizza", 550.00m, false),
            ("Caesar Salad", "Salads", 310.00m, false),
            ("Iced Tea", "Drinks", 120.00m, true)),

        // Empty menu for testing 200 OK [] vs 404 Not Found
        new Restaurant
        {
            Id = 12,
            Name = "Sarbet New Kitchen",
            Area = "Sarbet",
            Cuisine = "Traditional",
            DeliveryFeeEtb = 75.00m,
            EstimatedMinutes = 25,
            OwnerPhone = "+251911000012",
            CommissionRate = 0.12m,
            Menu = []
        }
    ];

    private static Restaurant CreateRestaurant(
        int id,
        string name,
        string area,
        string cuisine,
        decimal deliveryFeeEtb,
        int estimatedMinutes,
        string ownerPhone,
        decimal commissionRate,
        params (string Name, string Category, decimal PriceEtb, bool IsFasting)[] items)
    {
        return new Restaurant
        {
            Id = id,
            Name = name,
            Area = area,
            Cuisine = cuisine,
            DeliveryFeeEtb = deliveryFeeEtb,
            EstimatedMinutes = estimatedMinutes,
            OwnerPhone = ownerPhone,
            CommissionRate = commissionRate,
            Menu = items.Select((item, index) => new MenuItem
            {
                Id = (id * 100) + index + 1,
                Name = item.Name,
                Category = item.Category,
                PriceEtb = item.PriceEtb,
                IsFasting = item.IsFasting
            }).ToList()
        };
    }
}