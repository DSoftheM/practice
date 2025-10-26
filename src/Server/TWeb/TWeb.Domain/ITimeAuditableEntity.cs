namespace TWeb.Models;

public interface ITimeAuditableEntity
{
    DateTime CreatedAt { get; set; }
}