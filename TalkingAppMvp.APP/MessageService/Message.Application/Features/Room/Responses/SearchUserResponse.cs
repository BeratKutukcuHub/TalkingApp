namespace TalkingAppMvp.APP.Message.Application.Features.Room.Responses;

public record SearchUserResponse(
    Guid UserId,
    string Username,
    string Email
);
