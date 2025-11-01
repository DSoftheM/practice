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
}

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

public enum SubscriptionPlan
{
    Free = 0,
    Pro = 1
}

public enum SubscriptionStatus
{
    Active = 0,
    Canceled = 1,
    PastDue = 2
}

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

public class DownloadLog
{
    public Guid Id { get; set; }
    public User User { get; set; }
    public string Source { get; set; } // 'chrome_extension' | 'web'
    public string TelegramDialog { get; set; } // -- best-effort: channel username / id
    public long TelegramMessageId { get; set; }
    public string MediaType { get; set; } // 'video' | 'audio' | 'unknown'
    public string FileName { get; set; }
    public long FileSizeBytes { get; set; }
    public string? TelegramPageUrl { get; set; }
    public string Result { get; set; } // 'allowed' | 'denied_limit' | 'denied_no_sub' | 'error'
    public DateTime CreatedAt { get; set; }
}

public class RefreshToken : ITimeAuditableEntity
{
    public Guid Id { get; set; }
    public User User { get; set; }
    public string Token { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}