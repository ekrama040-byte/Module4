using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Models;

namespace AddisEats.Api.Dtos;

public class OrderItemRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "MenuItemId must be a positive integer.")]
    public int MenuItemId { get; set; }

    [Range(1, 50, ErrorMessage = "Quantity must be between 1 and 50.")]
    public int Quantity { get; set; }
}

public class CreateOrderRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "RestaurantId must be a positive integer.")]
    public int RestaurantId { get; set; }

    [Required(ErrorMessage = "CustomerName is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "CustomerName must be between 2 and 100 characters.")]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "CustomerPhone is required.")]
    public string CustomerPhone { get; set; } = string.Empty;

    [Range(typeof(decimal), "1", "100000", ErrorMessage = "TotalEtb must be between 1 and 100,000 ETB.")]
    public decimal TotalEtb { get; set; }

    [Required(ErrorMessage = "At least one order item is required.")]
    [MinLength(1, ErrorMessage = "Order must contain at least 1 item.")]
    public List<OrderItemRequest> Items { get; set; } = [];

    [StringLength(250, ErrorMessage = "DeliveryNotes cannot exceed 250 characters.")]
    public string? DeliveryNotes { get; set; }
}