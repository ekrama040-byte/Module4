using AddisEats.Api.Dtos;
using AddisEats.Api.Errors;

namespace AddisEats.Api.Services;

public interface IAuthService
{
    Result<UserDto> Register(RegisterRequest request);
    Result<AuthTokensDto> Login(LoginRequest request);
    Result<AuthTokensDto> Refresh(string refreshToken);
    Result<bool> Logout(string refreshToken);
}