using System.Text.RegularExpressions;

namespace AddisEats.Api.Ai;

public static partial class ComplaintPiiSanitizer
{
    // Matches Ethiopian (+2519/7..., 09/07...) and generic 9-15 digit phone numbers
    [GeneratedRegex(@"(?:\+251|0)(?:9|7)\d{8}|\+?\d[\d\s\-]{8,14}\d")]
    private static partial Regex PhoneRegex();

    public static string StripPhoneNumbers(string input) =>
        PhoneRegex().Replace(input, "[REDACTED_PHONE]");
}