using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using TWeb.Services.Auth;

namespace TWeb.Blazor.Extensions;

public static class AuthServiceCollectionExtensions
{
    public static void AddAppAuthentication(this IServiceCollection self, string jwtSecret)
    {
        self
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        context.Token = context.Request.Cookies["access_token"] 
                                        ?? context.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
                        return Task.CompletedTask;
                    }
                };

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = AuthOptions.Issuer,
                    ValidAudience = AuthOptions.Audience,
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = AuthOptions.GetSymmetricSecurityKey(jwtSecret),
                    ClockSkew = TimeSpan.Zero
                };
            });
    }
}