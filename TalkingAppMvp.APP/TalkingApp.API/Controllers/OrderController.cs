using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.APP.Order.Application.Features.Order.Queries_Commands;
using TalkingAppMvp.APP.TalkingApp.API.Extensions;

namespace TalkingAppMvp.APP.TalkingApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrderController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUser _currentUser;

    public OrderController(IMediator mediator, ICurrentUser currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateOrder(
        [FromQuery] Guid planId,
        [FromQuery] string planName,
        [FromQuery] decimal planPrice,
        [FromQuery] string planDescription,
        CancellationToken cancellationToken)
    {
        var command = new CreateOrderCommand(planId, planName, planPrice, planDescription);
        var result = await _mediator.Send(command, cancellationToken);

        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "ORDER_CREATED",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrderById(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetOrderByIdQuery(id);
        var result = await _mediator.Send(query, cancellationToken);

        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "ORDER_RETRIEVED",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }
    [HttpGet("user")]
    public async Task<IActionResult> GetUserOrders(CancellationToken cancellationToken)
    {
        var query = new GetUserOrdersQuery(_currentUser.Id);
        var result = await _mediator.Send(query, cancellationToken);

        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "USER_ORDERS_RETRIEVED",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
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
