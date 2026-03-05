using System;
using System.Collections.Generic;

namespace TalkingApp.API.TempModels;

public partial class RoomMember
{
    public Guid Id { get; set; }

    public Guid RoomId { get; set; }

    public Guid UserId { get; set; }

    public int Role { get; set; }

    public DateTime JoinedAt { get; set; }

    public bool IsActive { get; set; }

    public DateTime? LastReadAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public Guid? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }

    public virtual Room Room { get; set; } = null!;
}
