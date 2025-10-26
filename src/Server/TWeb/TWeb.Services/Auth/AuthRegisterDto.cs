namespace TWeb.Services.Auth;

public class AuthRegisterDto
{
    public required string Login { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }
}