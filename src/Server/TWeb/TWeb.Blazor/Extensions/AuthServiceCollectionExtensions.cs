using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using TWeb.Services.Auth;

public static class AuthServiceCollectionExtensions
{
    public static void AddAppAuthentication(this IServiceCollection self, string jwtSecret)
    {
        self.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
        {
            options.LoginPath = "/signin";
            options.AccessDeniedPath = "/access-denied";
            options.Cookie.Name = "access_token";
            options.Cookie.MaxAge = TimeSpan.FromMinutes(15);
        });
    }
}