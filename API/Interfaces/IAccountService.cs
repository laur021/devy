using API.DTOs;

namespace API.Interfaces;

public interface IAccountService
{
    Task<(bool Success, UserDto? User, string? RefreshToken, string? ErrorMessage)> RegisterAsync(RegisterDto registerDto);
    Task<(bool Success, UserDto? User, string? RefreshToken, string? ErrorMessage)> LoginAsync(LoginDto loginDto);
    Task<(bool Success, UserDto? User, string? RefreshToken, string? ErrorMessage)> RefreshTokenAsync(string refreshToken);
    Task<bool> LogoutAsync(string userId);
}
