using MediatR;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.APP.Order.Application.Features.Order.Queries_Commands;
using TalkingAppMvp.APP.Order.Application.Features.Order.Queries_Commands;
using TalkingAppMvp.APP.Order.Application.Features.Order.Queries_Commands;
using TalkingAppMvp.APP.Order.Application.Features.Order.Queries_Commands;
using TalkingAppMvp.APP.Order.Application.Features.Order.Queries_Commands;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Order.Application.Features.Order.Queries_Commands;
using TalkingAppMvp.APP.Order.Application.Interfaces;

namespace TalkingAppMvp.APP.Order.Application.Features.Order.Handlers;

public class UpdateOrderStatusCommandHandler : BaseHandler<UpdateOrderStatusCommand, Unit, UpdateOrderStatusCommandHandler>
{
    private readonly IOrderService _orderService;

    public UpdateOrderStatusCommandHandler(
        IOrderService orderService,
        IHandlerContext context)
        : base(context)
    {
        _orderService = orderService;
    }

    public override async Task<Unit> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        await _orderService.UpdateOrderStatusAsync(
            request.OrderId, 
            request.NewStatus, 
            cancellationToken);

        return Unit.Value;
    }
}









