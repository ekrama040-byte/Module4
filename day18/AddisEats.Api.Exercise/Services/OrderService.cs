using AddisEats.Api.Dtos;
using AddisEats.Api.Errors;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;
public class OrderService : IOrderService
{
    private static readonly object _lock = new();
    private static readonly List<Order> _orders = [];
    private static int _nextId = 1;
    private readonly ILogger<OrderService> _logger;

    private readonly IRestaurantService _restaurantService;

    public OrderService(IRestaurantService restaurantService)
    {
        _restaurantService = restaurantService;
        _restaurantService = restaurantService;
        _logger = logger;
    }

    public Result<OrderDto> GetById(int id)
    {
        lock (_lock)
        {
            var order = _orders.FirstOrDefault(o => o.Id == id);
            if (order is null)
            {
                return Result<OrderDto>.Failure(new Error(
                    "ORDER_NOT_FOUND",
                    StatusCodes.Status404NotFound,
                    "Order not found",
                    $"Order {id} was not found."));
            }

            return Result<OrderDto>.Success(order.ToDto());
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
                $"Restaurant {request.RestaurantId} has no menu items available."));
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

        var computedTotalEtb = subtotalEtb + restaurant.DeliveryFeeEtb;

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

    public Result<OrderDto> UpdateStatus(int id, OrderStatus status)
    {
        lock (_lock)
        {
            var order = _orders.FirstOrDefault(o => o.Id == id);
            if (order is null)
            {
                return Result<OrderDto>.Failure(new Error(
                    "ORDER_NOT_FOUND",
                    StatusCodes.Status404NotFound,
                    "Order not found",
                    $"Order {id} was not found."));
            }

            if (order.Status == OrderStatus.Delivered && status == OrderStatus.Cancelled)
            {
                return Result<OrderDto>.Failure(new Error(
                    "INVALID_ORDER_STATUS_TRANSITION",
                    StatusCodes.Status409Conflict,
                    "Invalid order status transition",
                    "Cannot cancel an order that has already been delivered."));
            }

            order.Status = status;
            return Result<OrderDto>.Success(order.ToDto());
        }
    }

    public Result<bool> Delete(int id)
    {
        lock (_lock)
        {
            var order = _orders.FirstOrDefault(o => o.Id == id);
            if (order is null)
            {
                return Result<bool>.Failure(new Error(
                    "ORDER_NOT_FOUND",
                    StatusCodes.Status404NotFound,
                    "Order not found",
                    $"Order {id} was not found."));
            }

            _orders.Remove(order);
            return Result<bool>.Success(true);
        }
    }

_logger.LogInformation(
    "Order {OrderId} placed for Restaurant {RestaurantId} with TotalEtb {TotalEtb} and {ItemCount} items",
    order.Id, order.RestaurantId, order.TotalEtb, request.Items.Count);

_logger.LogWarning(
    "Rejected status transition for Order {OrderId} from {CurrentStatus} to {RequestedStatus}",
    order.Id, order.Status, status);

}