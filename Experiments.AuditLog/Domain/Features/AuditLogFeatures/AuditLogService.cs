using System.Text.Json;
using Experiments.AuditLog.Domain.Common;
using Experiments.AuditLog.Domain.Models;
using Experiments.Database.AppDbContextModels;
using Microsoft.EntityFrameworkCore;

namespace Experiments.AuditLog.Domain.Features.AuditLogFeatures;

public class AuditLogService : IAuditLogService
{
    private readonly AppDbContext _db;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuditLogService(AppDbContext db, IHttpContextAccessor httpContextAccessor)
    {
        _db = db;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task LogAsync(
        string action,
        string entityName,
        string? entityId,
        object? oldValues = null,
        object? newValues = null,
        int? userId = null,
        string? userName = null)
    {
        var httpContext = _httpContextAccessor.HttpContext;

        if (userId is null && int.TryParse(httpContext?.Request.Headers["X-User-Id"].FirstOrDefault(), out var headerUserId))
        {
            userId = headerUserId;
        }

        if (userId is not null && string.IsNullOrWhiteSpace(userName))
        {
            userName = await _db.TblUsers
                .Where(u => u.UserId == userId)
                .Select(u => u.UserName)
                .FirstOrDefaultAsync();
        }

        var auditLog = new TblAuditLog
        {
            UserId = userId,
            UserName = userName ?? "System",
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            OldValues = oldValues is null ? null : JsonSerializer.Serialize(oldValues),
            NewValues = newValues is null ? null : JsonSerializer.Serialize(newValues),
            IpAddress = httpContext?.Connection.RemoteIpAddress?.ToString()
        };

        _db.TblAuditLogs.Add(auditLog);
        await _db.SaveChangesAsync();
    }

    public async Task<Result<AuditLogListResponseModel>> GetAuditLogsAsync(AuditLogListRequestModel request)
    {
        var query = _db.TblAuditLogs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.EntityName))
            query = query.Where(a => a.EntityName == request.EntityName);

        if (!string.IsNullOrWhiteSpace(request.Action))
            query = query.Where(a => a.Action == request.Action);

        if (request.UserId is not null)
            query = query.Where(a => a.UserId == request.UserId);

        var logs = await query
            .OrderByDescending(a => a.CreatedAt)
            .Take(100)
            .Select(a => new AuditLogItemDto
            {
                AuditLogId = a.AuditLogId,
                UserId = a.UserId,
                UserName = a.UserName,
                Action = a.Action,
                EntityName = a.EntityName,
                EntityId = a.EntityId,
                OldValues = a.OldValues,
                NewValues = a.NewValues,
                IpAddress = a.IpAddress,
                CreatedAt = a.CreatedAt
            })
            .ToListAsync();

        return Result<AuditLogListResponseModel>.Success(new AuditLogListResponseModel { AuditLogs = logs });
    }
}
