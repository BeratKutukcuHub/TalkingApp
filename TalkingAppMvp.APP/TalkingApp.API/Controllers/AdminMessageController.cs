using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalkingAppMvp.APP.TalkingApp.API.Extensions;
using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.APP.Message.Application.Features.Message.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;

namespace TalkingAppMvp.APP.TalkingApp.API.Controllers;

[ApiController]
[Route("api/admin/messages")]
[Authorize(Roles = "Admin")]
public class AdminMessageController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminMessageController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("rooms/{roomId}/messages")]
    public async Task<IActionResult> GetRoomMessagesAdmin(Guid roomId, [FromQuery] int page = 1, [FromQuery] int pageSize = 50, CancellationToken ct = default)
    {
        var query = new GetRoomMessagesQuery(roomId, page, pageSize);
        var result = await _mediator.Send(query, ct);

        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "ADMIN_ROOM_MESSAGES_RETRIEVED",
            Datas = result
        });
    }

    [HttpDelete("messages/{messageId}")]
    public async Task<IActionResult> DeleteMessage(Guid messageId, CancellationToken ct)
    {
        var command = new DeleteMessageCommand { MessageId = messageId };
        await _mediator.Send(command, ct);

        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "MESSAGE_DELETED",
            Datas = new { MessageId = messageId }
        });
    }

    [HttpGet("messages/flagged")]
    public async Task<IActionResult> GetFlaggedMessages(CancellationToken ct)
    {
        var query = new GetFlaggedMessagesQuery();
        var result = await _mediator.Send(query, ct);

        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "FLAGGED_MESSAGES_RETRIEVED",
            Datas = result
        });
    }

    [HttpGet("statistics")]
    public async Task<IActionResult> GetMessageStatistics(CancellationToken ct)
    {
        var query = new GetMessageStatisticsQuery();
        var result = await _mediator.Send(query, ct);

        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "MESSAGE_STATISTICS_RETRIEVED",
            Datas = result
        });
    }
}