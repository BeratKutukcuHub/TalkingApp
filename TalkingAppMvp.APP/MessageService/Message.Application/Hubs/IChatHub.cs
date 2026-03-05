namespace TalkingAppMvp.APP.Message.Application.Hubs;

public interface IChatHub
{
    Task ReceiveMessage(Guid messageId, Guid roomId, Guid senderId, string senderName, string content, DateTime sentAt);
    Task MessageEdited(Guid messageId, string newContent, DateTime editedAt);
    Task MessageDeleted(Guid messageId);
    Task UserJoinedRoom(Guid roomId, Guid userId, string userName);
    Task UserLeftRoom(Guid roomId, Guid userId, string userName);
    Task TypingIndicator(Guid roomId, Guid userId, string userName, bool isTyping);
    Task MessageDelivered(Guid messageId, Guid userId);
    Task MessageRead(Guid messageId, Guid userId);
    Task RoomUpdated(Guid roomId, string newName);
}
