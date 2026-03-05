using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Domain.Enums;

namespace TalkingAppMvp.APP.Identity.Application.Services;

public interface IProfileService : IGenericService<Domain.Entities.Profile>
{
    Task<Domain.Entities.Profile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken, bool tracking = false);
    Task<Guid> CreateProfileAsync(Guid userId, CancellationToken cancellationToken);
    Task<Guid> UpdateProfileAsync(Guid userId, string? bio, string? avatarUrl, string? phoneNumber, DateTime? dateOfBirth, Gender? gender, CancellationToken cancellationToken);
}
