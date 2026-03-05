using MediatR;
using TalkingAppMvp.APP.Identity.Application.Features.User.Responses;

namespace TalkingAppMvp.APP.Identity.Application.Features.User.Queries_Commands;

public record RefreshTokenCommand(
    string RefreshToken
) : IRequest<RefreshTokenResponse>;

