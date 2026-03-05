using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.APP.Payment.Application.Features.Payment.Queries_Commands;
using TalkingAppMvp.APP.TalkingApp.API.Extensions;

namespace TalkingAppMvp.APP.TalkingApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentController : ControllerBase
{
    private readonly IMediator _mediator;

    public PaymentController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("webhook")]
    [AllowAnonymous]
    public async Task<IActionResult> ProcessWebhook([FromBody] ProcessWebhookCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "WEBHOOK_PROCESSED",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }

    [HttpGet("order/{orderId}")]
    [Authorize]
    public async Task<IActionResult> GetPaymentByOrderId(Guid orderId, CancellationToken cancellationToken)
    {
        var query = new GetPaymentByOrderIdQuery(orderId);
        var result = await _mediator.Send(query, cancellationToken);

        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "PAYMENT_RETRIEVED",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }
}
