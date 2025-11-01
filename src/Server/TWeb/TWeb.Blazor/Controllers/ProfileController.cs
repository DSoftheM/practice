using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TWeb.Blazor.Dtos;
using TWeb.Models;
using TWeb.Services;

namespace TWeb.Blazor.Controllers;

public class ProfileController(UserService userService) : BaseApiController
{
    [Route("")]
    [HttpGet]
    [AllowAnonymous]
    public async Task<ProfileDto?> GetProfile()
    {
        var user = await userService.GetCurrentUser();
        return user?.ToProfileDto();
    }
}

public static class ProfileExtensions
{
    public static ProfileDto ToProfileDto(this User user)
    {
        return new ProfileDto
        {
            Id = user.Id,
            Login = user.Login,
            Email = user.Email,
            Role = user.Role,
            LastLoginAt = user.LastLoginAt,
            CreatedAt = user.CreatedAt,
            EmailConfirmed = user.EmailConfirmed,
            Subscription = user.Subscription.ToDto()
        };
    }
}

public static class SubscriptionExtensions
{
    public static SubscriptionDto ToDto(this Subscription subscription)
    {
        return new SubscriptionDto
        {
            Id = subscription.Id,
            Plan = subscription.Plan,
            Status = subscription.Status,
            StartedAt = subscription.StartedAt,
            ExpiresAt = subscription.ExpiresAt,
            DownloadsLimitMonth = subscription.DownloadsLimitMonth,
            CreatedAt = subscription.CreatedAt
        };
    }
}
