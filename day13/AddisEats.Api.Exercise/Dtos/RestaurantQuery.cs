using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Validation;

namespace AddisEats.Api.Dtos;

public class RestaurantQuery
{
    [StringLength(50, ErrorMessage = "Area cannot exceed 50 characters.")]
    public string? Area { get; set; }

    public List<string>? Areas { get; set; }

    [EtbAmount]
    public decimal? MaxFeeEtb { get; set; }

    [Range(1, 1000, ErrorMessage = "Page must be between 1 and 1000.")]
    public int Page { get; set; } = 1;

    [Range(1, 50, ErrorMessage = "Limit must be between 1 and 50.")]
    public int Limit { get; set; } = 10;
}