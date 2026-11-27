using Experiments.AuditLog.Domain.Common;
using Experiments.AuditLog.Domain.Models;

namespace Experiments.AuditLog.Domain.Features.AuditLogFeatures;

public interface IAuditLogService
{
    Task LogAsync(
        string action,
        string entityName,
        string? entityId,
        object? oldValues = null,
        object? newValues = null,
        int? userId = null,
        string? userName = null);

    Task<Result<AuditLogListResponseModel>> GetAuditLogsAsync(AuditLogListRequestModel request);
}
