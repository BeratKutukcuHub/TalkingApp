using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.APP.Subscriber.Application.Features.Plan.Queries_Commands;
using TalkingAppMvp.APP.TalkingApp.API.Extensions;

namespace TalkingAppMvp.APP.TalkingApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PlanManagementController : ControllerBase
{
    private readonly IMediator _mediator;

    public PlanManagementController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreatePlan([FromBody] CreatePlanCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        var response = new ResponseType<object>
        {
            StatusCode = 201,
            Code = "PLAN_CREATED",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }

    [HttpPut]
    public async Task<IActionResult> UpdatePlan([FromBody] UpdatePlanCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "PLAN_UPDATED",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }

    [HttpPut("activate")]
    public async Task<IActionResult> ActivatePlan([FromBody] ActivatePlanCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "PLAN_ACTIVATED",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }

    [HttpPut("deactivate")]
    public async Task<IActionResult> DeactivatePlan([FromBody] DeactivatePlanCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "PLAN_DEACTIVATED",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }
}
