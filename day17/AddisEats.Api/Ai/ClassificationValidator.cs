using System.Text.Json;
using AddisEats.Api.Errors;
using AddisEats.Api.Models;

namespace AddisEats.Api.Ai;

public static class ClassificationValidator
{
    public static Result<ComplaintClassification> Validate(string? rawResponse)
    {
        if (string.IsNullOrWhiteSpace(rawResponse))
        {
            return Fail("Empty response from AI model.");
        }

        var trimmed = rawResponse.Trim();

        // Step 1: Must be a raw JSON object (no markdown fences or prose)
        if (!trimmed.StartsWith('{') || !trimmed.EndsWith('}') || trimmed.Contains("```"))
        {
            return Fail("Response must be a raw JSON object with no code fences or prose.");
        }

        // Step 2: Must parse as valid JSON with required properties
        JsonDocument doc;
        try
        {
            doc = JsonDocument.Parse(trimmed);
        }
        catch (JsonException)
        {
            return Fail("Response is not valid JSON.");
        }

        using (doc)
        {
            var root = doc.RootElement;
            if (!root.TryGetProperty("category", out var catProp) ||
                !root.TryGetProperty("confidence", out var confProp) ||
                !root.TryGetProperty("summary", out var sumProp))
            {
                return Fail("JSON is missing required fields (category, confidence, summary).");
            }

            // Step 3: Category must be one of the 6 allowed enum values
            var categoryText = catProp.GetString();
            if (string.IsNullOrWhiteSpace(categoryText) ||
                !Enum.TryParse<ComplaintCategory>(categoryText, ignoreCase: false, out var category))
            {
                return Fail($"Invented or unsupported category: '{categoryText}'.");
            }

            // Step 4: Confidence in [0.0, 1.0] and bounded non-empty summary
            if (!confProp.TryGetDouble(out var confidence) || confidence < 0.0 || confidence > 1.0)
            {
                return Fail("Confidence is outside the valid 0.0 to 1.0 range.");
            }

            var summary = sumProp.GetString()?.Trim();
            if (string.IsNullOrWhiteSpace(summary) || summary.Length > 200)
            {
                return Fail("Summary must be non-empty and at most 200 characters.");
            }

            return Result<ComplaintClassification>.Success(
                new ComplaintClassification(category, confidence, summary));
        }
    }

    public static ComplaintClassification FallbackOther() =>
        new(ComplaintCategory.Other, 0.0, "Routed to default manual review queue.");

    private static Result<ComplaintClassification> Fail(string detail) =>
        Result<ComplaintClassification>.Failure(new Error(
            "AI_INVALID_OUTPUT", StatusCodes.Status502BadGateway, "Invalid AI output", detail));
}