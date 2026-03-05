using TalkingAppMvp.APP.Order.Domain.Enums;

namespace TalkingAppMvp.APP.Order.Application.Features.Order.Responses;

public record GetOrderResponse(
    Guid OrderId,
    Guid UserId,
    Guid PlanId,
    string PlanName,
    decimal Amount,
    string ConversationId,
    OrderStatus Status,
    string? IyzicoPaymentUrl,
    DateTime CreatedAt,
    DateTime? CompletedAt,
    DateTime? FailedAt,
    DateTime? CancelledAt
);


