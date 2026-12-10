using AddisEats.Api.Dtos;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public interface IOrderService
{
    OrderDto? GetById(int id);
    OrderDto Create(CreateOrderRequest request);
    OrderDto? UpdateStatus(int id, OrderStatus status);
}