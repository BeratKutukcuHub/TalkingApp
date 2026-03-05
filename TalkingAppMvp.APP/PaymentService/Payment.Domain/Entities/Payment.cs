using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.APP.Payment.Domain.Enums;

namespace TalkingAppMvp.APP.Payment.Domain.Entities;

public class Payment : AggregateRoot
{
    public Guid OrderId { get; private set; }
    public Guid UserId { get; private set; }
    public Guid PlanId { get; private set; }
    public decimal Amount { get; private set; }
    public string ConversationId { get; private set; } = string.Empty;
    public PaymentStatus Status { get; private set; }
    public string? IyzicoPaymentId { get; private set; }
    public string? IyzicoTransactionId { get; private set; }
    public DateTime PaymentDate { get; private set; }
    public string? IyzicoRawResponse { get; private set; }

    private Payment() { }

    public Payment(Guid orderId, Guid userId, Guid planId, decimal amount, string conversationId)
    {
        Id = Guid.NewGuid();
        OrderId = orderId;
        UserId = userId;
        PlanId = planId;
        Amount = amount;
        ConversationId = conversationId;
        Status = PaymentStatus.Pending;
        PaymentDate = DateTime.UtcNow;
        CreatedAt = DateTime.UtcNow;
    }

    public void MarkAsSuccess(string paymentId, string transactionId, string rawResponse)
    {
        Status = PaymentStatus.Success;
        IyzicoPaymentId = paymentId;
        IyzicoTransactionId = transactionId;
        IyzicoRawResponse = rawResponse;
        PaymentDate = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsFailed(string rawResponse)
    {
        Status = PaymentStatus.Failed;
        IyzicoRawResponse = rawResponse;
        PaymentDate = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
}
