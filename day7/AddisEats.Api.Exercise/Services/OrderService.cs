using AddisEats.Api.Dtos;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class OrderService : IOrderService
{
    private static readonly object _lock = new();
    private static readonly List<Order> _orders = [];
    private static int _nextId = 1;

    public OrderDto? GetById(int id)
    {
        lock (_lock)
        {
            return _orders.FirstOrDefault(o => o.Id == id)?.ToDto();
        }
    }

    public OrderDto Create(CreateOrderRequest request)
    {
        lock (_lock)
        {
            var order = new Order
            {
                Id = _nextId++,
                RestaurantId = request.RestaurantId,
                CustomerName = request.CustomerName.Trim(),
                TotalEtb = request.TotalEtb,
                Status = OrderStatus.Pending,
                DeliveryNotes = string.IsNullOrWhiteSpace(request.DeliveryNotes)
                    ? null
                    : request.DeliveryNotes.Trim(),
                CreatedAtUtc = DateTime.UtcNow
            };

            _orders.Add(order);
            return order.ToDto();
        }
    }

    public OrderDto? UpdateStatus(int id, OrderStatus status)
    {
        lock (_lock)
        {
            var order = _orders.FirstOrDefault(o => o.Id == id);
            if (order is null)
            {
                return null;
            }

            order.Status = status;
            return order.ToDto();
        }
    }
}