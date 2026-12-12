using System.Text.RegularExpressions;

namespace AddisEats.Api.Ai;

public static partial class ComplaintPiiSanitizer
{
    [GeneratedRegex(@"(?:\+251|0)(?:9|7)\d{8}|\+?\d[\d\s\-]{8,14}\d")]
    private static partial Regex PhoneRegex();

    [GeneratedRegex(@"[A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}")]
    private static partial Regex EmailRegex();

    public static string Sanitize(string input)
    {
        var noPhones = PhoneRegex().Replace(input, "[REDACTED_PHONE]");
        return EmailRegex().Replace(noPhones, "[REDACTED_EMAIL]");
    }
}