using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AddisEats.Api.Hubs;

[Authorize]
public class OrderHub : Hub
{
    private readonly IOrderService _orderService;
    private readonly IAuthorizationService _authorizationService;
    private readonly ILogger<OrderHub> _logger;

    public OrderHub(
        IOrderService orderService,
        IAuthorizationService authorizationService,
        ILogger<OrderHub> logger)
    {
        _orderService = orderService;
        _authorizationService = authorizationService;
        _logger = logger;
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
            _logger.LogWarning(
                "Refused OrderHub.Watch for OrderId={OrderId} ConnectionId={ConnectionId}",
                orderId, Context.ConnectionId);
            throw new HubException("You do not have permission to watch this order.");
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, OrderGroup(orderId));
        _logger.LogInformation(
            "ConnectionId={ConnectionId} joined group {Group}",
            Context.ConnectionId, OrderGroup(orderId));
    }

    public async Task Unwatch(int orderId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, OrderGroup(orderId));
    }
}