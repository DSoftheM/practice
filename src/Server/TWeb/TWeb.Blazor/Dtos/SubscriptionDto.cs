using TWeb.Models;

namespace TWeb.Blazor.Dtos;

public class SubscriptionDto
{
    public Guid Id { get; set; }
    public SubscriptionPlan Plan { get; set; }
    public SubscriptionStatus Status { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public int? DownloadsLimitMonth { get; set; }
    public DateTime CreatedAt { get; set; }
}