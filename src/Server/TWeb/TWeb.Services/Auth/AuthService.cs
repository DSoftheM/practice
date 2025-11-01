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

        var refreshToken = new RefreshToken
        {
            Token = Guid.NewGuid().ToString(),
            ExpiresAt = AuthOptions.RefreshTokenExpiryTime,
            User = user,
        };

        context.RefreshTokens.Add(refreshToken);
        await context.SaveChangesAsync();

        return new AuthTokens()
        {
            AccessToken = tokenGeneratorService.Generate(user),
            RefreshToken = refreshToken.Token
        };
    }

    public async Task<AuthTokens> Register(AuthRegisterDto dto)
    {
        var existingUser = await context.Users.FirstOrDefaultAsync(x => x.Login == dto.Login);
        if (existingUser != null)
            throw new ValidationException("User with this login already exists");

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

        var subscription = new Subscription()
        {
            Id = Guid.NewGuid(),
            User = user,
            Plan = SubscriptionPlan.Free,
            Status = SubscriptionStatus.Active,
            StartedAt = SystemTime.UtcNow,
            ExpiresAt = SystemTime.UtcNow.AddMonths(1),
        };

        var downloadCounter = new DownloadCounter
        {
            Id = Guid.NewGuid(),
            User = user,
            Year = SystemTime.UtcNow.Year,
            Month = SystemTime.UtcNow.Month,
            Count = 0,
        };

        context.Users.Add(user);
        context.Subscriptions.Add(subscription);
        context.DownloadCounters.Add(downloadCounter);
        context.RefreshTokens.Add(refreshToken);

        await context.SaveChangesAsync();

        return new AuthTokens
        {
            AccessToken = tokenGeneratorService.Generate(user),
            RefreshToken = refreshToken.Token
        };
    }

    public async Task<AuthTokens> RefreshTokens(string refreshToken)
    {
        var existingRefreshToken = await context.RefreshTokens
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Token == refreshToken);

        if (existingRefreshToken == null)
            throw new ValidationException("Invalid refresh token");

        if (existingRefreshToken.ExpiresAt < DateTime.UtcNow)
            throw new ValidationException("Expired refresh token");

        var user = existingRefreshToken.User;

        context.RefreshTokens.Remove(existingRefreshToken);

        var newRefreshToken = new RefreshToken
        {
            Token = Guid.NewGuid().ToString(),
            ExpiresAt = AuthOptions.RefreshTokenExpiryTime,
            User = user
        };

        context.RefreshTokens.Add(newRefreshToken);
        await context.SaveChangesAsync();

        return new AuthTokens
        {
            AccessToken = tokenGeneratorService.Generate(user),
            RefreshToken = newRefreshToken.Token
        };
    }


    private string CreateHash(string input, string salt)
    {
        using var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(salt));
        var bytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes);
    }
}