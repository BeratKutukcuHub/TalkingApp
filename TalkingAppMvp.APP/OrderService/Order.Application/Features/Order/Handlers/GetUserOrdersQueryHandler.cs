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

public class GetUserOrdersQueryHandler : BaseHandler<GetUserOrdersQuery, List<GetOrderResponse>, GetUserOrdersQueryHandler>
{
    private readonly IOrderService _orderService;

    public GetUserOrdersQueryHandler(
        IOrderService orderService,
        IServiceContext context)
        : base(context)
    {
        _orderService = orderService;
    }

    public override async Task<List<GetOrderResponse>> Handle(GetUserOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _orderService.GetUserOrdersAsync(request.UserId, cancellationToken);

        return orders.Select(order => new GetOrderResponse(
            order.Id,
            order.UserId,
            order.PlanId,
            order.PlanName,
            order.Amount,
            order.ConversationId,
            order.Status,
            order.IyzicoPaymentUrl,
            order.CreatedOrderAt,
            order.CompletedAt,
            order.FailedAt,
            order.CancelledAt
        )).ToList();
    }
}









