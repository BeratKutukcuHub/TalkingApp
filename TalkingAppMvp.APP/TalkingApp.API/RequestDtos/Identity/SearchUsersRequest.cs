using TalkingAppMvp.APP.Identity.Domain.Enums;

namespace TalkingAppMvp.APP.TalkingApp.API.RequestDtos.Identity;

public record SearchUsersRequest(
    string? SearchTerm = null,
    int? MinAge = null,
    int? MaxAge = null,
    Gender? Gender = null,
    Guid? PlanId = null,
    string? Email = null,
    string? FirstName = null,
    string? LastName = null,
    string? Username = null,
    bool? IsActive = null,
    int PageNumber = 1,
    int PageSize = 50
);
