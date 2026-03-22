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

    public ProfileService(
        IProfileRepository profileRepository,
        IServiceContext context,
        ILogSerilog<Domain.Entities.Profile> logger,
        IUserRepository userRepository) 
        : base(profileRepository, context, logger)
    {
        _profileRepository = profileRepository;
        _userRepository = userRepository;
    }

    public async Task<Domain.Entities.Profile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken, bool tracking = false)
    {
        return await _profileRepository.GetByUserIdAsync(userId, cancellationToken, tracking);
    }

    public async Task<Guid> CreateProfileAsync(Guid userId, CancellationToken cancellationToken)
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

        // Use EF implicit transaction for single entity creation
        await AddAsync(profile, cancellationToken);

        // Event publishing after successful creation
        await PublishProfileCreatedEventAsync(profile, userId, cancellationToken);

        return profile.Id;
    }

    public async Task<Guid> UpdateProfileAsync(Guid userId, string? bio, string? avatarUrl, string? phoneNumber, DateTime? dateOfBirth, Gender? gender, CancellationToken cancellationToken)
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

        // Use EF implicit transaction for single entity update
        await UpdateAsync(profile, cancellationToken);

        // Event publishing after successful update
        await PublishProfileUpdatedEventsAsync(profile, userId, oldValues, cancellationToken);

        return profile.Id;
    }

    private async Task PublishProfileCreatedEventAsync(Domain.Entities.Profile profile, Guid userId, CancellationToken cancellationToken)
    {
        try
        {
            await Context.MessageBus.PublishAsync(new AuditLogEvent(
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
        }
        catch (Exception eventEx)
        {
            Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, new LogSource(nameof(ProfileService), nameof(PublishProfileCreatedEventAsync)));
        }
    }

    private async Task PublishProfileUpdatedEventsAsync(Domain.Entities.Profile profile, Guid userId, string oldValues, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            
            if (user != null)
            {
                var correlationId = Guid.NewGuid().ToString();
                
                await Context.MessageBus.PublishAsync(EventEnvelope<NotificationRequestedEvent>.Create(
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

            await Context.MessageBus.PublishAsync(new AuditLogEvent(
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
        }
        catch (Exception eventEx)
        {
            Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, new LogSource(nameof(ProfileService), nameof(PublishProfileUpdatedEventsAsync)));
        }
    }
}