using System.ComponentModel.DataAnnotations;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TWeb.Common;
using TWeb.Models;
using TWeb.Storage;

namespace TWeb.Services.Auth;

public class AuthHttpService(HttpClient http)
{
    public async Task<ClaimsPrincipal> Login(AuthLoginDto dto)
    {
        return null;
    }

    public async Task Register(AuthRegisterDto dto)
    {
        var response = await http.PostAsJsonAsync("/api/auth/register", dto);
        // return await response.Content.ReadFromJsonAsync<AuthTokens>();
    }
}