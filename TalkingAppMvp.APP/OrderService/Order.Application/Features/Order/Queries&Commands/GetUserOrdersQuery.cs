using MediatR;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Order.Application.Features.Order.Responses;

namespace TalkingAppMvp.APP.Order.Application.Features.Order.Queries_Commands;

public record GetUserOrdersQuery(Guid UserId) : IRequest<List<GetOrderResponse>>, ICacheableQuery
{
    public string CacheKey => $"orders:user:{UserId}";
    public int AbsoluteExpirationMinutes => 15;
    public int SlidingExpirationMinutes => 5;
}



