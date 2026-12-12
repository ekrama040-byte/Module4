using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Models;

namespace AddisEats.Api.Dtos;

public class CreateComplaintRequest
{
    /// <example>My order arrived 50 minutes late and the Beyaynetu was cold.</example>
    [Required(ErrorMessage = "Complaint text is required.")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "Complaint text must be between 10 and 1000 characters.")]
    public string Text { get; set; } = string.Empty;
}

public record ComplaintDto(
    int Id,
    int OrderId,
    string Text,
    ComplaintCategory Category,
    string Queue,
    DateTime CreatedAtUtc
);