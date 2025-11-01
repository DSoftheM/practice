namespace TWeb.Models;

public class RefreshToken : ITimeAuditableEntity
{
    public Guid Id { get; set; }
    public User User { get; set; }
    public string Token { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}