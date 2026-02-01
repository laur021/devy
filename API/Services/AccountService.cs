using API.DTOs;
using API.Entities;
using API.Extensions;
using API.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace API.Services;

public class AccountService : IAccountService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly ITokenService _tokenService;

    public AccountService(UserManager<AppUser> userManager, ITokenService tokenService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
    }

    public async Task<(bool Success, UserDto? User, string? RefreshToken, string? ErrorMessage)> RegisterAsync(RegisterDto registerDto)
    {
        // Check if user already exists
        if (await _userManager.FindByEmailAsync(registerDto.Email) != null)
        {
            return (false, null, null, "Email is already taken");
        }

        var user = new AppUser
        {
            DisplayName = registerDto.DisplayName,
            Email = registerDto.Email,
            UserName = registerDto.Email
        };

        var result = await _userManager.CreateAsync(user, registerDto.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return (false, null, null, errors);
        }

        var refreshToken = await SetRefreshTokenAsync(user.Id);
        var userDto = await user.ToDto(_tokenService);

        return (true, userDto, refreshToken, null);
    }

    public async Task<(bool Success, UserDto? User, string? RefreshToken, string? ErrorMessage)> LoginAsync(LoginDto loginDto)
    {
        var user = await _userManager.FindByEmailAsync(loginDto.Email);

        if (user == null)
        {
            return (false, null, null, "Invalid email address");
        }

        var result = await _userManager.CheckPasswordAsync(user, loginDto.Password);

        if (!result)
        {
            return (false, null, null, "Invalid password");
        }

        var refreshToken = await SetRefreshTokenAsync(user.Id);
        var userDto = await user.ToDto(_tokenService);

        return (true, userDto, refreshToken, null);
    }

    public async Task<(bool Success, UserDto? User, string? RefreshToken, string? ErrorMessage)> RefreshTokenAsync(string refreshToken)
    {
        if (string.IsNullOrEmpty(refreshToken))
        {
            return (false, null, null, "No refresh token provided");
        }

        var user = await _userManager.Users
            .FirstOrDefaultAsync(x => x.RefreshToken == refreshToken
                && x.RefreshTokenExpiry > DateTime.UtcNow);

        if (user == null)
        {
            return (false, null, null, "Invalid or expired refresh token");
        }

        var newRefreshToken = await SetRefreshTokenAsync(user.Id);
        var userDto = await user.ToDto(_tokenService);

        return (true, userDto, newRefreshToken, null);
    }

    public async Task<bool> LogoutAsync(string userId)
    {
        await _userManager.Users
            .Where(x => x.Id == userId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.RefreshToken, _ => null)
                .SetProperty(x => x.RefreshTokenExpiry, _ => null)
            );

        return true;
    }

    public async Task<string> SetRefreshTokenAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            throw new InvalidOperationException("User not found");
        }

        var refreshToken = _tokenService.GenerateRefreshToken();
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
        await _userManager.UpdateAsync(user);

        return refreshToken;
    }
}
