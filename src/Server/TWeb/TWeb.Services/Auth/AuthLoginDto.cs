namespace TWeb.Services.Auth;

public class AuthLoginDto
{
    public required string Login { get; set; }
    public required string Password { get; set; }
}