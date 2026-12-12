using AddisEats.Api.Dtos;
using AddisEats.Api.Events;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public interface IComplaintService
{
    Task<ComplaintDto> CreateAsync(int orderId, int customerId, CreateComplaintRequest request, CancellationToken ct = default);
    ComplaintDto? GetById(int id);
    void ApplyClassification(int complaintId, ComplaintClassification classification, string queue);
}