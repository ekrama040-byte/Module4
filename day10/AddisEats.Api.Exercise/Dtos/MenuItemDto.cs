using AddisEats.Api.Models;

namespace AddisEats.Api.Dtos;

/// <summary>Single menu item belonging to a restaurant.</summary>
public record MenuItemDto(
    /// <example>101</example>
    int Id,
    /// <example>Beyaynetu</example>
    string Name,
    /// <example>Fasting</example>
    string Category,
    /// <example>280.00</example>
    decimal PriceEtb,
    /// <example>true</example>
    bool IsFasting
);

public static class MenuItemMappings
{
    public static MenuItemDto ToDto(this MenuItem item) =>
        new(item.Id, item.Name, item.Category, item.PriceEtb, item.IsFasting);
}