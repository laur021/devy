using API.DTOs;
using API.Extensions;
using API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class AccountController : BaseApiController
{
    private readonly IAccountService _accountService;

    public AccountController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpPost("register")] // api/account/register
    public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
    {
        var (success, user, refreshToken, errorMessage) = await _accountService.RegisterAsync(registerDto);

        if (!success)
        {
            return BadRequest(errorMessage);
        }

        SetRefreshTokenCookie(refreshToken!);

        return user;
    }

    [HttpPost("login")]
    public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
    {
        var (success, user, refreshToken, errorMessage) = await _accountService.LoginAsync(loginDto);

        if (!success)
        {
            return Unauthorized(errorMessage);
        }

        SetRefreshTokenCookie(refreshToken!);

        return user;
    }

    [HttpPost("refresh-token")]
    public async Task<ActionResult<UserDto>> RefreshToken()
    {
        var refreshToken = Request.Cookies["refreshToken"];
        if (refreshToken == null) return NoContent();

        var (success, user, newRefreshToken, errorMessage) = await _accountService.RefreshTokenAsync(refreshToken);

        if (!success)
        {
            return Unauthorized(errorMessage);
        }

        SetRefreshTokenCookie(newRefreshToken!);

        return user;
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<ActionResult> Logout()
    {
        await _accountService.LogoutAsync(User.GetMemberId());

        Response.Cookies.Delete("refreshToken");

        return Ok();
    }

    private void SetRefreshTokenCookie(string refreshToken)
    {
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddDays(7)
        };

        Response.Cookies.Append("refreshToken", refreshToken, cookieOptions);
    }
}
