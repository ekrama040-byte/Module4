using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Models;
using AddisEats.Api.Validation;

namespace AddisEats.Api.Dtos;

/// <summary>Single line item in an order request.</summary>
public class OrderItemRequest
{
    /// <example>101</example>
    [Range(1, int.MaxValue, ErrorMessage = "MenuItemId must be a positive integer.")]
    public int MenuItemId { get; set; }

    /// <example>2</example>
    [Range(1, 50, ErrorMessage = "Quantity must be between 1 and 50.")]
    public int Quantity { get; set; }
}

/// <summary>Request payload for placing a new Addis Eats order.</summary>
public class CreateOrderRequest : IValidatableObject
{
    /// <example>1</example>
    [Range(1, int.MaxValue, ErrorMessage = "RestaurantId must be a positive integer.")]
    public int RestaurantId { get; set; }

    /// <example>Ekram Ahmed</example>
    [Required(ErrorMessage = "CustomerName is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "CustomerName must be between 2 and 100 characters.")]
    public string CustomerName { get; set; } = string.Empty;

    /// <example>+251911223344</example>
    [Required(ErrorMessage = "CustomerPhone is required.")]
    [EthiopianMobile]
    public string CustomerPhone { get; set; } = string.Empty;

    [Required(ErrorMessage = "At least one order item is required.")]
    [MinLength(1, ErrorMessage = "Order must contain at least 1 item.")]
    public List<OrderItemRequest> Items { get; set; } = [];

    /// <example>TeleBirr</example>
    [Required(ErrorMessage = "PaymentMethod is required.")]
    public string PaymentMethod { get; set; } = "Cash";

    /// <example>0911223344</example>
    [EthiopianMobile]
    public string? TeleBirrPhone { get; set; }

    /// <example>Near Bole Medhanialem, call at the main gate</example>
    [StringLength(250, ErrorMessage = "DeliveryNotes cannot exceed 250 characters.")]
    public string? DeliveryNotes { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (PaymentMethod.Equals("TeleBirr", StringComparison.OrdinalIgnoreCase) &&
            string.IsNullOrWhiteSpace(TeleBirrPhone))
        {
            yield return new ValidationResult(
                "TeleBirrPhone is required when PaymentMethod is TeleBirr.",
                [nameof(TeleBirrPhone)]);
        }
    }
}

/// <summary>Request payload for updating an order's lifecycle status.</summary>
public class UpdateOrderStatusRequest
{
    /// <example>Confirmed</example>
    [Required(ErrorMessage = "Status is required.")]
    [EnumDataType(typeof(OrderStatus), ErrorMessage = "Status must be a valid OrderStatus value.")]
    public OrderStatus? Status { get; set; }
}

/// <summary>Order representation returned by the API.</summary>
public record OrderDto(
    /// <example>1</example>
    int Id,
    /// <example>1</example>
    int RestaurantId,
    /// <example>Ekram Ahmed</example>
    string CustomerName,
    /// <example>+251911223344</example>
    string CustomerPhone,
    /// <example>650.00</example>
    decimal TotalEtb,
    /// <example>Pending</example>
    OrderStatus Status,
    /// <example>Near Bole Medhanialem, call at the main gate</example>
    string? DeliveryNotes,
    /// <example>2026-12-11T09:00:00Z</example>
    DateTime CreatedAtUtc
);

public static class OrderMappings
{
    public static OrderDto ToDto(this Order order) =>
        new(
            order.Id,
            order.RestaurantId,
            order.CustomerName,
            order.CustomerPhone,
            order.TotalEtb,
            order.Status,
            order.DeliveryNotes,
            order.CreatedAtUtc
        );
}