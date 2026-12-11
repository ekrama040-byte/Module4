using AddisEats.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace AddisEats.Api.Data;

public static class UserSeed
{
    public static List<User> GetUsers()
    {
        var hasher = new PasswordHasher<User>();

        var customer = new User { Id = 1, FullName = "Ekram Ahmed", PhoneNumber = "+251911000101", Role = UserRole.Customer };
        customer.PasswordHash = hasher.HashPassword(customer, "Customer@123");

        var restaurant = new User { Id = 2, FullName = "Yod Abyssinia Owner", PhoneNumber = "+251911000202", Role = UserRole.Restaurant };
        restaurant.PasswordHash = hasher.HashPassword(restaurant, "Restaurant@123");

        var courier = new User { Id = 3, FullName = "Dawit Courier", PhoneNumber = "+251911000303", Role = UserRole.Courier };
        courier.PasswordHash = hasher.HashPassword(courier, "Courier@123");

        return [customer, restaurant, courier];
    }
}