using System;
using System.Collections.Generic;

namespace TalkingApp.API.TempModels;

public partial class Order
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid PlanId { get; set; }

    public string PlanName { get; set; } = null!;

    public decimal Amount { get; set; }

    public string ConversationId { get; set; } = null!;

    public int Status { get; set; }

    public string? IyzicoPaymentUrl { get; set; }

    public DateTime CreatedOrderAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public DateTime? FailedAt { get; set; }

    public DateTime? CancelledAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public Guid? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
}
