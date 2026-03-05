using System;
using System.Collections.Generic;

namespace TalkingApp.API.TempModels;

public partial class NotificationLog
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string RecipientEmail { get; set; } = null!;

    public int Type { get; set; }

    public int Status { get; set; }

    public string? ErrorMessage { get; set; }

    public DateTime? SentAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public Guid? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
}
