namespace AddisEats.Api.Models;

public enum ComplaintCategory
{
    LateDelivery,
    WrongItem,
    MissingItem,
    FoodQuality,
    CourierBehavior,
    Other
}

public record ComplaintClassification(
    ComplaintCategory Category,
    double Confidence,
    string Summary
);

public class Complaint
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public string Text { get; set; } = string.Empty;
    public ComplaintCategory Category { get; set; } = ComplaintCategory.Other;
    public double? Confidence { get; set; }
    public string Queue { get; set; } = "default-review";
    public DateTime CreatedAtUtc { get; set; }
}