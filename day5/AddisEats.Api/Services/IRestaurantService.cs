using AddisEats.Api.Dtos;

namespace AddisEats.Api.Services;

public interface IRestaurantService
{
    IReadOnlyList<RestaurantDto> Search(string? area, int page, int limit);
    RestaurantDto? GetById(int id);
    IReadOnlyList<MenuItemDto>? GetMenuByRestaurantId(int id);
}