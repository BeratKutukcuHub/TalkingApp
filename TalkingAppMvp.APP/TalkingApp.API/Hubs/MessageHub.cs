using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Subscriber.Domain.Exceptions;
using TalkingAppMvp.APP.Message.Domain.Enums;
using TalkingAppMvp.APP.Message.Domain.Exceptions;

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

    private Task SendErrorAsync(string code, string message, object? details = null)
    {
        return Clients.Caller.SendAsync("Error", new
        {
            Code = code,
            Message = message,
            Details = details
        });
    }

    public override async Task OnConnectedAsync()
    {
        var logSource = new LogSource(nameof(MessageHub), nameof(OnConnectedAsync));
        var userId = _currentUser.Id;

        if (userId == Guid.Empty)
        {
            _logger.Warning("User connected without valid UserId - ConnectionId: {ConnectionId}", 
                logSource, Context.ConnectionId);
            await SendErrorAsync("AUTH_REQUIRED", "Authentication required");
            Context.Abort();
            return;
        }

        try
        {
            var userRooms = await _roomMemberService.GetUserRoomsAsync(userId);
            foreach (var room in userRooms)
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, room.Id.ToString());
            }
        }
        catch (Exception ex)
        {
            _logger.Error("Failed to auto-join user rooms during connection", ex, logSource);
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
            await SendErrorAsync("AUTH_REQUIRED", "Authentication required");
            return;
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            await SendErrorAsync("MESSAGE_EMPTY", "Message cannot be empty");
            return;
        }

        if (!Guid.TryParse(roomId, out var roomGuid))
        {
            await SendErrorAsync("INVALID_ROOM_ID", "Invalid room ID", new { RoomId = roomId });
            return;
        }

        try
        {
            var isMember = await _roomMemberService.IsMemberOfRoomAsync(roomGuid, userId);
            if (!isMember)
            {
                await SendErrorAsync("ROOM_ACCESS_DENIED", "You are not a member of this room");
                return;
            }

            var chatMessage = await _chatMessageService.SendMessageDirectAsync(roomGuid, userId, message, null);

            await Clients.Group(roomId).SendAsync("ReceiveMessage", new
            {
                Id = chatMessage.Id,
                RoomId = roomGuid,
                UserId = userId,
                Username = _currentUser.Username,
                Content = message,
                SentAt = chatMessage.SentAt,
                SequenceNumber = chatMessage.SequenceNumber
            });
        }
        catch (UsageLimitExceededException ex)
        {
            _logger.Warning("Message limit exceeded for user {UserId}: {ErrorMessage}", logSource, userId, ex.Message);
            await Clients.Caller.SendAsync("QuotaExceeded", new
            {
                Success = false,
                Type = "MessageLimit",
                ErrorMessage = ex.Message,
                RemainingLimit = 0,
                UpgradeMessage = "Upgrade your plan to send more messages"
            });
        }
        catch (MessageSequenceException ex)
        {
            _logger.Error("Message sequence error for user {UserId} in room {RoomId}: {ErrorMessage}", 
                ex, logSource, userId, roomId, ex.Message);
            await SendErrorAsync("MESSAGE_SEQUENCE_ERROR", "Message sequencing error. Please try again.");
        }
        catch (Exception ex)
        {
            _logger.Error("Failed to send message to room {RoomId}", ex, logSource, roomId);
            await SendErrorAsync("MESSAGE_SEND_FAILED", "Failed to send message");
        }
    }

    public async Task JoinRoom(string roomId)
    {
        var logSource = new LogSource(nameof(MessageHub), nameof(JoinRoom));
        var userId = _currentUser.Id;

        if (userId == Guid.Empty)
        {
            await SendErrorAsync("AUTH_REQUIRED", "Authentication required");
            return;
        }

        if (!Guid.TryParse(roomId, out var roomGuid))
        {
            await SendErrorAsync("INVALID_ROOM_ID", "Invalid room ID", new { RoomId = roomId });
            return;
        }

        try
        {
            var isMember = await _roomMemberService.IsMemberOfRoomAsync(roomGuid, userId);

            if (!isMember)
            {
                await SendErrorAsync("ROOM_ACCESS_DENIED", "You are not a member of this room");
                return;
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
            
            await Clients.GroupExcept(roomId, Context.ConnectionId).SendAsync("UserJoinedRoom", new
            {
                RoomId = roomGuid,
                UserId = userId,
                Username = _currentUser.Username
            });

            await Clients.Caller.SendAsync("RoomJoined", new
            {
                RoomId = roomGuid,
                Success = true
            });
        }
        catch (UsageLimitExceededException ex)
        {
            _logger.Warning("Room join limit exceeded for user {UserId}: {ErrorMessage}", logSource, userId, ex.Message);
            await Clients.Caller.SendAsync("QuotaExceeded", new
            {
                Success = false,
                Type = "RoomJoinLimit",
                ErrorMessage = ex.Message,
                RemainingLimit = 0,
                UpgradeMessage = "Upgrade your plan to join more rooms"
            });
        }
        catch (Exception ex)
        {
            _logger.Error("Failed to join room {RoomId}", ex, logSource, roomId);
            await SendErrorAsync("ROOM_JOIN_FAILED", "Failed to join room");
        }
    }

    public async Task LeaveRoom(string roomId)
    {
        var logSource = new LogSource(nameof(MessageHub), nameof(LeaveRoom));
        var userId = _currentUser.Id;

        if (userId == Guid.Empty)
        {
            await SendErrorAsync("AUTH_REQUIRED", "Authentication required");
            return;
        }

        if (!Guid.TryParse(roomId, out var roomGuid))
        {
            await SendErrorAsync("INVALID_ROOM_ID", "Invalid room ID", new { RoomId = roomId });
            return;
        }

        try
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomId);
            
            await Clients.Group(roomId).SendAsync("UserLeftRoom", new
            {
                RoomId = roomGuid,
                UserId = userId,
                Username = _currentUser.Username
            });

            await Clients.Caller.SendAsync("RoomLeft", new
            {
                RoomId = roomGuid,
                Success = true
            });
        }
        catch (Exception ex)
        {
            _logger.Error("Failed to leave room {RoomId}", ex, logSource, roomId);
            await SendErrorAsync("ROOM_LEAVE_FAILED", "Failed to leave room");
        }
    }

    public async Task SendTypingIndicator(string roomId, bool isTyping)
    {
        var logSource = new LogSource(nameof(MessageHub), nameof(SendTypingIndicator));
        var userId = _currentUser.Id;

        if (userId == Guid.Empty)
        {
            await SendErrorAsync("AUTH_REQUIRED", "Authentication required");
            return;
        }

        try
        {
            if (!Guid.TryParse(roomId, out var roomGuid))
            {
                await SendErrorAsync("INVALID_ROOM_ID", "Invalid room ID", new { RoomId = roomId });
                return;
            }

            var isMember = await _roomMemberService.IsMemberOfRoomAsync(roomGuid, userId);
            if (!isMember)
            {
                await SendErrorAsync("ROOM_ACCESS_DENIED", "You are not a member of this room");
                return;
            }

            await Clients.GroupExcept(roomId, Context.ConnectionId).SendAsync("TypingIndicator",
                roomGuid,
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

    public async Task GetRoomMessages(string roomId, int? fromSequenceNumber = null, int pageSize = 50)
    {
        var logSource = new LogSource(nameof(MessageHub), nameof(GetRoomMessages));
        var userId = _currentUser.Id;

        if (userId == Guid.Empty)
        {
            await SendErrorAsync("AUTH_REQUIRED", "Authentication required");
            return;
        }

        if (!Guid.TryParse(roomId, out var roomGuid))
        {
            await SendErrorAsync("INVALID_ROOM_ID", "Invalid room ID", new { RoomId = roomId });
            return;
        }

        try
        {
            var isMember = await _roomMemberService.IsMemberOfRoomAsync(roomGuid, userId);
            if (!isMember)
            {
                await SendErrorAsync("ROOM_ACCESS_DENIED", "You are not a member of this room");
                return;
            }

            var messages = await _chatMessageService.GetRoomMessagesBySequenceAsync(
                roomGuid, fromSequenceNumber, pageSize);

            await Clients.Caller.SendAsync("RoomMessages", new
            {
                RoomId = roomId,
                Messages = messages.Select(m => new
                {
                    Id = m.Id,
                    SenderId = m.SenderId,
                    Content = m.Content,
                    SentAt = m.SentAt,
                    SequenceNumber = m.SequenceNumber,
                    Status = m.Status.ToString()
                }),
                FromSequenceNumber = fromSequenceNumber,
                PageSize = pageSize,
                HasMore = messages.Count() == pageSize
            });
        }
        catch (InvalidMessageRangeException ex)
        {
            _logger.Warning("Invalid message range for room {RoomId}: {ErrorMessage}", logSource, roomId, ex.Message);
            await SendErrorAsync("INVALID_MESSAGE_RANGE", "Invalid message range", new { ex.Message, PageSize = pageSize });
        }
        catch (Exception ex)
        {
            _logger.Error("Failed to get room messages for room {RoomId}", ex, logSource, roomId);
            await SendErrorAsync("ROOM_MESSAGES_FAILED", "Failed to get room messages");
        }
    }

    public async Task MarkMessagesAsRead(string roomId, int lastReadSequenceNumber)
    {
        var logSource = new LogSource(nameof(MessageHub), nameof(MarkMessagesAsRead));
        var userId = _currentUser.Id;

        if (userId == Guid.Empty)
        {
            await SendErrorAsync("AUTH_REQUIRED", "Authentication required");
            return;
        }

        if (!Guid.TryParse(roomId, out var roomGuid))
        {
            await SendErrorAsync("INVALID_ROOM_ID", "Invalid room ID", new { RoomId = roomId });
            return;
        }

        try
        {
            var isMember = await _roomMemberService.IsMemberOfRoomAsync(roomGuid, userId);
            if (!isMember)
            {
                await SendErrorAsync("ROOM_ACCESS_DENIED", "You are not a member of this room");
                return;
            }

            await _roomMemberService.UpdateLastReadSequenceAsync(roomGuid, userId, lastReadSequenceNumber);

            await Clients.Caller.SendAsync("MessagesMarkedAsRead", new
            {
                RoomId = roomGuid,
                LastReadSequenceNumber = lastReadSequenceNumber,
                Success = true
            });
        }
        catch (Exception ex)
        {
            _logger.Error("Failed to mark messages as read for room {RoomId}", ex, logSource, roomId);
            await SendErrorAsync("ROOM_MARK_READ_FAILED", "Failed to mark messages as read");
        }
    }

    public async Task CreateRoom(string name, string roomType, string? avatar = null)
    {
        var logSource = new LogSource(nameof(MessageHub), nameof(CreateRoom));
        var userId = _currentUser.Id;

        if (userId == Guid.Empty)
        {
            await SendErrorAsync("AUTH_REQUIRED", "Authentication required");
            return;
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            await SendErrorAsync("ROOM_NAME_REQUIRED", "Room name cannot be empty");
            return;
        }

        try
        {
            if (!Enum.TryParse<RoomType>(roomType, true, out var type))
            {
                await SendErrorAsync("INVALID_ROOM_TYPE", "Invalid room type", new { RoomType = roomType });
                return;
            }

            var room = await _roomService.CreateRoomDirectAsync(name, type, userId, avatar);

            await Clients.Caller.SendAsync("RoomCreated", new
            {
                RoomId = room.Id,
                Name = room.Name,
                Type = room.Type.ToString(),
                CreatedAt = room.CreatedAt,
                Success = true
            });
        }
        catch (UsageLimitExceededException ex)
        {
            _logger.Warning("Room creation limit exceeded for user {UserId}: {ErrorMessage}", logSource, userId, ex.Message);
            await Clients.Caller.SendAsync("QuotaExceeded", new
            {
                Success = false,
                Type = "RoomCreationLimit",
                ErrorMessage = ex.Message,
                RemainingLimit = 0,
                UpgradeMessage = "Upgrade your plan to create more rooms"
            });
        }
        catch (Exception ex)
        {
            _logger.Error("Failed to create room via SignalR", ex, logSource);
            await SendErrorAsync("ROOM_CREATE_FAILED", "Failed to create room");
        }
    }

    public async Task SendAIMessage(string message, string? context = null)
    {
        var logSource = new LogSource(nameof(MessageHub), nameof(SendAIMessage));
        var userId = _currentUser.Id;

        if (userId == Guid.Empty)
        {
            await SendErrorAsync("AUTH_REQUIRED", "Authentication required");
            return;
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            await SendErrorAsync("MESSAGE_EMPTY", "AI message cannot be empty");
            return;
        }

        try
        {
            var aiResponse = $"AI Response to: {message}";
            var messageId = Guid.NewGuid().ToString();
            var timestamp = DateTime.UtcNow;

            await Clients.Caller.SendAsync("AIMessageResponse", new
            {
                Response = aiResponse,
                MessageId = messageId,
                Timestamp = timestamp,
                Success = true
            });
        }
        catch (UsageLimitExceededException ex)
        {
            _logger.Warning("AI message limit exceeded for user {UserId}: {ErrorMessage}", logSource, userId, ex.Message);
            await Clients.Caller.SendAsync("QuotaExceeded", new
            {
                Success = false,
                Type = "AIMessageLimit",
                ErrorMessage = ex.Message,
                RemainingLimit = 0,
                UpgradeMessage = "Upgrade your plan to send more AI messages"
            });
        }
        catch (Exception ex)
        {
            _logger.Error("Failed to send AI message", ex, logSource);
            await SendErrorAsync("AI_MESSAGE_FAILED", "Failed to send AI message");
        }
    }
}
