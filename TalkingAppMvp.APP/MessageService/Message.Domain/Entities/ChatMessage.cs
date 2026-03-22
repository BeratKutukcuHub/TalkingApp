using TalkingAppMvp.APP.Message.Domain.Enums;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Message.Domain.Entities;

public class ChatMessage : AggregateRoot
{
    public Guid RoomId { get; private set; }
    public Guid SenderId { get; private set; }
    public string Content { get; private set; } = string.Empty;
    public DateTime SentAt { get; private set; }
    public Guid? ReplyToMessageId { get; private set; }
    public MessageStatus Status { get; private set; }
    public int SequenceNumber { get; private set; }

    private ChatMessage() { }

    private ChatMessage(Guid roomId, Guid senderId, string content, Guid? replyToMessageId)
    {
        Id = Guid.NewGuid();
        RoomId = roomId;
        SenderId = senderId;
        Content = content;
        SentAt = DateTime.UtcNow;
        ReplyToMessageId = replyToMessageId;
        Status = MessageStatus.Sent;
        SequenceNumber = 0; // Will be set by service
    }

    public static ChatMessage Create(Guid roomId, Guid senderId, string content, Guid? replyToMessageId = null)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Message content cannot be empty", nameof(content));

        return new ChatMessage(roomId, senderId, content, replyToMessageId);
    }

    public void MarkAsDelivered()
    {
        Status = MessageStatus.Delivered;
    }

    public void MarkAsRead()
    {
        Status = MessageStatus.Read;
    }

    public void SetSequenceNumber(int sequenceNumber)
    {
        if (sequenceNumber <= 0)
            throw new ArgumentException("Sequence number must be greater than zero", nameof(sequenceNumber));
        
        SequenceNumber = sequenceNumber;
    }
}
