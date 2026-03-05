using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.APP.Order.Application.Features.Order.Queries_Commands;
using TalkingAppMvp.APP.TalkingApp.API.Extensions;

namespace TalkingAppMvp.APP.TalkingApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrderManagementController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrderManagementController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPut("status")]
    public async Task<IActionResult> UpdateOrderStatus([FromBody] UpdateOrderStatusCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "ORDER_STATUS_UPDATED",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }
}
