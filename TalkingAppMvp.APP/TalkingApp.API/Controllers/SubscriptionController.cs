using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.APP.Subscriber.Application.Features.Subscription.Queries_Commands;
using TalkingAppMvp.APP.TalkingApp.API.Extensions;

namespace TalkingAppMvp.APP.TalkingApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SubscriptionController : ControllerBase
{
    private readonly IMediator _mediator;

    public SubscriptionController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetUserSubscription([FromQuery] Guid userId, CancellationToken cancellationToken)
    {
        var query = new GetUserSubscriptionQuery(userId);
        var result = await _mediator.Send(query, cancellationToken);
        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "SUBSCRIPTION_RETRIEVED",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }

    [HttpPut("upgrade")]
    public async Task<IActionResult> UpgradeSubscription([FromBody] UpgradeSubscriptionCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "SUBSCRIPTION_UPGRADED",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }

    [HttpDelete]
    public async Task<IActionResult> CancelSubscription([FromBody] CancelSubscriptionCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "SUBSCRIPTION_CANCELLED",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }
}
