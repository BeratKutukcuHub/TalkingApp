namespace TalkingAppMvp.APP.Message.Application.Features.Room.Responses;

public record SendMessageResponse(
    Guid MessageId,
    Guid RoomId,
    string Content,
    DateTime SentAt
);