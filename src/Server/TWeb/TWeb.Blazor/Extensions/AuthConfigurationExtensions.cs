public static class AuthConfigurationExtensions
{
    public static string GetJwtSecretOrThrow(this IConfiguration configuration)
    {
        return configuration.GetSection("Auth:Jwt:Secret").Value ?? throw new Exception("Secret not found");
    }
}