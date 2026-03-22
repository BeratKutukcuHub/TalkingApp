using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Services;
using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.APP.Payment.Application.Features.Payment.Responses;
using TalkingAppMvp.APP.Payment.Application.Interfaces;
using TalkingAppMvp.APP.Payment.Domain.Exceptions;

namespace TalkingAppMvp.APP.Payment.Application.Services;

public class PaymentService : GenericService<Domain.Entities.Payment>, IPaymentService
{
    private readonly IPaymentRepository _paymentRepository;

    public PaymentService(
        IPaymentRepository paymentRepository,
        IServiceContext context,
        ILogSerilog<Domain.Entities.Payment> logger)
        : base(paymentRepository, context, logger)
    {
        _paymentRepository = paymentRepository;
    }

    public async Task<GetPaymentResponse> GetPaymentByOrderIdAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var payment = await _paymentRepository.GetByOrderIdAsync(orderId, cancellationToken);
        if (payment == null)
        {
            Logger.Error("Payment not found for OrderId: {OrderId}", new Exception("Payment not found"), new LogSource(nameof(PaymentService), nameof(GetPaymentByOrderIdAsync)), orderId);
            throw new PaymentNotFoundException(orderId, nameof(PaymentService), nameof(GetPaymentByOrderIdAsync));
        }

        return new GetPaymentResponse(
            payment.Id,
            payment.OrderId,
            payment.ConversationId,
            payment.IyzicoPaymentId ?? string.Empty,
            payment.Amount,
            payment.Status,
            payment.CreatedAt,
            payment.PaymentDate
        );
    }

    public async Task<GetPaymentResponse> GetPaymentByConversationIdAsync(string conversationId, CancellationToken cancellationToken)
    {
        var payment = await _paymentRepository.GetByConversationIdAsync(conversationId, cancellationToken);
        if (payment == null)
        {
            Logger.Error("Payment not found for ConversationId: {ConversationId}", new Exception("Payment not found"), new LogSource(nameof(PaymentService), nameof(GetPaymentByConversationIdAsync)), conversationId);
            throw new PaymentNotFoundException(Guid.Empty, nameof(PaymentService), nameof(GetPaymentByConversationIdAsync));
        }

        return new GetPaymentResponse(
            payment.Id,
            payment.OrderId,
            payment.ConversationId,
            payment.IyzicoPaymentId ?? string.Empty,
            payment.Amount,
            payment.Status,
            payment.CreatedAt,
            payment.PaymentDate
        );
    }
}





