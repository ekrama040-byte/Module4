using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AddisEats.Api.Data;
using AddisEats.Api.Dtos;
using AddisEats.Api.Errors;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace AddisEats.Api.Services;

public class AuthService : IAuthService
{
    private static readonly object _lock = new();
    private static readonly List<User> _users = UserSeed.GetUsers();
    private static readonly List<RefreshToken> _refreshTokens = [];
    private static int _nextUserId = 4;

    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IConfiguration _config;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IPasswordHasher<User> passwordHasher,
        IConfiguration config,
        ILogger<AuthService> logger)
    {
        _passwordHasher = passwordHasher;
        _config = config;
        _logger = logger;
    }

    public Result<UserDto> Register(RegisterRequest request)
    {
        var normalizedPhone = request.PhoneNumber.Trim();

        lock (_lock)
        {
            if (_users.Any(u => u.PhoneNumber.Equals(normalizedPhone, StringComparison.Ordinal)))
            {
                return Result<UserDto>.Failure(new Error(
                    "PHONE_ALREADY_REGISTERED",
                    StatusCodes.Status409Conflict,
                    "Phone already registered",
                    "An account with this phone number already exists."));
            }

            var user = new User
            {
                Id = _nextUserId++,
                FullName = request.FullName.Trim(),
                PhoneNumber = normalizedPhone,
                Role = request.Role
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
            _users.Add(user);

            _logger.LogInformation("Registered User {UserId} with Role {Role}", user.Id, user.Role);
            return Result<UserDto>.Success(new UserDto(user.Id, user.FullName, user.PhoneNumber, user.Role));
        }
    }

    public Result<AuthTokensDto> Login(LoginRequest request)
    {
        var normalizedPhone = request.PhoneNumber.Trim();
        User? user;

        lock (_lock)
        {
            user = _users.FirstOrDefault(u => u.PhoneNumber.Equals(normalizedPhone, StringComparison.Ordinal));
        }

        if (user is null ||
            _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password)
                == PasswordVerificationResult.Failed)
        {
            _logger.LogWarning("Failed login attempt");
            return Result<AuthTokensDto>.Failure(new Error(
                "INVALID_CREDENTIALS",
                StatusCodes.Status401Unauthorized,
                "Invalid credentials",
                "Phone number or password is incorrect."));
        }

        var tokens = IssueTokenPair(user);
        _logger.LogInformation("Login succeeded for User {UserId}", user.Id);
        return Result<AuthTokensDto>.Success(tokens);
    }

    public Result<AuthTokensDto> Refresh(string refreshToken)
    {
        lock (_lock)
        {
            var existing = _refreshTokens.FirstOrDefault(t => t.Token == refreshToken);
            if (existing is null)
            {
                return Result<AuthTokensDto>.Failure(new Error(
                    "INVALID_REFRESH_TOKEN",
                    StatusCodes.Status401Unauthorized,
                    "Invalid refresh token",
                    "The provided refresh token is not recognized."));
            }

            if (existing.IsRevoked)
            {
                RevokeAllTokensForUser(existing.UserId);
                _logger.LogWarning(
                    "Revoked refresh token reuse detected for User {UserId}; revoked all active sessions",
                    existing.UserId);

                return Result<AuthTokensDto>.Failure(new Error(
                    "REFRESH_TOKEN_REUSED",
                    StatusCodes.Status401Unauthorized,
                    "Refresh token revoked",
                    "This refresh token was already used or revoked. Please log in again."));
            }

            if (existing.ExpiresAtUtc <= DateTime.UtcNow)
            {
                existing.IsRevoked = true;
                return Result<AuthTokensDto>.Failure(new Error(
                    "REFRESH_TOKEN_EXPIRED",
                    StatusCodes.Status401Unauthorized,
                    "Refresh token expired",
                    "The refresh token has expired. Please log in again."));
            }

            var user = _users.First(u => u.Id == existing.UserId);
            var newPair = IssueTokenPair(user);

            existing.IsRevoked = true;
            existing.ReplacedBy = newPair.RefreshToken;

            _logger.LogInformation("Rotated refresh token for User {UserId}", user.Id);
            return Result<AuthTokensDto>.Success(newPair);
        }
    }

    public Result<bool> Logout(string refreshToken)
    {
        lock (_lock)
        {
            var existing = _refreshTokens.FirstOrDefault(t => t.Token == refreshToken);
            if (existing is null)
            {
                return Result<bool>.Failure(new Error(
                    "INVALID_REFRESH_TOKEN",
                    StatusCodes.Status401Unauthorized,
                    "Invalid refresh token",
                    "The provided refresh token is not recognized."));
            }

            existing.IsRevoked = true;
            _logger.LogInformation("Logged out User {UserId}", existing.UserId);
            return Result<bool>.Success(true);
        }
    }

    public Result<bool> ChangePassword(int userId, ChangePasswordRequest request)
    {
        lock (_lock)
        {
            var user = _users.FirstOrDefault(u => u.Id == userId);
            if (user is null)
            {
                return Result<bool>.Failure(new Error(
                    "USER_NOT_FOUND",
                    StatusCodes.Status404NotFound,
                    "User not found",
                    $"User {userId} was not found."));
            }

            if (_passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.CurrentPassword)
                == PasswordVerificationResult.Failed)
            {
                return Result<bool>.Failure(new Error(
                    "INVALID_CREDENTIALS",
                    StatusCodes.Status401Unauthorized,
                    "Invalid current password",
                    "The current password is incorrect."));
            }

            user.PasswordHash = _passwordHasher.HashPassword(user, request.NewPassword);
            RevokeAllTokensForUser(user.Id);

            _logger.LogInformation(
                "Password changed for User {UserId}; all refresh tokens revoked",
                user.Id);

            return Result<bool>.Success(true);
        }
    }

    private void RevokeAllTokensForUser(int userId)
    {
        foreach (var token in _refreshTokens.Where(t => t.UserId == userId && !t.IsRevoked))
        {
            token.IsRevoked = true;
        }
    }

    private AuthTokensDto IssueTokenPair(User user)
    {
        var now = DateTime.UtcNow;
        var accessExpires = now.AddMinutes(15);
        var refreshExpires = now.AddDays(14);

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Only sub, jti, name, and role — no phone number or personal contact data
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Name, user.FullName),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var jwt = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            notBefore: now,
            expires: accessExpires,
            signingCredentials: creds);

        var accessToken = new JwtSecurityTokenHandler().WriteToken(jwt);
        var opaqueRefresh = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

        _refreshTokens.Add(new RefreshToken
        {
            Token = opaqueRefresh,
            UserId = user.Id,
            ExpiresAtUtc = refreshExpires,
            IsRevoked = false
        });

        return new AuthTokensDto(accessToken, accessExpires, opaqueRefresh, refreshExpires);
    }
}