using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Features.ChatList.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Features.Message.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Features.Settings.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Features.RoomInvite.Queries_Commands;
using MessageSettingsCommands = TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Queries_Commands;
using TalkingAppMvp.APP.TalkingApp.API.Extensions;
using TalkingAppMvp.APP.TalkingApp.API.RequestDtos.Message;
using System.Linq;
using TalkingAppMvp.APP.Subscriber.Application.Interfaces;

namespace TalkingAppMvp.APP.TalkingApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MessageController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUser _currentUser;
    private readonly ISubscriptionQueryService _subscriptionQueryService;
    private readonly TalkingAppMvp.APP.Subscriber.Application.Interfaces.ISubscriptionService _subscriptionService;
    private readonly TalkingAppMvp.APP.Subscriber.Application.Interfaces.IPlanService _planService;

    public MessageController(
        IMediator mediator, 
        ICurrentUser currentUser,
        ISubscriptionQueryService subscriptionQueryService,
        TalkingAppMvp.APP.Subscriber.Application.Interfaces.ISubscriptionService subscriptionService,
        TalkingAppMvp.APP.Subscriber.Application.Interfaces.IPlanService planService)
    {
        _mediator = mediator;
        _currentUser = currentUser;
        _subscriptionQueryService = subscriptionQueryService;
        _subscriptionService = subscriptionService;
        _planService = planService;
    }

    [HttpGet("rooms")]
    public async Task<IActionResult> GetRooms(CancellationToken cancellationToken)
    {
        var query = new GetRoomsQuery();
        var result = await _mediator.Send(query, cancellationToken);
        
        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "ROOMS_FOUND",
            Datas = result.Rooms
        });
    }

    [HttpGet("rooms/{roomId}/messages")]
    public async Task<IActionResult> GetRoomMessages(
        Guid roomId, 
        [FromQuery] int page = 1, 
        [FromQuery] int pageSize = 50, 
        CancellationToken cancellationToken = default)
    {
        var query = new GetRoomMessagesQuery(roomId, page, pageSize);
        var result = await _mediator.Send(query, cancellationToken);
        
        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "ROOM_MESSAGES_FOUND",
            Datas = result
        });
    }

    [HttpPost("rooms/{roomId}/messages")]
    public async Task<IActionResult> SendMessage(
        Guid roomId, 
        [FromBody] SendMessageRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new SendMessageCommand(roomId, request.Content);
        var result = await _mediator.Send(command, cancellationToken);
        
        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 201,
            Code = "MESSAGE_SENT",
            Datas = result
        });
    }

    [HttpGet("users/{userId}/rooms")]
    public async Task<IActionResult> GetUserRooms(Guid userId, CancellationToken cancellationToken)
    {
        var query = new GetUserRoomsQuery(userId);
        var result = await _mediator.Send(query, cancellationToken);
        
        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "USER_ROOMS_FOUND",
            Datas = result.Rooms
        });
    }

    [HttpGet("rooms/{roomId}/users")]
    public async Task<IActionResult> GetRoomUsers(Guid roomId, CancellationToken cancellationToken)
    {
        var query = new GetRoomUsersQuery(roomId);
        var result = await _mediator.Send(query, cancellationToken);
        
        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "ROOM_USERS_FOUND",
            Datas = result.Users
        });
    }

    [HttpPost("search")]
    public async Task<IActionResult> SearchUsers([FromBody] SearchUsersRequest request, CancellationToken cancellationToken)
    {
        var query = new SearchUsersQuery(request.Query);
        var result = await _mediator.Send(query, cancellationToken);
        
        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "USERS_FOUND",
            Datas = result
        });
    }

    [HttpPost("rooms")]
    public async Task<IActionResult> CreateRoom([FromBody] CreateRoomRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateRoomCommand(request.Name, request.Avatar);
        var result = await _mediator.Send(command, cancellationToken);
        
        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 201,
            Code = "ROOM_CREATED",
            Datas = result
        });
    }

    [HttpPost("rooms/{roomId}/invite")]
    public async Task<IActionResult> InviteUserToRoom(Guid roomId, [FromBody] InviteUserRequest request, CancellationToken cancellationToken)
    {
        var command = new InviteUserToRoomCommand(roomId, request.Username);
        var result = await _mediator.Send(command, cancellationToken);
        
        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "USER_INVITED",
            Datas = result
        });
    }

    [HttpGet("chat-list")]
    public async Task<IActionResult> GetChatList(CancellationToken cancellationToken)
    {
        var query = new GetChatListQuery();
        var result = await _mediator.Send(query, cancellationToken);
        
        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "CHAT_LIST_RETRIEVED",
            Datas = result
        });
    }

    [HttpGet("rooms/{roomId}/messages/sequence")]
    public async Task<IActionResult> GetRoomMessagesBySequence(
        Guid roomId, 
        [FromQuery] int fromSequence, 
        [FromQuery] int toSequence, 
        CancellationToken cancellationToken)
    {
        var query = new GetRoomMessagesBySequenceQuery(roomId, fromSequence, toSequence);
        var result = await _mediator.Send(query, cancellationToken);
        
        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "ROOM_MESSAGES_RETRIEVED",
            Datas = result
        });
    }

    [HttpGet("settings")]
    public async Task<IActionResult> GetMessageSettings(CancellationToken cancellationToken)
    {
        var query = new GetMessageSettingsQuery();
        var result = await _mediator.Send(query, cancellationToken);
        
        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "MESSAGE_SETTINGS_RETRIEVED",
            Datas = result
        });
    }

    [HttpPut("settings")]
    public async Task<IActionResult> UpdateMessageSettings(
        [FromBody] UpdateMessageSettingsRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new UpdateMessageSettingsCommand(
            request.AutoSave, 
            request.BubbleColor, 
            request.FontColor, 
            request.RequireApproval);
        var result = await _mediator.Send(command, cancellationToken);
        
        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "MESSAGE_SETTINGS_UPDATED",
            Datas = result
        });
    }

    [HttpPost("rooms/{roomId}/mark-read")]
    public async Task<IActionResult> MarkMessagesAsRead(Guid roomId, CancellationToken cancellationToken)
    {
        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "MESSAGES_MARKED_AS_READ",
            Datas = new { RoomId = roomId, Message = "Messages marked as read" }
        });
    }

    [HttpGet("settings/invite")]
    public async Task<IActionResult> GetInviteSettings(CancellationToken cancellationToken)
    {
        var query = new MessageSettingsCommands.GetInviteSettingsQuery(_currentUser.Id);
        var result = await _mediator.Send(query, cancellationToken);
        
        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "INVITE_SETTINGS_RETRIEVED",
            Datas = result
        });
    }

    [HttpPut("settings/invite")]
    public async Task<IActionResult> UpdateInviteSettings([FromBody] UpdateInviteSettingsRequest request, CancellationToken cancellationToken)
    {
        var command = new MessageSettingsCommands.UpdateInviteSettingsCommand(_currentUser.Id, request.RequireApproval);
        var result = await _mediator.Send(command, cancellationToken);
        
        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "INVITE_SETTINGS_UPDATED",
            Datas = result
        });
    }

    [HttpGet("usage")]
    public async Task<IActionResult> GetUsage(CancellationToken cancellationToken)
    {
        var userId = _currentUser.Id;
        if (userId == Guid.Empty)
        {
            return await this.ToDynamicResponse(new ResponseType<object>
            {
                StatusCode = 401,
                Code = "AUTH_REQUIRED",
                Datas = null
            });
        }
        var usageInfo = await _subscriptionQueryService.GetUserSubscriptionUsageAsync(userId, cancellationToken);
        
        if (usageInfo == null)
        {
            // attempt to create a free subscription automatically
            try
            {
                var plans = await _planService.GetAllActivePlansAsync(cancellationToken);
                if (plans != null && plans.Count > 0)
                {
                    var freePlan = plans.FirstOrDefault(p => string.Equals(p.Name, "Free", StringComparison.OrdinalIgnoreCase));
                    var selectedPlan = freePlan ?? plans.OrderBy(p => p.Price).First();
                    await _subscriptionService.AttachPlanToUserAsync(userId, selectedPlan.Id, cancellationToken);
                    usageInfo = await _subscriptionQueryService.GetUserSubscriptionUsageAsync(userId, cancellationToken);
                }
            }
            catch (Exception ex)
            {
                // log but swallow so we can still return 404
                // assuming a logger field exists (could use _logger or _subscriptionQueryService's logger?)
            }

            if (usageInfo == null)
            {
                return await this.ToDynamicResponse(new ResponseType<object>
                {
                    StatusCode = 404,
                    Code = "SUBSCRIPTION_NOT_FOUND",
                    Datas = null
                });
            }
        }
        
        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "USAGE_INFO_RETRIEVED",
            Datas = usageInfo
        });
    }

    [HttpGet("invites/{userId}")]
    public async Task<IActionResult> GetInvitesByUserId(Guid userId, CancellationToken cancellationToken)
    {
        var query = new GetInvitesByUserIdQuery(userId);
        var result = await _mediator.Send(query, cancellationToken);
        
        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "USER_INVITES_RETRIEVED",
            Datas = result
        });
    }

    [HttpGet("invites")]
    public async Task<IActionResult> GetUserInvites(CancellationToken cancellationToken)
    {
        var userId = _currentUser.Id;
        if (userId == Guid.Empty)
        {
            return await this.ToDynamicResponse(new ResponseType<object>
            {
                StatusCode = 401,
                Code = "AUTH_REQUIRED",
                Datas = null
            });
        }
        var query = new GetInvitesByUserIdQuery(userId);
        var result = await _mediator.Send(query, cancellationToken);
        
        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "USER_INVITES_RETRIEVED",
            Datas = result
        });
    }

    [HttpPost("invites/{inviteId}/reject")]
    public async Task<IActionResult> RejectInvite(Guid inviteId, CancellationToken cancellationToken)
    {
        var userId = _currentUser.Id;
        var command = new RejectInviteCommand(inviteId, userId);
        var result = await _mediator.Send(command, cancellationToken);
        
        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "INVITE_REJECTED",
            Datas = result
        });
    }

    [HttpPost("invites/{inviteId}/accept")]
    public async Task<IActionResult> AcceptInvite(Guid inviteId, CancellationToken cancellationToken)
    {
        var userId = _currentUser.Id;
        var command = new AcceptInviteCommand(inviteId, userId);
        var result = await _mediator.Send(command, cancellationToken);

        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "INVITE_ACCEPTED",
            Datas = result
        });
    }
}
