using TalkingAppMvp.APP.Message.Domain.Enums;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Message.Domain.Entities;

public class RoomInvite : AggregateRoot
{
    public Guid RoomId { get; private set; }
    public Guid InviterId { get; private set; }
    public Guid InvitedUserId { get; private set; }
    public InviteStatus Status { get; private set; }
    public DateTime InvitedAt { get; private set; }
    public DateTime? RespondedAt { get; private set; }

    private RoomInvite() { }

    private RoomInvite(Guid roomId, Guid inviterId, Guid invitedUserId)
    {
        Id = Guid.NewGuid();
        RoomId = roomId;
        InviterId = inviterId;
        InvitedUserId = invitedUserId;
        Status = InviteStatus.Pending;
        InvitedAt = DateTime.UtcNow;
    }

    public static RoomInvite Create(Guid roomId, Guid inviterId, Guid invitedUserId)
    {
        return new RoomInvite(roomId, inviterId, invitedUserId);
    }

    public void Accept()
    {
        if (Status != InviteStatus.Pending)
            throw new InvalidOperationException("Only pending invites can be accepted");

        Status = InviteStatus.Accepted;
        RespondedAt = DateTime.UtcNow;
    }

    public void Reject()
    {
        if (Status != InviteStatus.Pending)
            throw new InvalidOperationException("Only pending invites can be rejected");

        Status = InviteStatus.Rejected;
        RespondedAt = DateTime.UtcNow;
    }
}
