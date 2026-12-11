using System.Globalization;
using System.Net;

namespace AddisEats.Api.Notifications;

public static class OrderConfirmationTemplate
{
    private static readonly TimeZoneInfo AddisTimeZone =
        TimeZoneInfo.FindSystemTimeZoneById("Africa/Addis_Ababa");

    public static (string Subject, string HtmlBody, string PlainTextBody) Render(
        int orderId,
        string customerName,
        string restaurantName,
        decimal totalEtb,
        DateTime createdAtUtc)
    {
        var formattedTotal = $"ETB {totalEtb.ToString("N2", CultureInfo.InvariantCulture)}";
        var addisTime = TimeZoneInfo.ConvertTimeFromUtc(
            DateTime.SpecifyKind(createdAtUtc, DateTimeKind.Utc),
            AddisTimeZone);
        var formattedTime = $"{addisTime:yyyy-MM-dd HH:mm} EAT";

        // HTML-encode all untrusted user/entity strings before placing into HTML (Exercise 4)
        var safeCustomer = WebUtility.HtmlEncode(customerName);
        var safeRestaurant = WebUtility.HtmlEncode(restaurantName);

        var subject = $"Addis Eats — Order #{orderId} Confirmed";

        var plainText = $"""
            Hello {customerName},

            Your order #{orderId} from {restaurantName} has been confirmed.
            Total: {formattedTotal}
            Placed on: {formattedTime}

            Thank you for ordering with Addis Eats.
            """;

        var html = $"""
            <!DOCTYPE html>
            <html>
            <body>
              <h2>Order #{orderId} Confirmed</h2>
              <p>Hello {safeCustomer},</p>
              <p>Your order from <strong>{safeRestaurant}</strong> has been confirmed.</p>
              <ul>
                <li><strong>Total:</strong> {formattedTotal}</li>
                <li><strong>Placed on:</strong> {formattedTime}</li>
              </ul>
              <p>Thank you for ordering with Addis Eats.</p>
            </body>
            </html>
            """;

        return (subject, html, plainText);
    }
}