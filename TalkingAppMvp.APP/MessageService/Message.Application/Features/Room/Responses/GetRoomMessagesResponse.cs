namespace TalkingAppMvp.APP.Message.Application.Features.Room.Responses;

public record GetRoomMessagesResponse(
    List<RoomMessageDto> Messages,
    int TotalCount,
    int Page,
    int PageSize
);

public record RoomMessageDto(
    Guid Id,
    Guid RoomId,
    Guid SenderId,
    string SenderUsername,
    string Content,
    DateTime SentAt,
    string Status
);