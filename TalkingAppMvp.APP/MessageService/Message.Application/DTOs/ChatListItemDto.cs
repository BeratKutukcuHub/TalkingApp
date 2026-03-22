namespace TalkingAppMvp.APP.Message.Application.DTOs;

public record ChatListItemDto(
    Guid RoomId,
    string RoomName,
    string? Avatar,
    string? LastMessageContent,
    DateTime? LastMessageAt,
    string? LastSenderName,
    int UnreadCount,
    bool IsActive
);