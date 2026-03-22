using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.APP.Order.Application.Features.Order.Queries_Commands;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Order.Application.Features.Order.Responses;
using TalkingAppMvp.APP.Order.Application.Interfaces;

namespace TalkingAppMvp.APP.Order.Application.Features.Order.Handlers;

public class CreateOrderCommandHandler : BaseHandler<CreateOrderCommand, CreateOrderResponse, CreateOrderCommandHandler>
{
    private readonly IOrderService _orderService;

    public CreateOrderCommandHandler(
        IOrderService orderService,
        IServiceContext context)
        : base(context)
    {
        _orderService = orderService;
    }

    public override async Task<CreateOrderResponse> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var result = await _orderService.CreateOrderAsync(request, cancellationToken);
        return result;
    }
}









