using System;
using System.Collections.Generic;

namespace TalkingApp.API.TempModels;

public partial class Room
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public int Type { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int MemberCount { get; set; }

    public bool IsActive { get; set; }

    public DateTime? LastMessageAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }

    public virtual ICollection<RoomMember> RoomMembers { get; set; } = new List<RoomMember>();
}
