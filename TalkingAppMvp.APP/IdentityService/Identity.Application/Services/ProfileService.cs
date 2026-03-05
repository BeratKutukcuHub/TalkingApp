using MassTransit;
using TalkingAppMvp.App.Shared.Application.Events;
using TalkingAppMvp.APP.Shared.Application.Events.Envelope;
using TalkingAppMvp.App.Shared.Application.Events.Message;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Services;
using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.App.Shared.Domain.Enums;
using TalkingAppMvp.APP.Identity.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Domain.Enums;
using TalkingAppMvp.APP.Identity.Domain.Exceptions;

namespace TalkingAppMvp.APP.Identity.Application.Services;

public class ProfileService : GenericService<Domain.Entities.Profile>, IProfileService
{
    private readonly IProfileRepository _profileRepository;
    private readonly IUserRepository _userRepository;
    private readonly IPublishEndpoint _publishEndpoint;

    public ProfileService(
        IProfileRepository profileRepository,
        IServiceContext context,
        ILogSerilog<Domain.Entities.Profile> logger,
        IUserRepository userRepository,
        IPublishEndpoint publishEndpoint) 
        : base(profileRepository, context, logger)
    {
        _profileRepository = profileRepository;
        _userRepository = userRepository;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<Domain.Entities.Profile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken, bool tracking = false)
    {
        return await _profileRepository.GetByUserIdAsync(userId, cancellationToken, tracking);
    }

    public async Task<Guid> CreateProfileAsync(Guid userId, CancellationToken cancellationToken)
    {
        await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);

            if (user == null)
            {
                Logger.Warning("Profile creation failed: User not found - {UserId}", new LogSource(nameof(ProfileService), nameof(CreateProfileAsync)), userId);
                throw new UserNotFoundException(
                    $"User with ID '{userId}' not found",
                    nameof(ProfileService),
                    nameof(CreateProfileAsync));
            }

            var existingProfile = await _profileRepository.GetByUserIdAsync(userId, cancellationToken);
            if (existingProfile != null)
            {
                Logger.Warning("Profile creation failed: Profile already exists - {UserId}", new LogSource(nameof(ProfileService), nameof(CreateProfileAsync)), userId);
                throw new DuplicateProfileException(
                    $"Profile for user '{userId}' already exists",
                    nameof(ProfileService),
                    nameof(CreateProfileAsync));
            }

            var profile = new Domain.Entities.Profile(userId);
            profile.SetAuditInfo(Context.CurrentUser.Id, isUpdate: false);

            await AddAsync(profile, cancellationToken);
            await Context.UnitOfWork.SaveChangesAsync(cancellationToken);

            await _publishEndpoint.Publish(new AuditLogEvent(
                ServiceType: "Identity",
                EntityName: nameof(Domain.Entities.Profile),
                EntityId: profile.Id.ToString(),
                Action: "CREATE",
                OldValues: null,
                NewValues: $"Profile created for UserId: {userId}",
                UserId: Context.CurrentUser.Id,
                IpAddress: Context.CurrentUser.IpAddress,
                UserAgent: Context.CurrentUser.UserAgent
            ), cancellationToken);

            await Context.UnitOfWork.SaveChangesAsync(cancellationToken);

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            return profile.Id;
        }
        catch
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Guid> UpdateProfileAsync(Guid userId, string? bio, string? avatarUrl, string? phoneNumber, DateTime? dateOfBirth, Gender? gender, CancellationToken cancellationToken)
    {
        await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var profile = await _profileRepository.GetByUserIdAsync(userId, cancellationToken, tracking: true);

            if (profile == null)
            {
                Logger.Warning("Profile update failed: Profile not found - {UserId}", new LogSource(nameof(ProfileService), nameof(UpdateProfileAsync)), userId);
                throw new ProfileNotFoundException(
                    $"Profile for user '{userId}' not found",
                    nameof(ProfileService),
                    nameof(UpdateProfileAsync));
            }

            var oldValues = $"Bio: {profile.Bio}, AvatarUrl: {profile.AvatarUrl}, PhoneNumber: {profile.PhoneNumber}, DateOfBirth: {profile.DateOfBirth}, Gender: {profile.Gender}";

            profile.UpdateBio(bio);
            profile.UpdateAvatar(avatarUrl);
            profile.UpdatePhoneNumber(phoneNumber);
            profile.UpdateDateOfBirth(dateOfBirth);
            profile.UpdateGender(gender);
            profile.SetAuditInfo(Context.CurrentUser.Id, isUpdate: true);

            await UpdateAsync(profile, cancellationToken);
            await Context.UnitOfWork.SaveChangesAsync(cancellationToken);

            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            
            if (user != null)
            {
                var correlationId = Guid.NewGuid().ToString();
                
                await _publishEndpoint.Publish(EventEnvelope<NotificationRequestedEvent>.Create(
                    eventType: "NotificationRequested",
                    userId: userId,
                    correlationId: correlationId,
                    _event: new NotificationRequestedEvent(
                        UserId: userId,
                        RecipientEmail: user.Email,
                        NotificationType: NotificationType.ProfileUpdated,
                        FullName: $"{user.FirstName} {user.LastName}"
                    )
                ), cancellationToken);
            }

            await _publishEndpoint.Publish(new AuditLogEvent(
                ServiceType: "Identity",
                EntityName: nameof(Domain.Entities.Profile),
                EntityId: profile.Id.ToString(),
                Action: "UPDATE",
                OldValues: oldValues,
                NewValues: $"Bio: {profile.Bio}, AvatarUrl: {profile.AvatarUrl}, PhoneNumber: {profile.PhoneNumber}, DateOfBirth: {profile.DateOfBirth}, Gender: {profile.Gender}",
                UserId: Context.CurrentUser.Id,
                IpAddress: Context.CurrentUser.IpAddress,
                UserAgent: Context.CurrentUser.UserAgent
            ), cancellationToken);

            await Context.UnitOfWork.SaveChangesAsync(cancellationToken);

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            return profile.Id;
        }
        catch
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}
