using MediatR;
using TalkingAppMvp.APP.Payment.Application.Features.Payment.Responses;

namespace TalkingAppMvp.APP.Payment.Application.Features.Payment.Queries_Commands;

public record ProcessWebhookCommand(
    string Token,
    string Status,
    string ConversationId,
    string PaymentId,
    decimal PaidPrice
) : IRequest<ProcessWebhookResponse>;






