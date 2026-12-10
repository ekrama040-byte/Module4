// In IOrderService.cs
public interface IOrderService
{
    OrderDto? GetById(int id);
    OrderDto Create(CreateOrderRequest request);
    (OrderDto? Order, bool Conflict) UpdateStatus(int id, OrderStatus status);
    bool Delete(int id);
}