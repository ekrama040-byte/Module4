using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AddisEats.Api.Hubs;

[Authorize]
public class OrderHub : Hub
{
    private readonly IOrderService _orderService;
    private readonly IAuthorizationService _authorizationService;

    public OrderHub(IOrderService orderService, IAuthorizationService authorizationService)
    {
        _orderService = orderService;
        _authorizationService = authorizationService;
    }

    public static string OrderGroup(int orderId) => $"order:{orderId}";

    public async Task Watch(int orderId)
    {
        var orderResult = _orderService.GetEntityById(orderId);
        if (!orderResult.IsSuccess)
        {
            throw new HubException("Order not found.");
        }

        var auth = await _authorizationService.AuthorizeAsync(
            Context.User!, orderResult.Value!, "CanReadOrder");

        if (!auth.Succeeded)
        {
            throw new HubException("You do not have permission to watch this order.");
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, OrderGroup(orderId));
    }
}