using TalkingAppMvp.APP.Payment.Domain.Enums;

namespace TalkingAppMvp.APP.Payment.Application.Features.Payment.Responses;

public record GetPaymentResponse(
    Guid Id,
    Guid OrderId,
    string ConversationId,
    string IyzicoPaymentId,
    decimal Amount,
    PaymentStatus Status,
    DateTime CreatedAt,
    DateTime PaymentDate
);





