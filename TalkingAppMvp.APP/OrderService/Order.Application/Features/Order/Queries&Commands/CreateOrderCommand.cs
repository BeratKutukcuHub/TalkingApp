using MediatR;
using TalkingAppMvp.APP.Order.Application.Features.Order.Responses;

namespace TalkingAppMvp.APP.Order.Application.Features.Order.Queries_Commands;

public record CreateOrderCommand(
    Guid PlanId,
    string PlanName,
    decimal PlanPrice,
    string PlanDescription
) : IRequest<CreateOrderResponse>;



