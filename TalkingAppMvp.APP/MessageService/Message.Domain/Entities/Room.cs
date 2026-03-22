using TalkingAppMvp.APP.Message.Domain.Enums;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Message.Domain.Entities;

public class Room : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string? Avatar { get; private set; }
    public RoomType Type { get; private set; }
    public new Guid CreatedBy { get; private set; }
    public new DateTime CreatedAt { get; private set; }
    public int MemberCount { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime? LastMessageAt { get; private set; }

    public ICollection<RoomMember> Members { get; private set; } = new List<RoomMember>();

    private Room() { }

    private Room(string name, RoomType type, Guid createdBy, string? avatar = null)
    {
        Id = Guid.NewGuid();
        Name = name;
        Avatar = avatar;
        Type = type;
        CreatedBy = createdBy;
        CreatedAt = DateTime.UtcNow;
        MemberCount = 0;
        IsActive = true;
    }

    public static Room Create(string name, RoomType type, Guid createdBy, string? avatar = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Room name cannot be empty", nameof(name));

        return new Room(name, type, createdBy, avatar);
    }

    public void UpdateAvatar(string? avatar)
    {
        Avatar = avatar;
    }

    public void UpdateLastMessageTime()
    {
        LastMessageAt = DateTime.UtcNow;
    }

    public void IncrementMemberCount()
    {
        MemberCount++;
    }

    public void DecrementMemberCount()
    {
        if (MemberCount > 0)
            MemberCount--;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void UpdateName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("Room name cannot be empty", nameof(newName));

        Name = newName;
    }
}
