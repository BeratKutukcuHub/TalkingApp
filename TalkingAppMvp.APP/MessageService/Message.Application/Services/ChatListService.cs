using TalkingAppMvp.APP.Message.Application.DTOs;
using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.APP.Message.Domain.Exceptions;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Providers;

namespace TalkingAppMvp.APP.Message.Application.Services;

public class ChatListService : IChatListService
{
    private readonly IRoomMemberRepository _roomMemberRepository;
    private readonly IChatMessageRepository _chatMessageRepository;
    private readonly IServiceContext _context;
    private readonly ILogSerilog<ChatListService> _logger;

    public ChatListService(
        IRoomMemberRepository roomMemberRepository,
        IChatMessageRepository chatMessageRepository,
        IServiceContext context,
        ILogSerilog<ChatListService> logger)
    {
        _roomMemberRepository = roomMemberRepository;
        _chatMessageRepository = chatMessageRepository;
        _context = context;
        _logger = logger;
    }

    public async Task<List<ChatListItemDto>> GetUserChatListAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(ChatListService), nameof(GetUserChatListAsync));
        _logger.Information($"Getting chat list for user: {userId}", logSource);

        try
        {
            var userRoomsWithDetails = await _roomMemberRepository.GetUserRoomsWithDetailsAsync(userId, cancellationToken);
            var chatListItems = new List<ChatListItemDto>();

            foreach (var roomDetail in userRoomsWithDetails)
            {
                var roomData = (dynamic)roomDetail;
                var roomId = (Guid)roomData.RoomId;
                var roomName = (string)roomData.RoomName;
                var avatar = (string?)roomData.Avatar;
                var lastMessageAt = (DateTime?)roomData.LastMessageAt;
                var isActive = (bool)roomData.IsActive;
                var memberCount = (int)roomData.MemberCount;
                var roomType = (string)roomData.Type;

                // skip inactive rooms (deleted/archived) or memberships
                if (!isActive)
                    continue;

                if (string.Equals(roomType, "Direct", StringComparison.OrdinalIgnoreCase) && memberCount < 2)
                {
                    continue;
                }

                // Get last message content and sender
                string? lastMessageContent = null;
                string? lastSenderName = null;
                
                if (lastMessageAt.HasValue)
                {
                    var lastMessage = await GetLastMessageForRoomAsync(roomId, cancellationToken);
                    if (lastMessage != null)
                    {
                        lastMessageContent = lastMessage.Content;
                        lastSenderName = await GetSenderNameAsync(lastMessage.SenderId, cancellationToken);
                    }
                }

                // Calculate unread count
                var unreadCount = await _chatMessageRepository.GetUnreadCountAsync(roomId, 
                    await GetUserLastReadTimeAsync(userId, roomId, cancellationToken), cancellationToken);

                var chatListItem = new ChatListItemDto(
                    roomId,
                    roomName,
                    avatar,
                    lastMessageContent,
                    lastMessageAt,
                    lastSenderName,
                    unreadCount,
                    isActive
                );

                chatListItems.Add(chatListItem);
            }

            // Order by last message timestamp (most recent first)
            var orderedChatList = chatListItems
                .OrderByDescending(item => item.LastMessageAt ?? DateTime.MinValue)
                .ToList();

            _logger.Information($"Successfully retrieved chat list with {orderedChatList.Count} items for user: {userId}", logSource);
            return orderedChatList;
        }
        catch (Exception ex)
        {
            _logger.Error($"Error getting chat list for user {userId}: {ex.Message}", ex, logSource);
            throw new ChatListAccessException(userId, nameof(ChatListService), nameof(GetUserChatListAsync));
        }
    }

    public async Task<ChatListItemDto?> GetChatListItemAsync(Guid userId, Guid roomId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(ChatListService), nameof(GetChatListItemAsync));
        _logger.Information($"Getting chat list item for user: {userId}, room: {roomId}", logSource);

        try
        {
            var member = await _roomMemberRepository.GetMemberAsync(roomId, userId, cancellationToken);
            if (member == null || !member.IsActive)
                return null;

            var roomDetails = await _roomMemberRepository.GetUserRoomsWithDetailsAsync(userId, cancellationToken);
            var roomDetail = roomDetails.FirstOrDefault(r => ((dynamic)r).RoomId == roomId);
            
            if (roomDetail == null)
                return null;

            var roomData = (dynamic)roomDetail;
            var roomName = (string)roomData.RoomName;
            var avatar = (string?)roomData.Avatar;
            var lastMessageAt = (DateTime?)roomData.LastMessageAt;
            var isActive = (bool)roomData.IsActive;
            var memberCount = (int)roomData.MemberCount;
            var roomType = (string)roomData.Type;

            // enforce active flag before producing a dto
            if (!isActive)
                return null;

            if (string.Equals(roomType, "Direct", StringComparison.OrdinalIgnoreCase) && memberCount < 2)
                return null;

            // Get last message content and sender
            string? lastMessageContent = null;
            string? lastSenderName = null;
            
            if (lastMessageAt.HasValue)
            {
                var lastMessage = await GetLastMessageForRoomAsync(roomId, cancellationToken);
                if (lastMessage != null)
                {
                    lastMessageContent = lastMessage.Content;
                    lastSenderName = await GetSenderNameAsync(lastMessage.SenderId, cancellationToken);
                }
            }

            // Calculate unread count
            var unreadCount = await _chatMessageRepository.GetUnreadCountAsync(roomId, 
                await GetUserLastReadTimeAsync(userId, roomId, cancellationToken), cancellationToken);

            return new ChatListItemDto(
                roomId,
                roomName,
                avatar,
                lastMessageContent,
                lastMessageAt,
                lastSenderName,
                unreadCount,
                isActive
            );
        }
        catch (Exception ex)
        {
            _logger.Error($"Error getting chat list item for user {userId}, room {roomId}: {ex.Message}", ex, logSource);
            return null;
        }
    }

    public async Task UpdateChatListOnNewMessageAsync(Guid roomId, ChatMessage message, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(ChatListService), nameof(UpdateChatListOnNewMessageAsync));
        _logger.Information($"Updating chat list for new message in room: {roomId}", logSource);

        // This method can be used to trigger real-time updates or cache invalidation
        // For now, it's a placeholder for future real-time functionality
        _logger.Information($"Chat list update triggered for room: {roomId}, message: {message.Id}", logSource);
    }

    private async Task<ChatMessage?> GetLastMessageForRoomAsync(Guid roomId, CancellationToken cancellationToken)
    {
        var messages = await _chatMessageRepository.GetRoomMessagesAsync(roomId, 0, 1, cancellationToken);
        return messages.FirstOrDefault();
    }

    private async Task<string?> GetSenderNameAsync(Guid senderId, CancellationToken cancellationToken)
    {
        // This would typically call a user service to get the sender's name
        // For now, return a placeholder or the ID as string
        return $"User_{senderId.ToString()[..8]}";
    }

    private async Task<DateTime> GetUserLastReadTimeAsync(Guid userId, Guid roomId, CancellationToken cancellationToken)
    {
        var member = await _roomMemberRepository.GetMemberAsync(roomId, userId, cancellationToken);
        return member?.LastReadAt ?? DateTime.MinValue;
    }
}
