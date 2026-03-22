namespace TalkingAppMvp.APP.Order.Application.Interfaces;

public interface IOrderQueryService
{
    Task<OrderDto?> GetOrderByConversationIdAsync(string conversationId, CancellationToken cancellationToken);
    Task UpdateOrderStatusAsync(Guid orderId, OrderStatusDto newStatus, CancellationToken cancellationToken);
    
    Task UpdateOrderStatusWithoutSaveAsync(Guid orderId, OrderStatusDto newStatus, CancellationToken cancellationToken);
}

public record OrderDto(
    Guid Id,
    Guid UserId,
    Guid PlanId,
    string PlanName,
    decimal Amount,
    string ConversationId,
    OrderStatusDto Status,
    DateTime CreatedOrderAt
);

public enum OrderStatusDto
{
    Pending = 0,
    Completed = 1,
    Failed = 2,
    Cancelled = 3
}
