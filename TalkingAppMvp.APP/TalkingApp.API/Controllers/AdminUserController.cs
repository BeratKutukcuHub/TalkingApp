using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalkingAppMvp.APP.TalkingApp.API.Extensions;
using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;
using TalkingAppMvp.APP.Identity.Application.Features.User.Queries_Commands;

namespace TalkingAppMvp.APP.TalkingApp.API.Controllers;

[ApiController]
[Route("api/admin/users")]
[Authorize(Roles = "Admin")]
public class AdminUserController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminUserController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{userId}/rooms")]
    public async Task<IActionResult> GetUserRooms(Guid userId, CancellationToken ct)
    {
        var query = new GetUserRoomsQuery(userId);
        var result = await _mediator.Send(query, ct);

        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "USER_ROOMS_RETRIEVED",
            Datas = result
        });
    }

    [HttpPost("{userId}/ban")]
    public async Task<IActionResult> BanUser(Guid userId, CancellationToken ct)
    {
        var command = new BanUserCommand { UserId = userId };
        await _mediator.Send(command, ct);

        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "USER_BANNED",
            Datas = new { UserId = userId }
        });
    }

    [HttpPost("{userId}/unban")]
    public async Task<IActionResult> UnbanUser(Guid userId, CancellationToken ct)
    {
        var command = new UnbanUserCommand { UserId = userId };
        await _mediator.Send(command, ct);

        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "USER_UNBANNED",
            Datas = new { UserId = userId }
        });
    }

    [HttpGet("{userId}/messages")]
    public async Task<IActionResult> GetUserMessages(Guid userId, CancellationToken ct)
    {
        var query = new GetUserMessagesQuery { UserId = userId };
        var result = await _mediator.Send(query, ct);

        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "USER_MESSAGES_RETRIEVED",
            Datas = result
        });
    }

    [HttpGet("{userId}/activity")]
    public async Task<IActionResult> GetUserActivity(Guid userId, CancellationToken ct)
    {
        var query = new GetUserActivityQuery { UserId = userId };
        var result = await _mediator.Send(query, ct);

        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "USER_ACTIVITY_RETRIEVED",
            Datas = result
        });
    }

    [HttpGet("statistics")]
    public async Task<IActionResult> GetUserStatistics(CancellationToken ct)
    {
        var query = new GetUserStatisticsQuery();
        var result = await _mediator.Send(query, ct);

        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "USER_STATISTICS_RETRIEVED",
            Datas = result
        });
    }
}