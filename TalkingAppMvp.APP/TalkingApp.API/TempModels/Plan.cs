using System;
using System.Collections.Generic;

namespace TalkingApp.API.TempModels;

public partial class Plan
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public decimal Price { get; set; }

    public int DurationInDays { get; set; }

    public int LimitsMaxRooms { get; set; }

    public int LimitsMaxRoomParticipants { get; set; }

    public int LimitsMaxDailyMessages { get; set; }

    public bool LimitsCanApplyRoomRestrictions { get; set; }

    public bool LimitsCanCustomizeRoomAppearance { get; set; }

    public bool LimitsCanToggleRoomVisibility { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public Guid? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }

    public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}
