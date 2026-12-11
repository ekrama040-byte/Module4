using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Models;
using AddisEats.Api.Validation;

namespace AddisEats.Api.Dtos;

public class RegisterRequest
{
    /// <example>Hana Tesfaye</example>
    [Required(ErrorMessage = "FullName is required.")]
    [StringLength(100, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    /// <example>+251911445566</example>
    [Required(ErrorMessage = "PhoneNumber is required.")]
    [EthiopianMobile]
    public string PhoneNumber { get; set; } = string.Empty;

    /// <example>Secret@123</example>
    [Required(ErrorMessage = "Password is required.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters.")]
    public string Password { get; set; } = string.Empty;

    /// <example>Customer</example>
    public UserRole Role { get; set; } = UserRole.Customer;
}

public class LoginRequest
{
    /// <example>+251911000101</example>
    [Required]
    [EthiopianMobile]
    public string PhoneNumber { get; set; } = string.Empty;

    /// <example>Customer@123</example>
    [Required]
    public string Password { get; set; } = string.Empty;
}

public class RefreshRequest
{
    [Required(ErrorMessage = "RefreshToken is required.")]
    public string RefreshToken { get; set; } = string.Empty;
}

public record UserDto(int Id, string FullName, string PhoneNumber, UserRole Role);

public record AuthTokensDto(
    string AccessToken,
    DateTime AccessTokenExpiresAtUtc,
    string RefreshToken,
    DateTime RefreshTokenExpiresAtUtc
);