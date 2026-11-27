namespace Experiments.AuditLog.Domain.Models;

public class AuditLogItemDto
{
    public long AuditLogId { get; set; }
    public int? UserId { get; set; }
    public string? UserName { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? IpAddress { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AuditLogListRequestModel
{
    public string? EntityName { get; set; }
    public string? Action { get; set; }
    public int? UserId { get; set; }
}

public class AuditLogListResponseModel
{
    public List<AuditLogItemDto> AuditLogs { get; set; } = [];
}
