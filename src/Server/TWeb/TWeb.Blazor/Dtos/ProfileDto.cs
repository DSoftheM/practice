using TWeb.Models;

namespace TWeb.Blazor.Dtos;

public class ProfileDto
{
    public Guid Id { get; set; }
    public string Email { get; set; }
    public string Login { get; set; }
    public UserRole Role { get; set; }
    public bool EmailConfirmed { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastLoginAt { get; set; }
    public SubscriptionDto Subscription { get; set; }
}