using MediatR;
using TalkingAppMvp.APP.Identity.Application.Features.User.Responses;

namespace TalkingAppMvp.APP.Identity.Application.Features.User.Queries_Commands;

public record RegisterUserCommand(
    string Username,
    string Email,
    string Password,
    string FirstName,
    string LastName
) : IRequest<RegisterUserResponse>;

