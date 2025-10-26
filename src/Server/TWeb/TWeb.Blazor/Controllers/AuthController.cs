using Microsoft.AspNetCore.Mvc;
using TWeb.Services.Auth;

namespace TWeb.Blazor.Controllers;

public class AuthController(AuthService authService) : BaseApiController
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(AuthLoginDto authLoginDto)
    {
        return Ok(await authService.Login(authLoginDto));
    }
    
    [HttpPost("register")]
    public async Task<IActionResult> Register(AuthRegisterDto authRegisterDto)
    {
        return Ok(await authService.Register(authRegisterDto));
    }
    
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        return Ok();
    }
}


public class SubscriptionController : BaseApiController {}

public class DownloadsController : BaseApiController {} 