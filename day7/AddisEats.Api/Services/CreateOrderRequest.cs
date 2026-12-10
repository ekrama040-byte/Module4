public class CreateOrderRequest : IValidatableObject
{
    // ... existing properties ...

    [Required(ErrorMessage = "PaymentMethod is required.")]
    public string PaymentMethod { get; set; } = "Cash";

    [EthiopianMobile]
    public string? TeleBirrPhone { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (PaymentMethod.Equals("TeleBirr", StringComparison.OrdinalIgnoreCase) &&
            string.IsNullOrWhiteSpace(TeleBirrPhone))
        {
            yield return new ValidationResult(
                "TeleBirrPhone is required when PaymentMethod is TeleBirr.",
                [nameof(TeleBirrPhone)]);
        }
    }
}