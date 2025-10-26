using Microsoft.Extensions.Options;

namespace TWeb.Services.Auth;

public record AuthConfiguration
{
    public AuthConfigurationJwt Jwt { get; set; }
}

public record AuthConfigurationJwt
{
    public string Secret { get; set; }
}

public class AuthConfigurationValidator : IValidateOptions<AuthConfiguration>
{
    public ValidateOptionsResult Validate(string? name, AuthConfiguration options)
    {
        if (string.IsNullOrEmpty(options.Jwt.Secret))
        {
            return ValidateOptionsResult.Fail("Auth.Jwt.Secret is required");
        }

        return ValidateOptionsResult.Success;
    }
}

