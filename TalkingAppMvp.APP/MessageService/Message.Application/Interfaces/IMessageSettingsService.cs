using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Interfaces;

public interface IMessageSettingsService : IGenericService<MessageSettings>
{
    Task<MessageSettings> GetOrCreateUserSettingsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<MessageSettings> UpdateMessageSettingsAsync(Guid userId, bool autoSave, string bubbleColor, string fontColor, CancellationToken cancellationToken = default);
    Task<MessageSettings> UpdateInviteSettingsAsync(Guid userId, bool requireApproval, CancellationToken cancellationToken = default);
}
