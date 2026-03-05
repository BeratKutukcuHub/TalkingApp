using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.App.Shared.Infrastructure.Repositories;
using TalkingAppMvp.APP.Order.Application.Interfaces;
using TalkingAppMvp.APP.Order.Infrastructure.Persistence;

namespace TalkingAppMvp.APP.Order.Infrastructure.Repositories;

public class OrderRepository : GenericRepository<Domain.Entities.Order, OrderDbContext>, IOrderRepository
{
    public OrderRepository(OrderDbContext context) : base(context)
    {
    }

    public async Task<Domain.Entities.Order?> GetByConversationIdAsync(string conversationId, CancellationToken cancellationToken)
    {
        return await Database.Orders
            .FirstOrDefaultAsync(o => o.ConversationId == conversationId, cancellationToken);
    }

    public async Task<List<Domain.Entities.Order>> GetUserOrdersAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await Database.Orders
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedOrderAt)
            .ToListAsync(cancellationToken);
    }
}
