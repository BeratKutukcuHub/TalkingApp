using System;
using System.Collections.Generic;

namespace TalkingApp.API.TempModels;

public partial class User
{
    public Guid Id { get; set; }

    public string Username { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? RefreshTokenToken { get; set; }

    public bool? RefreshTokenIsRevoked { get; set; }

    public DateTime? RefreshTokenRevokedAt { get; set; }

    public DateTime? RefreshTokenExpiresAt { get; set; }

    public Guid PlanId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public Guid? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }

    public virtual Profile? Profile { get; set; }

    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
