using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AddisEats.Api.Dtos;
using AddisEats.Api.Errors;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
[Tags("Auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>Registers a new user account with a hashed password.</summary>
    /// <response code="201">User created without exposing password or hash.</response>
    /// <response code="400">Validation failed.</response>
    /// <response code="409">Phone number is already registered.</response>
    [HttpPost("register")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public ActionResult<UserDto> Register([FromBody] RegisterRequest request)
    {
        var result = _authService.Register(request);
        if (!result.IsSuccess)
        {
            return ApiProblem.FromError(HttpContext, result.Error!);
        }

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    /// <summary>Authenticates a user and issues a 15-minute JWT and 14-day opaque refresh token.</summary>
    /// <response code="200">Authentication succeeded.</response>
    /// <response code="401">Invalid phone number or password.</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthTokensDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public ActionResult<AuthTokensDto> Login([FromBody] LoginRequest request)
    {
        var result = _authService.Login(request);
        return result.IsSuccess ? Ok(result.Value) : ApiProblem.FromError(HttpContext, result.Error!);
    }

    /// <summary>Rotates a valid refresh token and issues a new token pair.</summary>
    /// <response code="200">New token pair issued; previous refresh token revoked.</response>
    /// <response code="401">Refresh token is invalid, expired, or already used.</response>
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(AuthTokensDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public ActionResult<AuthTokensDto> Refresh([FromBody] RefreshRequest request)
    {
        var result = _authService.Refresh(request.RefreshToken);
        return result.IsSuccess ? Ok(result.Value) : ApiProblem.FromError(HttpContext, result.Error!);
    }

    /// <summary>Revokes the supplied refresh token.</summary>
    /// <response code="204">Refresh token revoked.</response>
    /// <response code="401">Refresh token is not recognized.</response>
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public IActionResult Logout([FromBody] RefreshRequest request)
    {
        var result = _authService.Logout(request.RefreshToken);
        return result.IsSuccess ? NoContent() : ApiProblem.FromError(HttpContext, result.Error!);
    }

    /// <summary>Changes the current user's password and revokes all active refresh tokens.</summary>
    /// <response code="204">Password updated and all sessions revoked.</response>
    /// <response code="400">Validation failed.</response>
    /// <response code="401">Missing/invalid token or incorrect current password.</response>
    [Authorize]
    [HttpPost("change-password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public IActionResult ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var subClaim = User.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(subClaim, out var userId))
        {
            return ApiProblem.Create(
                HttpContext,
                StatusCodes.Status401Unauthorized,
                "UNAUTHORIZED",
                "Unauthorized",
                "Token subject claim is missing or invalid.");
        }

        var result = _authService.ChangePassword(userId, request);
        return result.IsSuccess ? NoContent() : ApiProblem.FromError(HttpContext, result.Error!);
    }
}