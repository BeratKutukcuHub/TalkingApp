using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.APP.Identity.Domain.ValueObjects;

namespace TalkingAppMvp.APP.Identity.Domain.Entities;

public class User : AggregateRoot
{
    public string Username { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string? PhoneNumber { get; private set; }
    public RefreshToken? RefreshToken { get; private set; }
    public Guid PlanId { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool IsBanned { get; private set; } = false;
    public DateTime? LastLoginAt { get; private set; }
    public ICollection<UserRole> UserRoles { get; private set; } = new List<UserRole>();
    public Profile? Profile { get; private set; }

    private User() { }

    public User(string username, string email, string passwordHash, string firstName, string lastName, string? phoneNumber, Guid planId)
    {
        Username = username;
        Email = email;
        PasswordHash = passwordHash;
        FirstName = firstName;
        LastName = lastName;
        PhoneNumber = phoneNumber;
        PlanId = planId;
    }
    
    public void UpdatePlanId(Guid planId) => PlanId = planId;
    
    public void UpdatePhoneNumber(string? phoneNumber) => PhoneNumber = phoneNumber;
    
    public void SetPassword(string passwordHash)
    {
        PasswordHash = passwordHash;
    }

    public void UpdateRefreshToken(RefreshToken newToken)
    {
        RefreshToken = newToken;
    }

    public void RevokeRefreshToken()
    {
        RefreshToken?.Revoke();
    }

    public void AssignRole(UserRole userRole)
    {
        UserRoles.Add(userRole);
    }

    public void RemoveRole(Guid roleId)
    {
        var userRole = UserRoles.FirstOrDefault(ur => ur.RoleId == roleId);
        if (userRole != null)
        {
            UserRoles.Remove(userRole);
        }
    }

    public void SetProfile(Profile profile)
    {
        Profile = profile;
    }

    public void Ban()
    {
        IsBanned = true;
        IsActive = false;
    }

    public void Unban()
    {
        IsBanned = false;
        IsActive = true;
    }

    public void UpdateLastLogin()
    {
        LastLoginAt = DateTime.UtcNow;
    }
}
