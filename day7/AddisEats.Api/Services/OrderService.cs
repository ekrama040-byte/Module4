public Result<Order> Place(CreateOrderRequest request)
{
    var restaurant = _restaurantService.GetRestaurantEntityById(request.RestaurantId);
    if (restaurant is null)
    {
        return Result<Order>.Failure(new Error(
            "UNKNOWN_RESTAURANT_REFERENCE",
            StatusCodes.Status400BadRequest,
            "Unknown restaurant",
            $"Restaurant {request.RestaurantId} does not exist."));
    }

    foreach (var reqItem in request.Items)
    {
        if (restaurant.Menu.All(m => m.Id != reqItem.MenuItemId))
        {
            return Result<Order>.Failure(new Error(
                "MENU_ITEM_NOT_FOUND",
                StatusCodes.Status404NotFound,
                "Menu item not found",
                $"Menu item {reqItem.MenuItemId} does not exist at restaurant {request.RestaurantId}."));
        }
    }

    if (request.TotalEtb <= 0m)
    {
        return Result<Order>.Failure(new Error(
            "INVALID_ORDER_TOTAL",
            StatusCodes.Status400BadRequest,
            "Invalid order total",
            "TotalEtb must be greater than 0."));
    }

    lock (_lock)
    {
        var order = new Order
        {
            Id = _nextId++,
            RestaurantId = request.RestaurantId,
            CustomerName = request.CustomerName.Trim(),
            TotalEtb = request.TotalEtb,
            Status = OrderStatus.Pending,
            DeliveryNotes = string.IsNullOrWhiteSpace(request.DeliveryNotes) ? null : request.DeliveryNotes.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        _orders.Add(order);
        return Result<Order>.Success(order);
    }
}