using AddisEats.Api.Dtos;
using AddisEats.Api.Errors;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public interface IOrderService
{
    Result<OrderDto> GetById(int id);
    Result<Order> Place(CreateOrderRequest request);
    Result<OrderDto> UpdateStatus(int id, OrderStatus status);
    Result<bool> Delete(int id);
}