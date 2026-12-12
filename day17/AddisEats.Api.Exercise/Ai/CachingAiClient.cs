using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using AddisEats.Api.Errors;
using AddisEats.Api.Models;

namespace AddisEats.Api.Ai;

public class CachingAiClient : IAiClient
{
    private static readonly ConcurrentDictionary<string, ComplaintClassification> _cache = new();
    private readonly IAiClient _inner;
    private readonly ILogger<CachingAiClient> _logger;

    public CachingAiClient(IAiClient inner, ILogger<CachingAiClient> logger)
    {
        _inner = inner;
        _logger = logger;
    }

    public async Task<Result<ComplaintClassification>> ClassifyComplaintAsync(
        string complaintText, CancellationToken ct = default)
    {
        var hash = ComputeSha256(complaintText.Trim().ToLowerInvariant());

        if (_cache.TryGetValue(hash, out var cached))
        {
            _logger.LogInformation("AI cache hit for Hash={Hash}; skipping provider call", hash[..12]);
            return Result<ComplaintClassification>.Success(cached);
        }

        var result = await _inner.ClassifyComplaintAsync(complaintText, ct);
        if (result.IsSuccess)
        {
            _cache.TryAdd(hash, result.Value!);
        }

        return result;
    }

    private static string ComputeSha256(string input) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(input)));
}