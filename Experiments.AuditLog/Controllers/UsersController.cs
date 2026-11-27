using Experiments.AuditLog.Domain.Common;
using Experiments.AuditLog.Domain.Features.UserFeatures;
using Experiments.AuditLog.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Experiments.AuditLog.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var result = await _userService.GetUsersAsync(new UserListRequestModel());
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.ErrorMessage);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] UserCreateRequestModel request)
    {
        var result = await _userService.CreateUserAsync(request);
        if (result.IsSuccess) return Ok(result.Data);

        return result.ErrorType == ErrorType.Conflict
            ? Conflict(result.ErrorMessage)
            : BadRequest(result.ErrorMessage);
    }
}
