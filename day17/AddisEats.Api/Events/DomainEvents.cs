using System.Threading.Channels;
using AddisEats.Api.Models;

namespace AddisEats.Api.Events;

public record OrderPlacedEvent(
    int OrderId,
    int CustomerId,
    string CustomerName,
    string CustomerEmail,
    string CustomerPhone,
    int RestaurantId,
    string RestaurantName,
    string RestaurantEmail,
    decimal TotalEtb,
    DateTime CreatedAtUtc
);

public record OrderStatusChangedEvent(
    int OrderId,
    int CustomerId,
    string CustomerName,
    string CustomerEmail,
    string CustomerPhone,
    OrderStatus NewStatus,
    DateTime ChangedAtUtc
);

public record PromotionalOfferEvent(
    int CampaignId,
    int CustomerId,
    string CustomerName,
    string CustomerEmail,
    string CustomerPhone,
    string OfferHeadline,
    DateTime SentAtUtc
);

public interface IDomainEventBus
{
    ValueTask PublishAsync<TEvent>(TEvent evt, CancellationToken ct = default) where TEvent : notnull;
    IAsyncEnumerable<object> ReadAllAsync(CancellationToken ct = default);
}

public class InMemoryDomainEventBus : IDomainEventBus
{
    private readonly Channel<object> _channel = Channel.CreateUnbounded<object>();

    public ValueTask PublishAsync<TEvent>(TEvent evt, CancellationToken ct = default) where TEvent : notnull =>
        _channel.Writer.WriteAsync(evt, ct);

    public IAsyncEnumerable<object> ReadAllAsync(CancellationToken ct = default) =>
        _channel.Reader.ReadAllAsync(ct);
}
public record ComplaintSubmittedEvent(int ComplaintId, int OrderId, string Text);