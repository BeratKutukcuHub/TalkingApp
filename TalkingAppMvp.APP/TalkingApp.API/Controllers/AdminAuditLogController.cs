using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.APP.Analytics.Application.Interfaces;
using TalkingAppMvp.APP.TalkingApp.API.Extensions;

namespace TalkingAppMvp.APP.TalkingApp.API.Controllers;

[ApiController]
[Route("api/admin/auditlogs")]
[Authorize(Roles = "Admin")]
public class AdminAuditLogController : ControllerBase
{
    private readonly IAuditLogService _auditLogService;

    public AdminAuditLogController(IAuditLogService auditLogService)
    {
        _auditLogService = auditLogService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAuditLogs(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] string? serviceType,
        [FromQuery] Guid? userId,
        [FromQuery] string? entityName,
        [FromQuery] Guid? entityId,
        CancellationToken cancellationToken)
    {
        var start = startDate ?? DateTime.UtcNow.AddDays(-30);
        var end = endDate ?? DateTime.UtcNow;

        IEnumerable<TalkingAppMvp.App.Shared.Domain.AuditLog> result;

        if (!string.IsNullOrEmpty(entityName) && entityId.HasValue)
        {
            result = await _auditLogService.GetByEntityAsync(entityName, entityId.Value, cancellationToken);
        }
        else if (userId.HasValue)
        {
            result = await _auditLogService.GetByUserIdAsync(userId.Value, start, end, cancellationToken);
        }
        else if (!string.IsNullOrEmpty(serviceType))
        {
            result = await _auditLogService.GetByServiceTypeAsync(serviceType, start, end, cancellationToken);
        }
        else
        {
            result = await _auditLogService.GetAllAsync(start, end, cancellationToken);
        }

        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "AUDIT_LOGS_RETRIEVED",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }

    [HttpGet("services")]
    public async Task<IActionResult> GetServiceTypes(CancellationToken cancellationToken)
    {
        var serviceTypes = new[] { "Identity", "Message", "Order", "Payment", "Subscriber", "Report" };
        
        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "SERVICE_TYPES_RETRIEVED",
            Datas = serviceTypes
        };
        return await this.ToDynamicResponse(response);
    }
}