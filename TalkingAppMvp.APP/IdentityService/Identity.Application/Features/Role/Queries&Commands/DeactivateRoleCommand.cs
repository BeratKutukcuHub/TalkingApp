using MediatR;

namespace TalkingAppMvp.APP.Identity.Application.Features.Role.Queries_Commands;

public record DeactivateRoleCommand(Guid RoleId) : IRequest<bool>;


