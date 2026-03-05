using MediatR;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Payment.Application.Features.Payment.Responses;

namespace TalkingAppMvp.APP.Payment.Application.Features.Payment.Queries_Commands;

public record GetPaymentByOrderIdQuery(Guid OrderId) : IRequest<GetPaymentResponse>, ICacheableQuery
{
    public string CacheKey => $"payment:order:{OrderId}";
    public int AbsoluteExpirationMinutes => 30;
    public int SlidingExpirationMinutes => 10;
}






