namespace TalkingAppMvp.APP.Identity.Application.Features.User.Responses;

public record GetUserResponse(
    Guid Id,
    string Username,
    string Email,
    string FirstName,
    string LastName,
    DateTime CreatedAt
);

