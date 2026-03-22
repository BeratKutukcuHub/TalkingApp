using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.App.Shared.Infrastructure.Repositories;
using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.APP.ContextService.Persistence;

namespace TalkingAppMvp.APP.Message.Infrastructure.Repositories;

public class MessageSettingsRepository : GenericRepository<MessageSettings, BaseDatabaseContext>, IMessageSettingsRepository
{
    public MessageSettingsRepository(BaseDatabaseContext context) : base(context)
    {
    }

    public async Task<MessageSettings?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await Database.Set<MessageSettings>()
            .FirstOrDefaultAsync(ms => ms.UserId == userId && !ms.IsDeleted, cancellationToken);
    }
}
