using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Models;
using AddisEats.Api.Validation;

namespace AddisEats.Api.Dtos;

public class OrderItemRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "MenuItemId must be a positive integer.")]
    public int MenuItemId { get; set; }

    [Range(1, 50, ErrorMessage = "Quantity must be between 1 and 50.")]
    public int Quantity { get; set; }
}

public class CreateOrderRequest : IValidatableObject
{
    [Range(1, int.MaxValue, ErrorMessage = "RestaurantId must be a positive integer.")]
    public int RestaurantId { get; set; }

    [Required(ErrorMessage = "CustomerName is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "CustomerName must be between 2 and 100 characters.")]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "CustomerPhone is required.")]
    [EthiopianMobile]
    public string CustomerPhone { get; set; } = string.Empty;

    [Required(ErrorMessage = "At least one order item is required.")]
    [MinLength(1, ErrorMessage = "Order must contain at least 1 item.")]
    public List<OrderItemRequest> Items { get; set; } = [];

    [Required(ErrorMessage = "PaymentMethod is required.")]
    public string PaymentMethod { get; set; } = "Cash";

    [EthiopianMobile]
    public string? TeleBirrPhone { get; set; }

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

public class UpdateOrderStatusRequest
{
    [Required(ErrorMessage = "Status is required.")]
    [EnumDataType(typeof(OrderStatus), ErrorMessage = "Status must be a valid OrderStatus value.")]
    public OrderStatus? Status { get; set; }
}

public record OrderDto(
    int Id,
    int RestaurantId,
    string CustomerName,
    string CustomerPhone,
    decimal TotalEtb,
    OrderStatus Status,
    string? DeliveryNotes,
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