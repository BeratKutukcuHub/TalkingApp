using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Payment.Application.Features.Payment.Queries_Commands;
using TalkingAppMvp.APP.Payment.Application.Features.Payment.Responses;

namespace TalkingAppMvp.APP.Payment.Application.Interfaces;

public interface IPaymentService : IGenericService<Domain.Entities.Payment>
{
    Task<GetPaymentResponse> GetPaymentByOrderIdAsync(Guid orderId, CancellationToken cancellationToken);
    Task<GetPaymentResponse> GetPaymentByConversationIdAsync(string conversationId, CancellationToken cancellationToken);
    Task<ProcessWebhookResponse> ProcessWebhookAsync(ProcessWebhookCommand command, CancellationToken cancellationToken);
}





