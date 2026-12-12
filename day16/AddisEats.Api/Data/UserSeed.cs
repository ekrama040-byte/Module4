using AddisEats.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace AddisEats.Api.Data;

public static class UserSeed
{
    public static List<User> GetUsers()
    {
        var hasher = new PasswordHasher<User>();

        var customer1 = new User { Id = 1, FullName = "Ekram Ahmed", PhoneNumber = "+251911000101", Role = UserRole.Customer };
        customer1.PasswordHash = hasher.HashPassword(customer1, "Customer@123");

        var restaurant1 = new User { Id = 2, FullName = "Yod Abyssinia Owner", PhoneNumber = "+251911000202", Role = UserRole.Restaurant, RestaurantId = 1, IsVerified = true };
        restaurant1.PasswordHash = hasher.HashPassword(restaurant1, "Restaurant@123");

        var courier = new User { Id = 3, FullName = "Dawit Courier", PhoneNumber = "+251911000303", Role = UserRole.Courier };
        courier.PasswordHash = hasher.HashPassword(courier, "Courier@123");

        var customer2 = new User { Id = 4, FullName = "Selam Bekele", PhoneNumber = "+251911000404", Role = UserRole.Customer };
        customer2.PasswordHash = hasher.HashPassword(customer2, "Customer@123");

        var restaurant2 = new User { Id = 5, FullName = "Kategna Bole Owner", PhoneNumber = "+251911000505", Role = UserRole.Restaurant, RestaurantId = 2, IsVerified = true };
        restaurant2.PasswordHash = hasher.HashPassword(restaurant2, "Restaurant@123");

        return [customer1, restaurant1, courier, customer2, restaurant2];
    }
}