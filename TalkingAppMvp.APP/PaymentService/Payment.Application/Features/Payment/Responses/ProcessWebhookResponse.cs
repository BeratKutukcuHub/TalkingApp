namespace TalkingAppMvp.APP.Payment.Application.Features.Payment.Responses;

public record ProcessWebhookResponse(
    bool Success,
    string Message,
    Guid? PaymentId
);





