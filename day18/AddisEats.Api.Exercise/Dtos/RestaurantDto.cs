using AddisEats.Api.Models;

namespace AddisEats.Api.Dtos;

public record RestaurantDto(
    int Id,
    string Name,
    string Area,
    string Cuisine,
    decimal DeliveryFeeEtb,
    int EstimatedMinutes
);

public static class RestaurantMappings
{
    public static RestaurantDto ToDto(this Restaurant r) =>
        new(
            r.Id,
            r.Name,
            r.Area,
            r.Cuisine,
            r.DeliveryFeeEtb,
            r.EstimatedMinutes
        );
}