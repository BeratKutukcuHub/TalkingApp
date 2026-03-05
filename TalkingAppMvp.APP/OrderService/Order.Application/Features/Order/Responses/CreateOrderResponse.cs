namespace TalkingAppMvp.APP.Order.Application.Features.Order.Responses;

public record CreateOrderResponse(
    Guid OrderId,
    string ConversationId,
    string PaymentUrl,
    decimal Amount,
    string PlanName
);


