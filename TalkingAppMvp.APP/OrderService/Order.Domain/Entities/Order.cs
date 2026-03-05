using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.APP.Order.Domain.Enums;

namespace TalkingAppMvp.APP.Order.Domain.Entities;

public class Order : AggregateRoot
{
    public Guid UserId { get; private set; }
    public Guid PlanId { get; private set; }
    public string PlanName { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public string ConversationId { get; private set; } = string.Empty;
    public OrderStatus Status { get; private set; }
    public string? IyzicoPaymentUrl { get; private set; }
    public DateTime CreatedOrderAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public DateTime? FailedAt { get; private set; }
    public DateTime? CancelledAt { get; private set; }

    private Order() { }

    public Order(Guid userId, Guid planId, string planName, decimal amount, string conversationId)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        PlanId = planId;
        PlanName = planName;
        Amount = amount;
        ConversationId = conversationId;
        Status = OrderStatus.Pending;
        CreatedOrderAt = DateTime.UtcNow;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateStatus(OrderStatus newStatus)
    {
        if (!IsValidTransition(Status, newStatus))
        {
            throw new InvalidOperationException($"Cannot transition from {Status} to {newStatus}");
        }

        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;

        switch (newStatus)
        {
            case OrderStatus.Completed:
                CompletedAt = DateTime.UtcNow;
                break;
            case OrderStatus.Failed:
                FailedAt = DateTime.UtcNow;
                break;
            case OrderStatus.Cancelled:
                CancelledAt = DateTime.UtcNow;
                break;
        }
    }

    public void SetPaymentUrl(string paymentUrl)
    {
        IyzicoPaymentUrl = paymentUrl;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsCompleted()
    {
        UpdateStatus(OrderStatus.Completed);
    }

    public void MarkAsFailed()
    {
        UpdateStatus(OrderStatus.Failed);
    }

    public void MarkAsCancelled()
    {
        UpdateStatus(OrderStatus.Cancelled);
    }

    private bool IsValidTransition(OrderStatus current, OrderStatus target)
    {
        return current switch
        {
            OrderStatus.Pending => target == OrderStatus.Completed || 
                                   target == OrderStatus.Failed || 
                                   target == OrderStatus.Cancelled,
            OrderStatus.Completed => false,
            OrderStatus.Failed => false,
            OrderStatus.Cancelled => false,
            _ => false
        };
    }
}
