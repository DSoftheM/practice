using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TWeb.Common;
using TWeb.Models;
using TWeb.Storage;

namespace TWeb.Services.Auth;

public class AuthService(AppDbContext context, TokenGeneratorService tokenGeneratorService)
{
    public async Task<AuthTokens> Login(AuthLoginDto dto)
    {
        var user = await context.Users.FirstOrDefaultAsync(x => x.Login == dto.Login);

        if (user == null || CreateHash(dto.Password, user.PasswordSalt) != user.PasswordHash)
            throw new ValidationException("Incorrect login or password");
        
        user.LastLoginAt = SystemTime.UtcNow;

        var accessToken = tokenGeneratorService.Generate(user);

        var refreshToken = new RefreshToken
        {
            Token = Guid.NewGuid().ToString(),
            ExpiresAt = AuthOptions.RefreshTokenExpiryTime,
            User = user,
        };
        
        context.RefreshTokens.Add(refreshToken);
        await context.SaveChangesAsync();

        return new AuthTokens
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken.Token
        };
    }
    
    public async Task<ClaimsPrincipal> Login2(AuthLoginDto dto)
    {
        var user = await context.Users.FirstOrDefaultAsync(x => x.Login == dto.Login);

        if (user == null || CreateHash(dto.Password, user.PasswordSalt) != user.PasswordHash)
            throw new ValidationException("Incorrect login or password");
        
        user.LastLoginAt = SystemTime.UtcNow;

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        };
        
        var identity = new ClaimsIdentity(claims, "Cookies");
        var principal = new ClaimsPrincipal(identity);
        
        return principal;
    }

    public async Task<AuthTokens> Register(AuthRegisterDto dto)
    {
        var existingUser = await context.Users.FirstOrDefaultAsync(x => x.Login == dto.Login);
        if (existingUser != null) 
            throw new ValidationException("Пользователь с таким логином уже существует");

        var salt = Guid.NewGuid().ToString();

        using var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(salt));

        var user = new User
        {
            Id = Guid.NewGuid(),
            Login = dto.Login,
            PasswordHash = CreateHash(dto.Password, salt),
            PasswordSalt = salt,
            Email = dto.Email,
            Role = UserRole.User,
            LastLoginAt = SystemTime.UtcNow,
        };
        
        var refreshToken = new RefreshToken
        {
            Token = Guid.NewGuid().ToString(),
            ExpiresAt = AuthOptions.RefreshTokenExpiryTime,
            User = user,
        };

        context.Users.Add(user);
        context.RefreshTokens.Add(refreshToken);
        await context.SaveChangesAsync();

        return new AuthTokens
        {
            AccessToken = tokenGeneratorService.Generate(user),
            RefreshToken = refreshToken.Token
        };
    }

    private string CreateHash(string input, string salt)
    {
        using var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(salt));
        var bytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes);
    }
}