using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Identity.Domain.Entities;

public class Role : AggregateRoot
{
    public string Name { get; private set; }
    public string Description { get; private set; }
    public bool IsActive { get; private set; }
    public ICollection<UserRole> UserRoles { get; private set; } = new List<UserRole>();

    private Role() { }

    public Role(string name, string description)
    {
        Name = name;
        Description = description;
        IsActive = true;
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void UpdateDescription(string description)
    {
        Description = description;
    }

    public void UpdateName(string name)
    {
        Name = name;
    }
}
