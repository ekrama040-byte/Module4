using AddisEats.Api.Errors;
using AddisEats.Api.Models;

namespace AddisEats.Api.Ai;

public interface IAiClient
{
    Task<Result<ComplaintClassification>> ClassifyComplaintAsync(string complaintText, CancellationToken ct = default);
}