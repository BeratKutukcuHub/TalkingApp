namespace TalkingAppMvp.APP.Payment.Application.Interfaces;

/// <summary>
/// Service contract interface for Order service operations needed by Payment service.
/// This interface is implemented by an adapter in the API layer.
/// </summary>
public interface IOrderQueryService
{
    Task<OrderDto?> GetOrderByConversationIdAsync(string conversationId, CancellationToken cancellationToken);
    
    /// <summary>
    /// Updates order status without calling SaveChangesAsync.
    /// Transaction is managed by the caller (Payment service).
    /// </summary>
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
