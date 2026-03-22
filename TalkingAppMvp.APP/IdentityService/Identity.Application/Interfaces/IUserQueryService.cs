using TalkingAppMvp.App.Shared.Application.Providers;
using TalkingAppMvp.APP.Identity.Domain.Enums;

namespace TalkingAppMvp.APP.Identity.Application.Interfaces;

public interface IUserQueryService
{
    Task<PaginationResult<UserSearchDto>> SearchUsersAsync(
        UserSearchFilter filter,
        Pagination pagination,
        CancellationToken ct);
}

public record UserSearchFilter(
    string? SearchTerm = null,
    int? MinAge = null,
    int? MaxAge = null,
    Gender? Gender = null,
    Guid? PlanId = null,
    string? Email = null,
    string? FirstName = null,
    string? LastName = null,
    string? Username = null,
    bool? IsActive = null
);

public record UserSearchDto(
    Guid Id,
    string Username,
    string Email,
    string FirstName,
    string LastName,
    string? PhoneNumber,
    Guid PlanId,
    bool IsActive,
    DateTime CreatedAt,
    int? Age,
    Gender? Gender
);
