using MediatR;

namespace TalkingAppMvp.APP.Identity.Application.Features.Role.Queries_Commands;

public record AssignRoleToUserCommand(
    Guid UserId,
    Guid RoleId
) : IRequest<bool>;


