using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public class EtbAmountAttribute : ValidationAttribute
{
    public EtbAmountAttribute()
    {
        ErrorMessage = "Amount must be greater than 0 ETB with at most 2 decimal places.";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }

        if (value is not decimal amount)
        {
            return new ValidationResult("Amount must be a decimal value.");
        }

        if (amount <= 0m)
        {
            return new ValidationResult("Amount must be greater than 0 ETB.");
        }

        if (decimal.Round(amount, 2) != amount)
        {
            return new ValidationResult("Amount cannot have more than 2 decimal places.");
        }

        return ValidationResult.Success;
    }
}