namespace TWeb.Models;

public class Subscription : ITimeAuditableEntity
{
    public Guid Id { get; set; }
    public User User { get; set; }
    public Guid UserId { get; set; }
    public SubscriptionPlan Plan { get; set; }
    public SubscriptionStatus Status { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public int? DownloadsLimitMonth => Plan == SubscriptionPlan.Free ? 3 : null;
    public DateTime CreatedAt { get; set; }
}