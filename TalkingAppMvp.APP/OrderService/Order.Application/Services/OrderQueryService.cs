using TalkingAppMvp.APP.Order.Application.Interfaces;
using TalkingAppMvp.APP.Order.Domain.Exceptions;

namespace TalkingAppMvp.APP.Order.Application.Services;

public class OrderQueryService : IOrderQueryService
{
    private readonly IOrderRepository _orderRepository;

    public OrderQueryService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<OrderDto?> GetOrderByConversationIdAsync(string conversationId, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByConversationIdAsync(conversationId, cancellationToken);
        
        if (order == null)
            return null;

        return new OrderDto(
            order.Id,
            order.UserId,
            order.PlanId,
            order.PlanName,
            order.Amount,
            order.ConversationId,
            (OrderStatusDto)order.Status,
            order.CreatedOrderAt
        );
    }

    public async Task UpdateOrderStatusAsync(Guid orderId, OrderStatusDto newStatus, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken);
        if (order == null)
            throw new InvalidOperationException($"Order not found: {orderId}");

        order.UpdateStatus((Domain.Enums.OrderStatus)newStatus);
        await _orderRepository.UpdateAsync(order, cancellationToken);
    }

    public async Task UpdateOrderStatusWithoutSaveAsync(Guid orderId, OrderStatusDto newStatus, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken);
        if (order == null)
        {
            throw new OrderNotFoundException(orderId, nameof(OrderQueryService), nameof(UpdateOrderStatusWithoutSaveAsync));
        }

        try
        {
            order.UpdateStatus((Domain.Enums.OrderStatus)newStatus);
        }
        catch (InvalidOperationException)
        {
            throw new InvalidOrderStatusException(
                order.Status, 
                (Domain.Enums.OrderStatus)newStatus, 
                nameof(OrderQueryService), 
                nameof(UpdateOrderStatusWithoutSaveAsync));
        }
    }
}
