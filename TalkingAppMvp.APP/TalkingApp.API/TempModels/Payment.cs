using System;
using System.Collections.Generic;

namespace TalkingApp.API.TempModels;

public partial class Payment
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    public Guid UserId { get; set; }

    public Guid PlanId { get; set; }

    public decimal Amount { get; set; }

    public string ConversationId { get; set; } = null!;

    public int Status { get; set; }

    public string? IyzicoPaymentId { get; set; }

    public string? IyzicoTransactionId { get; set; }

    public DateTime PaymentDate { get; set; }

    public string? IyzicoRawResponse { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public Guid? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
}
