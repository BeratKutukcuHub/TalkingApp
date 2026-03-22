using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Interfaces;

public interface IMessageSettingsRepository : IGenericRepository<MessageSettings>
{
    Task<MessageSettings?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);
}
