using System.Security.Claims;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Authorization;

namespace AddisEats.Api.Authorization;

public class OrderRestaurantHandler : AuthorizationHandler<OrderReadRequirement, Order>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OrderReadRequirement requirement,
        Order resource)
    {
        if (!context.User.IsInRole(UserRole.Restaurant.ToString()))
        {
            return Task.CompletedTask;
        }

        var restaurantIdClaim = context.User.FindFirstValue("restaurant_id");
        if (int.TryParse(restaurantIdClaim, out var restaurantId) &&
            resource.RestaurantId == restaurantId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}