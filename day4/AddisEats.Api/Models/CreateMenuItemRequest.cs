namespace AddisEats.Api.Models;

public class CreateMenuItemRequest
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal PriceEtb { get; set; }
    public bool IsFasting { get; set; }
}