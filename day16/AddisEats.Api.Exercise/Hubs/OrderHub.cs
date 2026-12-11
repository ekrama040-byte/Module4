using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AddisEats.Api.Hubs;

[Authorize]
public class OrderHub : Hub
{
    public static string OrderGroup(int orderId) => $"order:{orderId}";

    public async Task Watch(int orderId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, OrderGroup(orderId));
    }
}