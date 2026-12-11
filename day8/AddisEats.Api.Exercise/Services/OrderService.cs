using AddisEats.Api.Dtos;
using AddisEats.Api.Errors;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class OrderService : IOrderService
{
    private static readonly object _lock = new();
    private static readonly List<Order> _orders = [];
    private static int _nextId = 1;

    private readonly IRestaurantService _restaurantService;

    public OrderService(IRestaurantService restaurantService)
    {
        _restaurantService = restaurantService;
    }

    public OrderDto? GetById(int id)
    {
        lock (_lock)
        {
            return _orders.FirstOrDefault(o => o.Id == id)?.ToDto();
        }
    }

    public Result<Order> Place(CreateOrderRequest request)
    {
        var restaurant = _restaurantService.GetEntityById(request.RestaurantId);
        if (restaurant is null)
        {
            return Result<Order>.Failure(new Error(
                "UNKNOWN_RESTAURANT_REFERENCE",
                StatusCodes.Status400BadRequest,
                "Unknown restaurant",
                $"Restaurant {request.RestaurantId} does not exist."));
        }

        if (restaurant.Menu.Count == 0)
        {
            return Result<Order>.Failure(new Error(
                "RESTAURANT_MENU_EMPTY",
                StatusCodes.Status409Conflict,
                "Restaurant menu is empty",
                $"Restaurant {request.RestaurantId} currently has no menu items available to order."));
        }

        decimal subtotalEtb = 0m;
        foreach (var reqItem in request.Items)
        {
            var menuItem = restaurant.Menu.FirstOrDefault(m => m.Id == reqItem.MenuItemId);
            if (menuItem is null)
            {
                return Result<Order>.Failure(new Error(
                    "MENU_ITEM_NOT_FOUND",
                    StatusCodes.Status404NotFound,
                    "Menu item not found",
                    $"Menu item {reqItem.MenuItemId} does not exist at restaurant {request.RestaurantId}."));
            }

            subtotalEtb += menuItem.PriceEtb * reqItem.Quantity;
        }

        var computedTotalEtb = subtotalEtb + restaurant.DeliveryFeeEtb + (request.TipEtb ?? 0m);

        lock (_lock)
        {
            var order = new Order
            {
                Id = _nextId++,
                RestaurantId = request.RestaurantId,
                CustomerName = request.CustomerName.Trim(),
                CustomerPhone = request.CustomerPhone.Trim(),
                TotalEtb = computedTotalEtb,
                Status = OrderStatus.Pending,
                DeliveryNotes = string.IsNullOrWhiteSpace(request.DeliveryNotes)
                    ? null
                    : request.DeliveryNotes.Trim(),
                CreatedAtUtc = DateTime.UtcNow
            };

            _orders.Add(order);
            return Result<Order>.Success(order);
        }
    }

    public (OrderDto? Order, bool Conflict) UpdateStatus(int id, OrderStatus status)
    {
        lock (_lock)
        {
            var order = _orders.FirstOrDefault(o => o.Id == id);
            if (order is null)
            {
                return (null, false);
            }

            if (order.Status == OrderStatus.Delivered && status == OrderStatus.Cancelled)
            {
                return (null, true);
            }

            order.Status = status;
            return (order.ToDto(), false);
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var order = _orders.FirstOrDefault(o => o.Id == id);
            if (order is null)
            {
                return false;
            }

            _orders.Remove(order);
            return true;
        }
    }
}