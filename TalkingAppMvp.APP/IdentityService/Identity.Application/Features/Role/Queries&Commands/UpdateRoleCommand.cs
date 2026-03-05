using MediatR;
using TalkingAppMvp.APP.Identity.Application.Features.Role.Responses;

namespace TalkingAppMvp.APP.Identity.Application.Features.Role.Queries_Commands;

public record UpdateRoleCommand(
    Guid RoleId,
    string Name,
    string Description
) : IRequest<UpdateRoleResponse>;


