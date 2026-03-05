using MediatR;

namespace TalkingAppMvp.APP.Identity.Application.Features.Role.Queries_Commands;

public record RemoveRoleFromUserCommand(
    Guid UserId,
    Guid RoleId
) : IRequest<bool>;


