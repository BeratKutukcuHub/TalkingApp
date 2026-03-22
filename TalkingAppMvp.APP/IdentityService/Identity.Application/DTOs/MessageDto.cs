namespace TalkingAppMvp.APP.Identity.Application.DTOs;

public record MessageDto(
    Guid Id,
    Guid SenderId,
    string SenderName,
    string Content,
    DateTime SentAt,
    int SequenceNumber,
    string Status,
    Guid? ReplyToMessageId,
    string? ReplyToContent
);