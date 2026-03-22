using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.Order.Application.Interfaces;

public interface IOrderRepository : IGenericRepository<Domain.Entities.Order>
{
    Task<Domain.Entities.Order?> GetByConversationIdAsync(string conversationId, CancellationToken cancellationToken);
    Task<List<Domain.Entities.Order>> GetUserOrdersAsync(Guid userId, CancellationToken cancellationToken);
    Task<List<Domain.Entities.Order>> GetExpiredPendingOrdersAsync(DateTime timeoutThreshold, CancellationToken cancellationToken);
}
