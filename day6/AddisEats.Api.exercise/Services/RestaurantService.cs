using AddisEats.Api.Data;
using AddisEats.Api.Dtos;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class RestaurantService : IRestaurantService
{
    private static readonly List<Restaurant> _restaurants = RestaurantSeed.GetRestaurants();

   public IReadOnlyList<RestaurantDto> Search(RestaurantQuery query)
{
    IEnumerable<Restaurant> results = _restaurants;

    if (!string.IsNullOrWhiteSpace(query.Area))
    {
        results = results.Where(r =>
            r.Area.Equals(query.Area.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    if (query.MaxFeeEtb.HasValue)
    {
        results = results.Where(r => r.DeliveryFeeEtb <= query.MaxFeeEtb.Value);
    }

    var page = query.Page < 1 ? 1 : query.Page;
    var limit = query.Limit < 1 ? 10 : query.Limit;

    return results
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