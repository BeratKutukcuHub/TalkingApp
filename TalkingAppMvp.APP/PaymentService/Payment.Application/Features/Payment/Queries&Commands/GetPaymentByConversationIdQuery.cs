using MediatR;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Payment.Application.Features.Payment.Responses;

namespace TalkingAppMvp.APP.Payment.Application.Features.Payment.Queries_Commands;

public record GetPaymentByConversationIdQuery(string ConversationId) : IRequest<GetPaymentResponse>, ICacheableQuery
{
    public string CacheKey => $"payment:conversation:{ConversationId}";
    public int AbsoluteExpirationMinutes => 30;
    public int SlidingExpirationMinutes => 10;
}






