using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Order.Application.Features.Order.Queries_Commands;
using TalkingAppMvp.APP.Order.Application.Features.Order.Responses;

namespace TalkingAppMvp.APP.Order.Application.Interfaces;

public interface IOrderService : IGenericService<Domain.Entities.Order>
{
    Task<List<Domain.Entities.Order>> GetUserOrdersAsync(Guid userId, CancellationToken cancellationToken);
    Task<CreateOrderResponse> CreateOrderAsync(CreateOrderCommand command, CancellationToken cancellationToken);
    Task<GetOrderResponse> GetOrderByIdAsync(Guid orderId, CancellationToken cancellationToken);
    Task UpdateOrderStatusAsync(Guid orderId, Domain.Enums.OrderStatus newStatus, CancellationToken cancellationToken);
    Task<List<Domain.Entities.Order>> GetExpiredPendingOrdersAsync(DateTime timeoutThreshold, CancellationToken cancellationToken = default);
}
