using AddisEats.Api.Errors;
using AddisEats.Api.Models;

namespace AddisEats.Api.Ai;

public class FakeAiClient : IAiClient
{
    private readonly ILogger<FakeAiClient> _logger;

    public FakeAiClient(ILogger<FakeAiClient> logger) => _logger = logger;

    public Task<Result<ComplaintClassification>> ClassifyComplaintAsync(
        string complaintText, CancellationToken ct = default)
    {
        _logger.LogInformation("AI feature flag is disabled; routing complaint to default queue via FakeAiClient");
        return Task.FromResult(Result<ComplaintClassification>.Success(
            new ComplaintClassification(ComplaintCategory.Other, 0.0, "AI disabled; queued for manual review.")));
    }
}