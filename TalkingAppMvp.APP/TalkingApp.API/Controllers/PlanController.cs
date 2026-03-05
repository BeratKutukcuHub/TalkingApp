using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.APP.Subscriber.Application.Features.Plan.Queries_Commands;
using TalkingAppMvp.APP.TalkingApp.API.Extensions;

namespace TalkingAppMvp.APP.TalkingApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlanController : ControllerBase
{
    private readonly IMediator _mediator;

    public PlanController(IMediator mediator)
    {
        _mediator = mediator;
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
