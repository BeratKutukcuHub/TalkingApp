using MediatR;

namespace TalkingAppMvp.APP.Identity.Application.Features.Role.Queries_Commands;

public record ActivateRoleCommand(Guid RoleId) : IRequest<bool>;


