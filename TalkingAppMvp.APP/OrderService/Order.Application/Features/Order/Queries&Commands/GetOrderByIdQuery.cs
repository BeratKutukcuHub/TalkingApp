using MediatR;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Order.Application.Features.Order.Responses;

namespace TalkingAppMvp.APP.Order.Application.Features.Order.Queries_Commands;

public record GetOrderByIdQuery(Guid OrderId) : IRequest<GetOrderResponse>, ICacheableQuery
{
    public string CacheKey => $"order:{OrderId}";
    public int AbsoluteExpirationMinutes => 30;
    public int SlidingExpirationMinutes => 10;
}



