using TalkingAppMvp.APP.Message.Domain.Enums;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Message.Domain.Entities;

public class RoomMember : AggregateRoot
{
    public Guid RoomId { get; private set; }
    public Guid UserId { get; private set; }
    public MemberRole Role { get; private set; }
    public DateTime JoinedAt { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime? LastReadAt { get; private set; }
    public int LastReadSequenceNumber { get; private set; }

    private RoomMember() { }

    private RoomMember(Guid roomId, Guid userId, MemberRole role)
    {
        Id = Guid.NewGuid();
        RoomId = roomId;
        UserId = userId;
        Role = role;
        JoinedAt = DateTime.UtcNow;
        IsActive = true;
    }

    public static RoomMember Create(Guid roomId, Guid userId, MemberRole role)
    {
        return new RoomMember(roomId, userId, role);
    }

    public void UpdateRole(MemberRole newRole)
    {
        Role = newRole;
    }

    public void Leave()
    {
        IsActive = false;
    }

    public void Rejoin()
    {
        IsActive = true;
    }

    public void UpdateLastRead()
    {
        LastReadAt = DateTime.UtcNow;
    }

    public void UpdateLastReadSequence(int sequenceNumber)
    {
        LastReadSequenceNumber = sequenceNumber;
        LastReadAt = DateTime.UtcNow;
    }
}
