namespace TWeb.Models;

// - UNIQUE(user_id, year, month)
public class DownloadCounter : ITimeAuditableEntity
{
    public Guid Id { get; set; }
    public User User { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public int Count { get; set; }
    public DateTime CreatedAt { get; set; }
}