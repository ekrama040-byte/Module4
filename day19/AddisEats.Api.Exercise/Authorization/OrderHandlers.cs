using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Authorization;

namespace AddisEats.Api.Authorization;

public class OrderReadRequirement : IAuthorizationRequirement { }
public class OrderStatusUpdateRequirement : IAuthorizationRequirement { }
public class OrderOwnerOnlyRequirement : IAuthorizationRequirement { }
public class RestaurantOwnerRequirement : IAuthorizationRequirement { }

public class OrderOwnerHandler : AuthorizationHandler<OrderReadRequirement, Order>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OrderReadRequirement requirement,
        Order resource)
    {
        var sub = context.User.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? context.User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (int.TryParse(sub, out var userId) && resource.CustomerId == userId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

public class OrderRestaurantHandler : AuthorizationHandler<OrderReadRequirement, Order>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OrderReadRequirement requirement,
        Order resource)
    {
        if (context.User.IsInRole(UserRole.Restaurant.ToString()) &&
            int.TryParse(context.User.FindFirstValue("restaurant_id"), out var restaurantId) &&
            resource.RestaurantId == restaurantId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

public class OrderStatusRestaurantHandler : AuthorizationHandler<OrderStatusUpdateRequirement, Order>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OrderStatusUpdateRequirement requirement,
        Order resource)
    {
        if (context.User.IsInRole(UserRole.Restaurant.ToString()) &&
            int.TryParse(context.User.FindFirstValue("restaurant_id"), out var restaurantId) &&
            resource.RestaurantId == restaurantId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

public class OrderStatusCourierHandler : AuthorizationHandler<OrderStatusUpdateRequirement, Order>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OrderStatusUpdateRequirement requirement,
        Order resource)
    {
        if (context.User.IsInRole(UserRole.Courier.ToString()))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

public class OrderOwnerOnlyHandler : AuthorizationHandler<OrderOwnerOnlyRequirement, Order>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OrderOwnerOnlyRequirement requirement,
        Order resource)
    {
        var sub = context.User.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? context.User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (int.TryParse(sub, out var userId) && resource.CustomerId == userId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

public class RestaurantOwnerHandler : AuthorizationHandler<RestaurantOwnerRequirement, int>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        RestaurantOwnerRequirement requirement,
        int restaurantId)
    {
        if (context.User.IsInRole(UserRole.Restaurant.ToString()) &&
            int.TryParse(context.User.FindFirstValue("restaurant_id"), out var claimRestaurantId) &&
            claimRestaurantId == restaurantId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}