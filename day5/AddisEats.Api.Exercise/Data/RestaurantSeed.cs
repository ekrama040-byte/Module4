using AddisEats.Api.Models;

namespace AddisEats.Api.Data;

public static class RestaurantSeed
{
    public static List<Restaurant> GetRestaurants() =>
    [
        // Bole (5)
        new()
        {
            Id = 1, Name = "Yod Abyssinia", Area = "Bole", Cuisine = "Traditional",
            DeliveryFeeEtb = 90.00m, EstimatedMinutes = 35, OwnerPhone = "+251911000001", CommissionRate = 0.15m,
            Menu =
            [
                new() { Id = 101, Name = "Beyaynetu", Category = "Fasting", PriceEtb = 280.00m, IsFasting = true },
                new() { Id = 102, Name = "Doro Wat", Category = "Meat", PriceEtb = 560.00m, IsFasting = false }
            ]
        },
        new()
        {
            Id = 2, Name = "Kategna Bole", Area = "Bole", Cuisine = "Traditional",
            DeliveryFeeEtb = 85.00m, EstimatedMinutes = 30, OwnerPhone = "+251911000002", CommissionRate = 0.14m,
            Menu =
            [
                new() { Id = 103, Name = "Shiro Tegamino", Category = "Fasting", PriceEtb = 240.00m, IsFasting = true },
                new() { Id = 104, Name = "Special Kitfo", Category = "Meat", PriceEtb = 520.00m, IsFasting = false }
            ]
        },
        new()
        {
            Id = 3, Name = "2000 Habesha", Area = "Bole", Cuisine = "Traditional",
            DeliveryFeeEtb = 95.00m, EstimatedMinutes = 40, OwnerPhone = "+251911000003", CommissionRate = 0.15m,
            Menu = [new() { Id = 105, Name = "Shekla Tibs", Category = "Meat", PriceEtb = 490.00m, IsFasting = false }]
        },
        new()
        {
            Id = 4, Name = "Sishu Burger", Area = "Bole", Cuisine = "Burgers",
            DeliveryFeeEtb = 80.00m, EstimatedMinutes = 25, OwnerPhone = "+251911000004", CommissionRate = 0.12m,
            Menu = [new() { Id = 106, Name = "Classic Cheeseburger", Category = "Burgers", PriceEtb = 420.00m, IsFasting = false }]
        },
        new()
        {
            Id = 5, Name = "Natna Coffee & Kitchen", Area = "Bole", Cuisine = "Cafe",
            DeliveryFeeEtb = 70.00m, EstimatedMinutes = 20, OwnerPhone = "+251911000005", CommissionRate = 0.10m,
            Menu = [new() { Id = 107, Name = "Chechebsa", Category = "Breakfast", PriceEtb = 210.00m, IsFasting = false }]
        },

        // Kazanchis (3)
        new()
        {
            Id = 6, Name = "Dashen Traditional", Area = "Kazanchis", Cuisine = "Traditional",
            DeliveryFeeEtb = 75.00m, EstimatedMinutes = 30, OwnerPhone = "+251911000006", CommissionRate = 0.13m,
            Menu = [new() { Id = 108, Name = "Mahberawi", Category = "Meat", PriceEtb = 600.00m, IsFasting = false }]
        },
        new()
        {
            Id = 7, Name = "Antica Pizzeria", Area = "Kazanchis", Cuisine = "Italian",
            DeliveryFeeEtb = 85.00m, EstimatedMinutes = 35, OwnerPhone = "+251911000007", CommissionRate = 0.14m,
            Menu = [new() { Id = 109, Name = "Margherita Pizza", Category = "Pizza", PriceEtb = 450.00m, IsFasting = false }]
        },
        new()
        {
            Id = 8, Name = "Totot Kitchen", Area = "Kazanchis", Cuisine = "Traditional",
            DeliveryFeeEtb = 70.00m, EstimatedMinutes = 25, OwnerPhone = "+251911000008", CommissionRate = 0.12m,
            Menu = [new() { Id = 110, Name = "Misir Wat", Category = "Fasting", PriceEtb = 220.00m, IsFasting = true }]
        },

        // Piassa (2)
        new()
        {
            Id = 9, Name = "Castelli Restaurant", Area = "Piassa", Cuisine = "Italian",
            DeliveryFeeEtb = 110.00m, EstimatedMinutes = 40, OwnerPhone = "+251911000009", CommissionRate = 0.16m,
            Menu = [new() { Id = 111, Name = "Tagliatelle Bolognese", Category = "Pasta", PriceEtb = 580.00m, IsFasting = false }]
        },
        new()
        {
            Id = 10, Name = "Tomoca Piassa Bites", Area = "Piassa", Cuisine = "Cafe",
            DeliveryFeeEtb = 65.00m, EstimatedMinutes = 20, OwnerPhone = "+251911000010", CommissionRate = 0.10m,
            Menu = [new() { Id = 112, Name = "Macchiato & Pastry", Category = "Cafe", PriceEtb = 180.00m, IsFasting = false }]
        },

        // Sarbet (2)
        new()
        {
            Id = 11, Name = "Effoi Pizza Sarbet", Area = "Sarbet", Cuisine = "Pizza",
            DeliveryFeeEtb = 90.00m, EstimatedMinutes = 30, OwnerPhone = "+251911000011", CommissionRate = 0.13m,
            Menu = [new() { Id = 113, Name = "Awaze Chicken Pizza", Category = "Pizza", PriceEtb = 510.00m, IsFasting = false }]
        },
        new()
        {
            Id = 12, Name = "Sarbet New Kitchen", Area = "Sarbet", Cuisine = "Traditional",
            DeliveryFeeEtb = 75.00m, EstimatedMinutes = 25, OwnerPhone = "+251911000012", CommissionRate = 0.12m,
            Menu = [] // Empty menu for Exercise 6
        }
    ];
}