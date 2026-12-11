using AddisEats.Api.Models;

namespace AddisEats.Api.Dtos;

public record OrderStatusUpdateDto(
    int OrderId,
    OrderStatus Status,
    DateTime UpdatedAtUtc
);