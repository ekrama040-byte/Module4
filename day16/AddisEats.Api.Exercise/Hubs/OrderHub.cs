using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AddisEats.Api.Hubs;

[Authorize]
public class OrderHub : Hub
{
}