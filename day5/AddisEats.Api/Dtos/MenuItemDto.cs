using AddisEats.Api.Models;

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