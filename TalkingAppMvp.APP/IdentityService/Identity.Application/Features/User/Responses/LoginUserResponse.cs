namespace TalkingAppMvp.APP.Identity.Application.Features.User.Responses;

public record LoginUserResponse(
    Guid UserId, 
    string AccessToken, 
    string RefreshToken,
    string Email,
    string Username,
    List<string> Roles
);

