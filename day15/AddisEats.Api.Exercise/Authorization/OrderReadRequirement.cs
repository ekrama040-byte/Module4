using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Authorization;

namespace AddisEats.Api.Authorization;

public class OrderReadRequirement : IAuthorizationRequirement { }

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