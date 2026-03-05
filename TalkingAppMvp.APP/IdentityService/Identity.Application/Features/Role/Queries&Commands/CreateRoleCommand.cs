using MediatR;
using TalkingAppMvp.APP.Identity.Application.Features.Role.Responses;

namespace TalkingAppMvp.APP.Identity.Application.Features.Role.Queries_Commands;

public record CreateRoleCommand(
    string Name,
    string Description
) : IRequest<CreateRoleResponse>;


