using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.Payment.Application.Interfaces;

public interface IPaymentRepository : IGenericRepository<Domain.Entities.Payment>
{
    Task<Domain.Entities.Payment?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken);
    Task<Domain.Entities.Payment?> GetByConversationIdAsync(string conversationId, CancellationToken cancellationToken);
    Task<bool> ExistsByConversationIdAsync(string conversationId, CancellationToken cancellationToken);
}





