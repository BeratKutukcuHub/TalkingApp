using MediatR;
using TalkingAppMvp.APP.Order.Domain.Enums;

namespace TalkingAppMvp.APP.Order.Application.Features.Order.Queries_Commands;

public record UpdateOrderStatusCommand(
    Guid OrderId,
    OrderStatus NewStatus
) : IRequest<Unit>;



