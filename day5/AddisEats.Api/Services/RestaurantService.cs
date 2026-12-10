using AddisEats.Api.Data;
using AddisEats.Api.Dtos;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class RestaurantService : IRestaurantService
{
    private static readonly List<Restaurant> _restaurants = RestaurantSeed.GetRestaurants();

    public IReadOnlyList<RestaurantDto> Search(string? area, int page, int limit)
    {
        IEnumerable<Restaurant> query = _restaurants;

        if (!string.IsNullOrWhiteSpace(area))
        {
            query = query.Where(r =>
                r.Area.Equals(area.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        return query
            .Skip((page - 1) * limit)
            .Take(limit)
            .Select(r => r.ToDto())
            .ToList();
    }

    public RestaurantDto? GetById(int id)
    {
        var restaurant = _restaurants.FirstOrDefault(r => r.Id == id);
        return restaurant?.ToDto();
    }

    public IReadOnlyList<MenuItemDto>? GetMenuByRestaurantId(int id)
    {
        var restaurant = _restaurants.FirstOrDefault(r => r.Id == id);
        if (restaurant is null)
        {
            return null;
        }

        return restaurant.Menu
            .Select(item => item.ToDto())
            .ToList();
    }
}