using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TWeb.Services.Auth;

namespace TWeb.Blazor.Controllers;

public class AuthController(AuthService authService) : BaseApiController
{
    private static CookieOptions AccessTokenCookiesOptions => new()
    {
        HttpOnly = false,
        Expires = DateTime.UtcNow.Add(AuthOptions.AccessTokenExpiryDuration),
        SameSite = SameSiteMode.Lax,
    };

    private static CookieOptions RefreshTokenCookiesOptions => new()
    {
        HttpOnly = false,
        Expires = AuthOptions.RefreshTokenExpiryTime,
        SameSite = SameSiteMode.Lax,
    };

    [Route("login")]
    [HttpPost]
    [AllowAnonymous]
    public async Task<AuthTokens> Login(AuthLoginDto dto)
    {
        var tokens = await authService.Login(dto);

        Response.Cookies.Append("access_token", tokens.AccessToken, AccessTokenCookiesOptions);
        Response.Cookies.Append("refresh_token", tokens.RefreshToken, RefreshTokenCookiesOptions);
        return tokens;
    }

    [Route("register")]
    [HttpPost]
    [AllowAnonymous]
    public async Task Register(AuthRegisterDto dto)
    {
        var tokens = await authService.Register(dto);
        Response.Cookies.Append("access_token", tokens.AccessToken, AccessTokenCookiesOptions);
        Response.Cookies.Append("refresh_token", tokens.RefreshToken, RefreshTokenCookiesOptions);
    }

    [Route("refresh")]
    [AllowAnonymous]
    public async Task<AuthTokens> RefreshTokens()
    {
        var refreshToken = Request.Cookies["refresh_token"]!;
        var tokens = await authService.RefreshTokens(refreshToken);

        Response.Cookies.Append("access_token", tokens.AccessToken, AccessTokenCookiesOptions);
        Response.Cookies.Append("refresh_token", tokens.RefreshToken, RefreshTokenCookiesOptions);
        return tokens;
    }

    [Route("logout")]
    [HttpGet]
    public IActionResult Logout()
    {
        Response.Cookies.Delete("refresh_token");
        Response.Cookies.Delete("access_token");
        return Ok();
    }
}