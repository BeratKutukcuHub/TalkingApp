using MediatR;
using Microsoft.AspNetCore.SignalR;
using TalkingAppMvp.App.Shared.Application.Events.Message;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.APP.TalkingApp.API.Hubs;

namespace TalkingAppMvp.APP.TalkingApp.API.Handlers;

public class UserInvitedToRoomEventHandler : INotificationHandler<UserInvitedToRoomEvent>
{
    private readonly IHubContext<MessageHub> _hubContext;
    private readonly ILogSerilog<UserInvitedToRoomEventHandler> _logger;

    public UserInvitedToRoomEventHandler(
        IHubContext<MessageHub> hubContext,
        ILogSerilog<UserInvitedToRoomEventHandler> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task Handle(UserInvitedToRoomEvent notification, CancellationToken cancellationToken)
    {
        var logSource = new LogSource(nameof(UserInvitedToRoomEventHandler), nameof(Handle));
        try
        {
            await _hubContext.Clients.User(notification.InvitedUserId.ToString())
                .SendAsync("InvitedToRoom", new
                {
                    RoomId = notification.RoomId,
                    InviterId = notification.UserId,
                    InvitedAt = notification.InvitedAt
                }, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.Error("Failed to notify invited user via SignalR", ex, logSource);
        }
    }
}