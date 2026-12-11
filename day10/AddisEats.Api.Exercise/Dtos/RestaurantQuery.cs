using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Validation;

namespace AddisEats.Api.Dtos;

/// <summary>Query parameters for filtering and paginating restaurants.</summary>
public class RestaurantQuery
{
    /// <example>Bole</example>
    [StringLength(50, ErrorMessage = "Area cannot exceed 50 characters.")]
    public string? Area { get; set; }

    /// <example>["Bole", "Piassa"]</example>
    public List<string>? Areas { get; set; }

    /// <example>90.00</example>
    [EtbAmount]
    public decimal? MaxFeeEtb { get; set; }

    /// <example>1</example>
    [Range(1, 1000, ErrorMessage = "Page must be between 1 and 1000.")]
    public int Page { get; set; } = 1;

    /// <example>10</example>
    [Range(1, 50, ErrorMessage = "Limit must be between 1 and 50.")]
    public int Limit { get; set; } = 10;
}