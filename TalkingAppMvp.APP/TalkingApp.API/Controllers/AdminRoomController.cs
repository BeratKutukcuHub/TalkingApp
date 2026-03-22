using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalkingAppMvp.APP.TalkingApp.API.Extensions;
using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;

namespace TalkingAppMvp.APP.TalkingApp.API.Controllers;

[ApiController]
[Route("api/admin/rooms")]
[Authorize(Roles = "Admin")]
public class AdminRoomController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminRoomController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllRooms(CancellationToken ct)
    {
        var query = new GetAllRoomsQuery();
        var result = await _mediator.Send(query, ct);

        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "ALL_ROOMS_RETRIEVED",
            Datas = result
        });
    }

    [HttpPost("{roomId}/deactivate")]
    public async Task<IActionResult> DeactivateRoom(Guid roomId, CancellationToken ct)
    {
        var command = new DeactivateRoomCommand { RoomId = roomId };
        await _mediator.Send(command, ct);

        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "ROOM_DEACTIVATED",
            Datas = new { RoomId = roomId }
        });
    }

    [HttpPost("{roomId}/activate")]
    public async Task<IActionResult> ActivateRoom(Guid roomId, CancellationToken ct)
    {
        var command = new ActivateRoomCommand { RoomId = roomId };
        await _mediator.Send(command, ct);

        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "ROOM_ACTIVATED",
            Datas = new { RoomId = roomId }
        });
    }

    [HttpGet("{roomId}/members")]
    public async Task<IActionResult> GetRoomMembers(Guid roomId, CancellationToken ct)
    {
        var query = new GetRoomUsersQuery(roomId);
        var result = await _mediator.Send(query, ct);

        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "ROOM_MEMBERS_RETRIEVED",
            Datas = result
        });
    }

    [HttpDelete("{roomId}/members/{userId}")]
    public async Task<IActionResult> RemoveUserFromRoom(Guid roomId, Guid userId, CancellationToken ct)
    {
        var command = new RemoveUserFromRoomCommand { RoomId = roomId, UserId = userId };
        await _mediator.Send(command, ct);

        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "USER_REMOVED_FROM_ROOM",
            Datas = new { RoomId = roomId, UserId = userId }
        });
    }

    [HttpGet("statistics")]
    public async Task<IActionResult> GetRoomStatistics(CancellationToken ct)
    {
        var query = new GetRoomStatisticsQuery();
        var result = await _mediator.Send(query, ct);

        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "ROOM_STATISTICS_RETRIEVED",
            Datas = result
        });
    }
}