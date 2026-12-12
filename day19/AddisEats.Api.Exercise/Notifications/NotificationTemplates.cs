using System.Globalization;
using System.Net;
using AddisEats.Api.Models;

namespace AddisEats.Api.Notifications;

public static class NotificationTemplates
{
    private static readonly TimeZoneInfo AddisTimeZone =
        TimeZoneInfo.FindSystemTimeZoneById("Africa/Addis_Ababa");

    private static string FormatEtb(decimal amount) =>
        $"ETB {amount.ToString("N2", CultureInfo.InvariantCulture)}";

    private static string FormatAddisTime(DateTime utc) =>
        $"{TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), AddisTimeZone):yyyy-MM-dd HH:mm} EAT";

    public static (string Subject, string Html, string Text) OrderConfirmed(
        int orderId, string customerName, string restaurantName, decimal totalEtb, DateTime createdAtUtc)
    {
        var total = FormatEtb(totalEtb);
        var time = FormatAddisTime(createdAtUtc);
        var safeCustomer = WebUtility.HtmlEncode(customerName);
        var safeRestaurant = WebUtility.HtmlEncode(restaurantName);

        // No name, amount, or area in subject line
        var subject = $"Addis Eats - Order #{orderId} Confirmed";
        var text = $"Hello {customerName},\n\nYour order #{orderId} from {restaurantName} is confirmed.\nTotal: {total}\nPlaced on: {time}\n\nThank you for ordering with Addis Eats.";
        var html = $"<!DOCTYPE html><html><body><h2>Order #{orderId} Confirmed</h2><p>Hello {safeCustomer},</p><p>Your order #{orderId} from <strong>{safeRestaurant}</strong> is confirmed.</p><p>Total: {total}<br/>Placed on: {time}</p><p>Thank you for ordering with Addis Eats.</p></body></html>";

        return (subject, html, text);
    }

    public static (string Subject, string Html, string Text) RestaurantNewOrder(
        int orderId, string restaurantName, decimal totalEtb, DateTime createdAtUtc)
    {
        var total = FormatEtb(totalEtb);
        var time = FormatAddisTime(createdAtUtc);
        var safeRestaurant = WebUtility.HtmlEncode(restaurantName);

        var subject = $"Addis Eats - New Order #{orderId} Received";
        var text = $"Hello {restaurantName},\n\nYou have received a new order #{orderId}.\nTotal: {total}\nPlaced on: {time}\n\nPlease begin preparation.";
        var html = $"<!DOCTYPE html><html><body><h2>New Order #{orderId} Received</h2><p>Hello {safeRestaurant},</p><p>You have received a new order #{orderId}.</p><p>Total: {total}<br/>Placed on: {time}</p><p>Please begin preparation.</p></body></html>";

        return (subject, html, text);
    }

    public static (string Subject, string Html, string Text) OrderStatusUpdated(
        int orderId, string customerName, OrderStatus status, DateTime changedAtUtc)
    {
        var time = FormatAddisTime(changedAtUtc);
        var safeCustomer = WebUtility.HtmlEncode(customerName);
        var safeStatus = WebUtility.HtmlEncode(status.ToString());

        var subject = $"Addis Eats - Order #{orderId} Status Update";
        var text = $"Hello {customerName},\n\nYour order #{orderId} is now {status}.\nUpdated at: {time}";
        var html = $"<!DOCTYPE html><html><body><h2>Order #{orderId} Status Update</h2><p>Hello {safeCustomer},</p><p>Your order #{orderId} is now <strong>{safeStatus}</strong>.</p><p>Updated at: {time}</p></body></html>";

        return (subject, html, text);
    }
}