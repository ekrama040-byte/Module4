using AddisEats.Api.Dtos;
using AddisEats.Api.Events;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class ComplaintService : IComplaintService
{
    private static readonly object _lock = new();
    private static readonly List<Complaint> _complaints = [];
    private static int _nextId = 1;

    private readonly IDomainEventBus _eventBus;

    public ComplaintService(IDomainEventBus eventBus)
    {
        _eventBus = eventBus;
    }

    public async Task<ComplaintDto> CreateAsync(
        int orderId, int customerId, CreateComplaintRequest request, CancellationToken ct = default)
    {
        Complaint complaint;
        lock (_lock)
        {
            complaint = new Complaint
            {
                Id = _nextId++,
                OrderId = orderId,
                CustomerId = customerId,
                Text = request.Text.Trim(),
                Category = ComplaintCategory.Other,
                Queue = "default-review",
                CreatedAtUtc = DateTime.UtcNow
            };
            _complaints.Add(complaint);
        }

        // Non-blocking: classification runs in the background worker
        await _eventBus.PublishAsync(new ComplaintSubmittedEvent(complaint.Id, complaint.OrderId, complaint.Text), ct);

        return ToDto(complaint);
    }

    public ComplaintDto? GetById(int id)
    {
        lock (_lock)
        {
            var c = _complaints.FirstOrDefault(x => x.Id == id);
            return c is null ? null : ToDto(c);
        }
    }

    public void ApplyClassification(int complaintId, ComplaintClassification classification, string queue)
    {
        lock (_lock)
        {
            var c = _complaints.FirstOrDefault(x => x.Id == complaintId);
            if (c is null) return;
            c.Category = classification.Category;
            c.Confidence = classification.Confidence;
            c.Queue = queue;
        }
    }

    private static ComplaintDto ToDto(Complaint c) =>
        new(c.Id, c.OrderId, c.Text, c.Category, c.Queue, c.CreatedAtUtc);
}