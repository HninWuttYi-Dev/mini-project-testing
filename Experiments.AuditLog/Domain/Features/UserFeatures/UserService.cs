using Experiments.AuditLog.Domain.Common;
using Experiments.AuditLog.Domain.Features.AuditLogFeatures;
using Experiments.AuditLog.Domain.Models;
using Experiments.Database.AppDbContextModels;
using Microsoft.EntityFrameworkCore;

namespace Experiments.AuditLog.Domain.Features.UserFeatures;

public class UserService : IUserService
{
    private readonly AppDbContext _db;
    private readonly IAuditLogService _auditLog;

    public UserService(AppDbContext db, IAuditLogService auditLog)
    {
        _db = db;
        _auditLog = auditLog;
    }

    public async Task<Result<UserListResponseModel>> GetUsersAsync(UserListRequestModel request)
    {
        var users = await _db.TblUsers
            .AsNoTracking()
            .OrderByDescending(u => u.UserId)
            .Select(u => new UserItemDto
            {
                UserId = u.UserId,
                UserName = u.UserName,
                Email = u.Email,
                Role = u.Role,
                CreatedAt = u.CreatedAt
            })
            .ToListAsync();

        return Result<UserListResponseModel>.Success(new UserListResponseModel { Users = users });
    }

    public async Task<Result<UserCreateResponseModel>> CreateUserAsync(UserCreateRequestModel request)
    {
        if (string.IsNullOrWhiteSpace(request.UserName))
            return Result<UserCreateResponseModel>.Failure("UserName is required.", ErrorType.Validation);

        if (string.IsNullOrWhiteSpace(request.Email))
            return Result<UserCreateResponseModel>.Failure("Email is required.", ErrorType.Validation);

        var emailExists = await _db.TblUsers.AnyAsync(u => u.Email == request.Email);
        if (emailExists)
            return Result<UserCreateResponseModel>.Failure($"Email '{request.Email}' already exists.", ErrorType.Conflict);

        var user = new TblUser
        {
            UserName = request.UserName.Trim(),
            Email = request.Email.Trim(),
            Role = string.IsNullOrWhiteSpace(request.Role) ? "User" : request.Role.Trim()
        };

        await _db.TblUsers.AddAsync(user);
        await _db.SaveChangesAsync();

        await _auditLog.LogAsync(
            action: "Create",
            entityName: nameof(TblUser),
            entityId: user.UserId.ToString(),
            newValues: new { user.UserId, user.UserName, user.Email, user.Role },
            userId: user.UserId,
            userName: user.UserName);

        return Result<UserCreateResponseModel>.Success(new UserCreateResponseModel
        {
            UserId = user.UserId,
            UserName = user.UserName,
            Email = user.Email,
            Role = user.Role,
            CreatedAt = user.CreatedAt
        });
    }
}
