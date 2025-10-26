using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TWeb.Models;

namespace TWeb.Services.Auth;

public class TokenGeneratorService(IOptions<AuthConfiguration> authConfiguration)
{
    public string Generate(User user)
    {
        var signingCredentials = new SigningCredentials(
            AuthOptions.GetSymmetricSecurityKey(authConfiguration.Value.Jwt.Secret),
            SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            AuthOptions.Issuer,
            AuthOptions.Audience,
            [
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
            ],
            expires: DateTime.UtcNow.Add(AuthOptions.AccessTokenExpiryDuration),
            signingCredentials: signingCredentials);

        return new JwtSecurityTokenHandler().WriteToken(jwt);
    }
}