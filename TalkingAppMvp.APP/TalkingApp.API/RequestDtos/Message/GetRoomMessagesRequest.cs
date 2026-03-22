namespace TalkingAppMvp.APP.TalkingApp.API.RequestDtos.Message;

public record GetRoomMessagesRequest(
    int FromSequence,
    int ToSequence);