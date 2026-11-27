using Experiments.AuditLog.Domain.Common;
using Experiments.AuditLog.Domain.Models;

namespace Experiments.AuditLog.Domain.Features.UserFeatures;

public interface IUserService
{
    Task<Result<UserListResponseModel>> GetUsersAsync(UserListRequestModel request);
    Task<Result<UserCreateResponseModel>> CreateUserAsync(UserCreateRequestModel request);
}
