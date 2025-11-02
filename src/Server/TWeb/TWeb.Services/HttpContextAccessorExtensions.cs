using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace TWeb.Services;

public static class HttpContextAccessorExtensions
{
    public static Guid GetUserId(this IHttpContextAccessor httpContextAccessor)
    {
        var httpContext = httpContextAccessor.HttpContext
                          ?? throw new InvalidOperationException("HttpContext is not available.");
        
        if (!httpContext.User.Identity.IsAuthenticated)
            throw new UnauthorizedAccessException("User is not authenticated.");

        var claim = httpContext.User.Claims
            .FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(claim?.Value, out var userId))
            throw new UnauthorizedAccessException("Invalid or missing user ID claim.");

        return userId;
    }
}