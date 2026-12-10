using AddisEats.Api.Dtos;

namespace AddisEats.Api.Services;

public interface IRestaurantService
{
    PagedResponse<RestaurantDto> Search(RestaurantQuery query);
    RestaurantDto? GetById(int id);
    PagedResponse<MenuItemDto>? GetMenuByRestaurantId(int id);
}