using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Models;
using AddisEats.Api.Validation;

namespace AddisEats.Api.Dtos;

/// <summary>Request payload to register a new Addis Eats user.</summary>
public class RegisterRequest
{
    /// <example>Hana Tesfaye</example>
    [Required(ErrorMessage = "FullName is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "FullName must be between 2 and 100 characters.")]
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

/// <summary>Request payload to authenticate and receive access and refresh tokens.</summary>
public class LoginRequest
{
    /// <example>+251911000101</example>
    [Required(ErrorMessage = "PhoneNumber is required.")]
    [EthiopianMobile]
    public string PhoneNumber { get; set; } = string.Empty;

    /// <example>Customer@123</example>
    [Required(ErrorMessage = "Password is required.")]
    public string Password { get; set; } = string.Empty;
}

/// <summary>Request payload carrying an opaque refresh token.</summary>
public class RefreshRequest
{
    /// <example>opaque-refresh-token-value</example>
    [Required(ErrorMessage = "RefreshToken is required.")]
    public string RefreshToken { get; set; } = string.Empty;
}

/// <summary>Request payload to change the authenticated user's password.</summary>
public class ChangePasswordRequest
{
    /// <example>Customer@123</example>
    [Required(ErrorMessage = "CurrentPassword is required.")]
    public string CurrentPassword { get; set; } = string.Empty;

    /// <example>NewSecret@456</example>
    [Required(ErrorMessage = "NewPassword is required.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "NewPassword must be at least 8 characters.")]
    public string NewPassword { get; set; } = string.Empty;
}

/// <summary>Public user profile (never exposes password or hash).</summary>
public record UserDto(
    /// <example>1</example>
    int Id,
    /// <example>Ekram Ahmed</example>
    string FullName,
    /// <example>+251911000101</example>
    string PhoneNumber,
    /// <example>Customer</example>
    UserRole Role
);

/// <summary>Issued JWT access token and opaque refresh token pair.</summary>
public record AuthTokensDto(
    string AccessToken,
    DateTime AccessTokenExpiresAtUtc,
    string RefreshToken,
    DateTime RefreshTokenExpiresAtUtc
);