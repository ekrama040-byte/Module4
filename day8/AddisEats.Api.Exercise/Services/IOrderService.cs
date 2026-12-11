using AddisEats.Api.Dtos;
using AddisEats.Api.Errors;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public interface IOrderService
{
    OrderDto? GetById(int id);
    Result<Order> Place(CreateOrderRequest request);
    (OrderDto? Order, bool Conflict) UpdateStatus(int id, OrderStatus status);
    bool Delete(int id);
}