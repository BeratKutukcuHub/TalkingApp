using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.App.Shared.Infrastructure.Repositories;
using TalkingAppMvp.APP.Payment.Application.Interfaces;
using TalkingAppMvp.APP.Payment.Infrastructure.Persistence;

namespace TalkingAppMvp.APP.Payment.Infrastructure.Repositories;

public class PaymentRepository : GenericRepository<Domain.Entities.Payment, PaymentDbContext>, IPaymentRepository
{
    public PaymentRepository(PaymentDbContext context) : base(context)
    {
    }

    public async Task<Domain.Entities.Payment?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken)
    {
        return await Database.Payments
            .FirstOrDefaultAsync(p => p.OrderId == orderId, cancellationToken);
    }

    public async Task<Domain.Entities.Payment?> GetByConversationIdAsync(string conversationId, CancellationToken cancellationToken)
    {
        return await Database.Payments
            .FirstOrDefaultAsync(p => p.ConversationId == conversationId, cancellationToken);
    }

    public async Task<bool> ExistsByConversationIdAsync(string conversationId, CancellationToken cancellationToken)
    {
        return await Database.Payments
            .AnyAsync(p => p.ConversationId == conversationId, cancellationToken);
    }
}
