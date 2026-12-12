namespace AddisEats.Api.Events;

public record OrderPlacedEvent(
    int OrderId,
    int RestaurantId,
    string RestaurantName,
    string CustomerName,
    string CustomerEmail,
    decimal TotalEtb,
    DateTime CreatedAtUtc
);

public interface IOrderEventHandler
{
    Task HandleAsync(OrderPlacedEvent evt, CancellationToken ct = default);
}