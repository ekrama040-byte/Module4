using AddisEats.Api.Models;

namespace AddisEats.Api.Dtos;

/// <summary>Minimal real-time change payload pushed over SignalR (no entity, token, or PII).</summary>
public record OrderStatusChangedDto(
    int OrderId,
    OrderStatus Status,
    DateTime ChangedAtUtc
);