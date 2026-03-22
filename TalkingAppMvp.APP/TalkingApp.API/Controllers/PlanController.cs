using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.APP.Subscriber.Application.Features.Plan.Queries_Commands;
using TalkingAppMvp.APP.Subscriber.Application.Features.Plan.Responses;
using TalkingAppMvp.APP.Subscriber.Application.Interfaces;
using TalkingAppMvp.APP.TalkingApp.API.Extensions;

namespace TalkingAppMvp.APP.TalkingApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlanController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUser _currentUser;
    private readonly IPlanQueryService _planQueryService;

    public PlanController(
        IMediator mediator,
        ICurrentUser currentUser,
        IPlanQueryService planQueryService)
    {
        _mediator = mediator;
        _currentUser = currentUser;
        _planQueryService = planQueryService;
    }

    [HttpGet]
    public async Task<ActionResult<GetPlansResponse>> GetPlans(CancellationToken cancellationToken)
    {
        var query = new GetPlansQuery();
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("available")]
    [Authorize]
    public async Task<IActionResult> GetAvailablePlans(CancellationToken cancellationToken)
    {
        var userId = _currentUser.Id;
        var plans = await _planQueryService.GetAvailablePlansForUserAsync(userId, cancellationToken);
        
        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "AVAILABLE_PLANS_RETRIEVED",
            Datas = plans
        });
    }

    [HttpGet("active")]
    [AllowAnonymous]
    public async Task<IActionResult> GetAllActivePlans(CancellationToken cancellationToken)
    {
        var query = new GetAllActivePlansQuery();
        var result = await _mediator.Send(query, cancellationToken);
        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "ACTIVE_PLANS_RETRIEVED",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }
}
