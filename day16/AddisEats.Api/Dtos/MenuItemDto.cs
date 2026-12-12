using AddisEats.Api.Models;
using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Validation;

namespace AddisEats.Api.Dtos;

public record MenuItemDto(
    int Id,
    string Name,
    string Category,
    decimal PriceEtb,
    bool IsFasting
);

public static class MenuItemMappings
{
    public static MenuItemDto ToDto(this MenuItem item) =>
        new(
            item.Id,
            item.Name,
            item.Category,
            item.PriceEtb,
            item.IsFasting
        );
}
public class CreateMenuItemRequest
{
    /// <example>Tibs Firfir</example>
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    /// <example>Meat</example>
    [Required(ErrorMessage = "Category is required.")]
    [StringLength(50, MinimumLength = 2)]
    public string Category { get; set; } = string.Empty;

    /// <example>390.00</example>
    [EtbAmount]
    public decimal PriceEtb { get; set; }

    /// <example>false</example>
    public bool IsFasting { get; set; }
}