using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.APP.Order.Application.Features.Order.Queries_Commands;
using TalkingAppMvp.APP.Order.Application.Features.Order.Queries_Commands;
using TalkingAppMvp.APP.Order.Application.Features.Order.Queries_Commands;
using TalkingAppMvp.APP.Order.Application.Features.Order.Queries_Commands;
using TalkingAppMvp.APP.Order.Application.Features.Order.Queries_Commands;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Order.Application.Features.Order.Queries_Commands;
using TalkingAppMvp.APP.Order.Application.Features.Order.Responses;
using TalkingAppMvp.APP.Order.Application.Interfaces;

namespace TalkingAppMvp.APP.Order.Application.Features.Order.Handlers;

public class GetOrderByIdQueryHandler : BaseHandler<GetOrderByIdQuery, GetOrderResponse, GetOrderByIdQueryHandler>
{
    private readonly IOrderService _orderService;

    public GetOrderByIdQueryHandler(
        IOrderService orderService,
        IHandlerContext context)
        : base(context)
    {
        _orderService = orderService;
    }

    public override async Task<GetOrderResponse> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        return await _orderService.GetOrderByIdAsync(request.OrderId, cancellationToken);
    }
}









