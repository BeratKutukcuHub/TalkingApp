namespace TalkingAppMvp.APP.Identity.Application.Features.Role.Responses;

public record GetRoleResponse(
    Guid Id,
    string Name,
    string Description,
    bool IsActive,
    DateTime CreatedAt
);

