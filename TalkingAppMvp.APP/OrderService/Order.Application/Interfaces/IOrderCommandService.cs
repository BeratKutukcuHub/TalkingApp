namespace TalkingAppMvp.APP.Order.Application.Interfaces;

public interface IOrderCommandService
{
    Task UpdateOrderStatusAsync(
        Guid orderId,
        OrderStatusDto newStatus,
        CancellationToken cancellationToken);

    Task<OrderDto?> GetOrderByConversationIdAsync(
        string conversationId,
        CancellationToken cancellationToken);
}
