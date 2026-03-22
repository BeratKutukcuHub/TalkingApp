namespace TalkingAppMvp.APP.Message.Application.DTOs;

public record RoomMessagesResponse(
    List<MessageDto> Messages,
    int FromSequence,
    int ToSequence,
    bool HasMore
);