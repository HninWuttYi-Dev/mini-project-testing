using Experiments.AuditLog.Domain.Features.AuditLogFeatures;
using Experiments.AuditLog.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Experiments.AuditLog.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuditLogsController : ControllerBase
{
    private readonly IAuditLogService _auditLogService;

    public AuditLogsController(IAuditLogService auditLogService)
    {
        _auditLogService = auditLogService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAuditLogs([FromQuery] AuditLogListRequestModel request)
    {
        var result = await _auditLogService.GetAuditLogsAsync(request);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.ErrorMessage);
    }
}
