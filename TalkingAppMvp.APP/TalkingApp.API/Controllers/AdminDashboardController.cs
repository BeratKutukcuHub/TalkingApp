using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalkingAppMvp.APP.Analytics.Application.Features.Dashboard.Queries_Commands;
using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.APP.TalkingApp.API.Extensions;

namespace TalkingAppMvp.APP.TalkingApp.API.Controllers;

[ApiController]
[Route("api/admin/dashboard")]
public class AdminDashboardController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminDashboardController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("overview")]
    public async Task<IActionResult> GetOverview([FromQuery] DateTime from, [FromQuery] DateTime to, CancellationToken cancellationToken)
    {
        var query = new GetDashboardOverviewQuery(from, to);
        var result = await _mediator.Send(query, cancellationToken);

        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "DASHBOARD_OVERVIEW_SUCCESS",
            Datas = result
        };

        return await this.ToDynamicResponse(response);
    }
}
