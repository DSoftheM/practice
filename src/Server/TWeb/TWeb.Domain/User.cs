namespace TWeb.Models;

public class User : ITimeAuditableEntity
{
    public Guid Id { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public string Login { get; set; }
    public UserRole Role { get; set; }
    public bool EmailConfirmed { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastLoginAt { get; set; }
    public string PasswordSalt { get; set; }
    public Subscription Subscription { get; set; }
    public List<DownloadLog> DownloadLogs { get; set; }
}