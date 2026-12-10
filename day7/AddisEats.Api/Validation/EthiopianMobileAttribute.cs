using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace AddisEats.Api.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public partial class EthiopianMobileAttribute : ValidationAttribute
{
    [GeneratedRegex(@"^(?:(?:\+251|0)(?:9|7)\d{8})$")]
    private static partial Regex MobileRegex();

    public EthiopianMobileAttribute()
    {
        ErrorMessage = "Phone number must be a valid Ethiopian mobile number (09..., 07..., +2519..., or +2517...).";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
        {
            return ValidationResult.Success; // Let [Required] handle nulls
        }

        if (value is string phone && MobileRegex().IsMatch(phone.Trim()))
        {
            return ValidationResult.Success;
        }

        return new ValidationResult(ErrorMessage);
    }
}