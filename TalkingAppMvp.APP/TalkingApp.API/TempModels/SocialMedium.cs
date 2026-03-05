using System;
using System.Collections.Generic;

namespace TalkingApp.API.TempModels;

public partial class SocialMedium
{
    public Guid ProfileId { get; set; }

    public int Id { get; set; }

    public string Platform { get; set; } = null!;

    public string Url { get; set; } = null!;

    public virtual Profile Profile { get; set; } = null!;
}
