using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TWeb.Services.Auth;

namespace TWeb.Blazor.Controllers;

public class AuthController(AuthService authService) : BaseApiController
{
    private static CookieOptions AccessTokenCookiesOptions => new()
    {
        HttpOnly = true,
        Expires = DateTime.UtcNow.Add(AuthOptions.AccessTokenExpiryDuration),
        SameSite = SameSiteMode.None,
        Secure = true
    };

    private static CookieOptions RefreshTokenCookiesOptions =>
        new() { Path = "api/auth/refresh", HttpOnly = true, Expires = AuthOptions.RefreshTokenExpiryTime };

    // [Route("login")]
    // [HttpPost]
    // [AllowAnonymous]
    // public async Task Login(AuthLoginDto dto)
    // {
    //     var tokens = await authService.Login(dto);
    //     Response.Cookies.Append("access_token", tokens.AccessToken, AccessTokenCookiesOptions);
    //     Response.Cookies.Append("refresh_token", tokens.RefreshToken, RefreshTokenCookiesOptions);
    // }

    [Route("register")]
    [HttpPost]
    [AllowAnonymous]
    public async Task Register(AuthRegisterDto dto)
    {
        var tokens = await authService.Register(dto);
        Response.Cookies.Append("access_token", tokens.AccessToken, AccessTokenCookiesOptions);
        Response.Cookies.Append("refresh_token", tokens.RefreshToken, RefreshTokenCookiesOptions);
    }

    // [Route("refresh")]
    // [AllowAnonymous]
    // public async Task RefreshTokens()
    // {
    //     var refreshToken = Request.Cookies["refresh_token"]!;
    //     var tokens = await authService.RefreshTokens(refreshToken);
    //     Response.Cookies.Append("access_token", tokens.AccessToken, AccessTokenCookiesOptions);
    //     Response.Cookies.Append("refresh_token", tokens.RefreshToken, RefreshTokenCookiesOptions);
    // }

    [Route("logout")]
    [HttpGet]
    public IActionResult Logout()
    {
        Response.Cookies.Delete("refresh_token");
        Response.Cookies.Delete("access_token");
        return Ok();
    }
}