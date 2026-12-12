using System.Collections.Concurrent;

namespace AddisEats.Api.Models;

public record DeadLetterNotification(
    Guid Id,
    string Channel,
    string IdempotencyKey,
    string Recipient,
    string ErrorMessage,
    int Attempts,
    DateTime FailedAtUtc
);

public interface IDeadLetterStore
{
    void Add(DeadLetterNotification entry);
    IReadOnlyList<DeadLetterNotification> GetAll();
}

public class InMemoryDeadLetterStore : IDeadLetterStore
{
    private readonly ConcurrentBag<DeadLetterNotification> _entries = [];

    public void Add(DeadLetterNotification entry) => _entries.Add(entry);
    public IReadOnlyList<DeadLetterNotification> GetAll() => _entries.ToList();
}