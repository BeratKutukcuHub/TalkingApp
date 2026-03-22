using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Providers;
using TalkingAppMvp.App.Shared.Application.Services;
using TalkingAppMvp.App.Shared.Application.Events.Message;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Message.Application.Services;

public class MessageSettingsService : GenericService<MessageSettings>, IMessageSettingsService
{
    private readonly IMessageSettingsRepository _repository;

    public MessageSettingsService(
        IMessageSettingsRepository repository,
        IServiceContext context,
        ILogSerilog<MessageSettings> logger)
        : base(repository, context, logger)
    {
        _repository = repository;
    }

    public async Task<MessageSettings> GetOrCreateUserSettingsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(MessageSettingsService), nameof(GetOrCreateUserSettingsAsync));
        Logger.Information($"Getting or creating message settings for user: {userId}", logSource);

        var settings = await _repository.GetByUserIdAsync(userId, cancellationToken);
        
        if (settings != null)
            return settings;

        try
        {
            settings = MessageSettings.Create(userId);
            await _repository.AddAsync(settings, cancellationToken);

            Logger.Information($"Created default message settings for user: {userId}", logSource);

            // Event publishing after successful creation
            try
            {
                await Context.MessageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Message",
                    EntityName: nameof(MessageSettings),
                    EntityId: settings.Id.ToString(),
                    Action: "CREATE",
                    OldValues: null,
                    NewValues: $"AutoSave: {settings.AutoSave}, BubbleColor: {settings.BubbleColor}, FontColor: {settings.FontColor}, RequireApproval: {settings.RequireApproval}",
                    UserId: Context.CurrentUser.Id,
                    IpAddress: Context.CurrentUser.IpAddress,
                    UserAgent: Context.CurrentUser.UserAgent
                ), cancellationToken);
            }
            catch (Exception eventEx)
            {
                Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, logSource);
            }

            return settings;
        }
        catch (Exception ex)
        {
            Logger.Error($"Error creating message settings: {ex.Message}", ex, logSource);
            throw;
        }
    }

    public async Task<MessageSettings> UpdateMessageSettingsAsync(Guid userId, bool autoSave, string bubbleColor, string fontColor, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(MessageSettingsService), nameof(UpdateMessageSettingsAsync));
        Logger.Information($"Updating message settings for user: {userId}", logSource);

        try
        {
            var settings = await GetOrCreateUserSettingsAsync(userId, cancellationToken);
            
            var oldValues = $"AutoSave: {settings.AutoSave}, BubbleColor: {settings.BubbleColor}, FontColor: {settings.FontColor}";
            
            settings.UpdateMessageSettings(autoSave, bubbleColor, fontColor);

            await _repository.UpdateAsync(settings, cancellationToken);

            Logger.Information($"Successfully updated message settings for user: {userId}", logSource);

            // Event publishing after successful update
            try
            {
                await Context.MessageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Message",
                    EntityName: nameof(MessageSettings),
                    EntityId: settings.Id.ToString(),
                    Action: "UPDATE",
                    OldValues: oldValues,
                    NewValues: $"AutoSave: {settings.AutoSave}, BubbleColor: {settings.BubbleColor}, FontColor: {settings.FontColor}",
                    UserId: Context.CurrentUser.Id,
                    IpAddress: Context.CurrentUser.IpAddress,
                    UserAgent: Context.CurrentUser.UserAgent
                ), cancellationToken);
            }
            catch (Exception eventEx)
            {
                Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, logSource);
            }

            return settings;
        }
        catch (Exception ex)
        {
            Logger.Error($"Error updating message settings: {ex.Message}", ex, logSource);
            throw;
        }
    }

    public async Task<MessageSettings> UpdateInviteSettingsAsync(Guid userId, bool requireApproval, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(MessageSettingsService), nameof(UpdateInviteSettingsAsync));
        Logger.Information($"Updating invite settings for user: {userId}", logSource);

        try
        {
            var settings = await GetOrCreateUserSettingsAsync(userId, cancellationToken);
            
            var oldValues = $"RequireApproval: {settings.RequireApproval}";
            
            settings.UpdateInviteSettings(requireApproval);

            await _repository.UpdateAsync(settings, cancellationToken);

            Logger.Information($"Successfully updated invite settings for user: {userId}", logSource);

            // Event publishing after successful update
            try
            {
                await Context.MessageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Message",
                    EntityName: nameof(MessageSettings),
                    EntityId: settings.Id.ToString(),
                    Action: "UPDATE",
                    OldValues: oldValues,
                    NewValues: $"RequireApproval: {settings.RequireApproval}",
                    UserId: Context.CurrentUser.Id,
                    IpAddress: Context.CurrentUser.IpAddress,
                    UserAgent: Context.CurrentUser.UserAgent
                ), cancellationToken);
            }
            catch (Exception eventEx)
            {
                Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, logSource);
            }

            return settings;
        }
        catch (Exception ex)
        {
            Logger.Error($"Error updating invite settings: {ex.Message}", ex, logSource);
            throw;
        }
    }
}
