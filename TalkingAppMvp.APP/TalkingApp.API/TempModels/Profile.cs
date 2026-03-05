using System;
using System.Collections.Generic;

namespace TalkingApp.API.TempModels;

public partial class Profile
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string? Bio { get; set; }

    public string? AvatarUrl { get; set; }

    public string? PhoneNumber { get; set; }

    public DateTime? DateOfBirth { get; set; }

    public int? Gender { get; set; }

    public string? AddressCountry { get; set; }

    public string? AddressCity { get; set; }

    public string? AddressStreet { get; set; }

    public string? AddressPostalCode { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public Guid? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }

    public virtual ICollection<SocialMedium> SocialMedia { get; set; } = new List<SocialMedium>();

    public virtual User User { get; set; } = null!;
}
