namespace TalkingAppMvp.APP.Identity.Application.Features.User.Responses;

public record RefreshTokenResponse(
    string AccessToken,
    string RefreshToken
);

