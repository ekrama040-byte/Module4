using AddisEats.Api.Dtos;
using AddisEats.Api.Errors;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public interface IRestaurantService
{
    PagedResponse<RestaurantDto> Search(RestaurantQuery query);
    Result<RestaurantDto> GetById(int id);
    Result<PagedResponse<MenuItemDto>> GetMenuByRestaurantId(int id, int page = 1, int limit = 10);
    Restaurant? GetEntityById(int id);
}