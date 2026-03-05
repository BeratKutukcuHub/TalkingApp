using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.APP.Message.Application.Interfaces;

namespace TalkingAppMvp.APP.TalkingApp.API.Hubs;

[Authorize]
public class MessageHub : Hub
{
    private readonly ICurrentUser _currentUser;
    private readonly IChatMessageService _chatMessageService;
    private readonly IRoomService _roomService;
    private readonly IRoomMemberService _roomMemberService;
    private readonly ILogSerilog<MessageHub> _logger;

    public MessageHub(
        ICurrentUser currentUser,
        IChatMessageService chatMessageService,
        IRoomService roomService,
        IRoomMemberService roomMemberService,
        ILogSerilog<MessageHub> logger)
    {
        _currentUser = currentUser;
        _chatMessageService = chatMessageService;
        _roomService = roomService;
        _roomMemberService = roomMemberService;
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        var logSource = new LogSource(nameof(MessageHub), nameof(OnConnectedAsync));
        var userId = _currentUser.Id;

        if (userId == Guid.Empty)
        {
            _logger.Warning("User connected without valid UserId", logSource);
            Context.Abort();
            return;
        }

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var logSource = new LogSource(nameof(MessageHub), nameof(OnDisconnectedAsync));

        if (exception != null)
        {
            _logger.Error("User disconnected with exception", exception, logSource);
        }

        await base.OnDisconnectedAsync(exception);
    }

    public async Task SendMessage(string roomId, string message)
    {
        var logSource = new LogSource(nameof(MessageHub), nameof(SendMessage));
        var userId = _currentUser.Id;

        if (userId == Guid.Empty)
        {
            _logger.Warning("SendMessage called without valid UserId", logSource);
            return;
        }

        try
        {
            var chatMessage = await _chatMessageService.SendMessageAsync(Guid.Parse(roomId), userId, message, null);

            await Clients.Group(roomId).SendAsync("ReceiveMessage",
                chatMessage.Id,
                Guid.Parse(roomId),
                userId,
                "User",
                message,
                chatMessage.SentAt
            );
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("limit"))
        {
            _logger.Warning("Message limit exceeded for user {UserId}: {ErrorMessage}", logSource, userId, ex.Message);
            await Clients.Caller.SendAsync("QuotaExceeded", new
            {
                Type = "MessageLimit",
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.Error("Failed to send message to room {RoomId}", ex, logSource, roomId);
            await Clients.Caller.SendAsync("Error", "Failed to send message");
        }
    }

    public async Task JoinRoom(string roomId)
    {
        var logSource = new LogSource(nameof(MessageHub), nameof(JoinRoom));
        var userId = _currentUser.Id;

        if (userId == Guid.Empty)
        {
            _logger.Warning("JoinRoom called without valid UserId", logSource);
            return;
        }

        try
        {
            var isMember = await _roomMemberService.IsMemberOfRoomAsync(Guid.Parse(roomId), userId);

            if (!isMember)
            {
                _logger.Warning("User {UserId} is not a member of room {RoomId}", logSource, userId, roomId);
                await Clients.Caller.SendAsync("Error", "You are not a member of this room");
                return;
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
            await Clients.Group(roomId).SendAsync("UserJoinedRoom", Guid.Parse(roomId), userId, "User");
        }
        catch (Exception ex)
        {
            _logger.Error("Failed to join room {RoomId}", ex, logSource, roomId);
            await Clients.Caller.SendAsync("Error", "Failed to join room");
        }
    }

    public async Task LeaveRoom(string roomId)
    {
        var logSource = new LogSource(nameof(MessageHub), nameof(LeaveRoom));
        var userId = _currentUser.Id;

        if (userId == Guid.Empty)
        {
            _logger.Warning("LeaveRoom called without valid UserId", logSource);
            return;
        }

        try
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomId);
            await Clients.Group(roomId).SendAsync("UserLeftRoom", Guid.Parse(roomId), userId, "User");
        }
        catch (Exception ex)
        {
            _logger.Error("Failed to leave room {RoomId}", ex, logSource, roomId);
            await Clients.Caller.SendAsync("Error", "Failed to leave room");
        }
    }

    public async Task SendTypingIndicator(string roomId, bool isTyping)
    {
        var logSource = new LogSource(nameof(MessageHub), nameof(SendTypingIndicator));
        var userId = _currentUser.Id;

        if (userId == Guid.Empty)
        {
            _logger.Warning("SendTypingIndicator called without valid UserId", logSource);
            return;
        }

        try
        {
            await Clients.GroupExcept(roomId, Context.ConnectionId).SendAsync("TypingIndicator",
                Guid.Parse(roomId),
                userId,
                "User",
                isTyping
            );
        }
        catch (Exception ex)
        {
            _logger.Error("Failed to send typing indicator for room {RoomId}", ex, logSource, roomId);
        }
    }

    public async Task GetRoomMessages(string roomId, int page = 1, int pageSize = 50)
    {
        var logSource = new LogSource(nameof(MessageHub), nameof(GetRoomMessages));
        var userId = _currentUser.Id;

        if (userId == Guid.Empty)
        {
            _logger.Warning("GetRoomMessages called without valid UserId", logSource);
            return;
        }

        try
        {
            var skip = (page - 1) * pageSize;
            var messages = await _chatMessageService.GetRoomMessagesAsync(Guid.Parse(roomId), skip, pageSize);

            await Clients.Caller.SendAsync("RoomMessages", new
            {
                RoomId = roomId,
                Messages = messages,
                Page = page,
                PageSize = pageSize
            });
        }
        catch (Exception ex)
        {
            _logger.Error("Failed to get room messages for room {RoomId}", ex, logSource, roomId);
            await Clients.Caller.SendAsync("Error", "Failed to get room messages");
        }
    }
}