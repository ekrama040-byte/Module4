using AddisEats.Api.Data;
using AddisEats.Api.Dtos;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class RestaurantService : IRestaurantService
{
    private static readonly List<Restaurant> _restaurants = RestaurantSeed.GetRestaurants();

    public PagedResponse<RestaurantDto> Search(RestaurantQuery query)
    {
        IEnumerable<Restaurant> results = _restaurants;

        if (!string.IsNullOrWhiteSpace(query.Area))
        {
            results = results.Where(r =>
                r.Area.Equals(query.Area.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        if (query.Areas is { Count: > 0 })
        {
            var areaSet = query.Areas
                .Where(a => !string.IsNullOrWhiteSpace(a))
                .Select(a => a.Trim())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            if (areaSet.Count > 0)
            {
                results = results.Where(r => areaSet.Contains(r.Area));
            }
        }

        if (query.MaxFeeEtb.HasValue)
        {
            results = results.Where(r => r.DeliveryFeeEtb <= query.MaxFeeEtb.Value);
        }

        var page = query.Page < 1 ? 1 : query.Page;
        var limit = query.Limit < 1 ? 10 : query.Limit;

        var filtered = results.ToList();
        var items = filtered
            .Skip((page - 1) * limit)
            .Take(limit)
            .Select(r => r.ToDto())
            .ToList();

        return new PagedResponse<RestaurantDto>(items, filtered.Count, page, limit);
    }

    public RestaurantDto? GetById(int id)
    {
        var restaurant = _restaurants.FirstOrDefault(r => r.Id == id);
        return restaurant?.ToDto();
    }

    public PagedResponse<MenuItemDto>? GetMenuByRestaurantId(int id)
    {
        var restaurant = _restaurants.FirstOrDefault(r => r.Id == id);
        if (restaurant is null)
        {
            return null;
        }

        var items = restaurant.Menu
            .Select(item => item.ToDto())
            .ToList();

        return new PagedResponse<MenuItemDto>(items, items.Count, 1, items.Count == 0 ? 10 : items.Count);
    }
}