namespace TWeb.Models;

public class DownloadLog : ITimeAuditableEntity
{
    public Guid Id { get; set; }
    public User User { get; set; }
    public DownloadResult Result { get; set; } 
    public DateTime CreatedAt { get; set; }
    public string Source { get; set; } // 'chrome_extension' | 'web'
    public string TelegramDialog { get; set; } // -- best-effort: channel username / id
    public long TelegramMessageId { get; set; }
    public string MediaType { get; set; } // 'video' | 'audio' | 'unknown'
    public string FileName { get; set; }
    public long FileSizeBytes { get; set; }
    public string? TelegramPageUrl { get; set; }
}

public enum DownloadResult
{
    Allowed,
    DeniedLimit,
    DeniedNoSub,
    Error
}

public class CreateDownloadLogDto
{
    public string Source { get; set; } // 'chrome_extension' | 'web'
    public string TelegramDialog { get; set; } // -- best-effort: channel username / id
    public long TelegramMessageId { get; set; }
    public string MediaType { get; set; } // 'video' | 'audio' | 'unknown'
    public string FileName { get; set; }
    public long FileSizeBytes { get; set; }
    public string? TelegramPageUrl { get; set; }
}

