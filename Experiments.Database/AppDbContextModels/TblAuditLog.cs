using System;
using System.Collections.Generic;

namespace Experiments.Database.AppDbContextModels;

public partial class TblAuditLog
{
    public long AuditLogId { get; set; }

    public int? UserId { get; set; }

    public string? UserName { get; set; }

    public string Action { get; set; } = null!;

    public string EntityName { get; set; } = null!;

    public string? EntityId { get; set; }

    public string? OldValues { get; set; }

    public string? NewValues { get; set; }

    public string? IpAddress { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual TblUser? User { get; set; }
}
