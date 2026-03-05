using System;
using System.Collections.Generic;

namespace TalkingApp.API.TempModels;

public partial class Subscription
{
    public Guid Id { get; set; }

    public Guid PlanId { get; set; }

    public Guid UserId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public bool IsActive { get; set; }

    public bool AutoRenew { get; set; }

    public int CurrentRoomCount { get; set; }

    public int DailyMessageCount { get; set; }

    public DateTime LastMessageResetDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public Guid? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }

    public virtual Plan Plan { get; set; } = null!;
}
