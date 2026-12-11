private const int DefaultLimit = 10;
private const int MaxLimit = 50;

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
    var limit = query.Limit < 1 ? DefaultLimit : Math.Min(query.Limit, MaxLimit);

    var filtered = results.ToList();
    var items = filtered
        .Skip((page - 1) * limit)
        .Take(limit)
        .Select(r => r.ToDto())
        .ToList();

    return new PagedResponse<RestaurantDto>(items, filtered.Count, page, limit);
}


public Result<PagedResponse<MenuItemDto>> GetMenuByRestaurantId(int id, int page = 1, int limit = DefaultLimit)
{
    var restaurant = _restaurants.FirstOrDefault(r => r.Id == id);
    
    if (restaurant is null)
    {
        return Result<PagedResponse<MenuItemDto>>.Failure(new Error(
            "RESTAURANT_NOT_FOUND",
            StatusCodes.Status404NotFound,
            "Restaurant not found",
            $"Restaurant {id} was not found."));
    }

    var safePage = page < 1 ? 1 : page;
    var safeLimit = limit < 1 ? DefaultLimit : Math.Min(limit, MaxLimit);

    var items = restaurant.Menu
        .Skip((safePage - 1) * safeLimit)
        .Take(safeLimit)
        .Select(item => item.ToDto())
        .ToList();

    return Result<PagedResponse<MenuItemDto>>.Success(
        new PagedResponse<MenuItemDto>(items, restaurant.Menu.Count, safePage, safeLimit));
}
private readonly ILogger<RestaurantService> _logger;

public RestaurantService(ILogger<RestaurantService> logger)
{
    _logger = logger;
}

// Inside Search:
_logger.LogDebug(
    "Searching restaurants with Area={Area}, MaxFeeEtb={MaxFeeEtb}, Page={Page}, Limit={Limit}",
    query.Area, query.MaxFeeEtb, page, limit);

// Inside GetById (not found):
_logger.LogWarning("Restaurant {RestaurantId} was not found", id);