using TalkingAppMvp.APP.Message.Domain.Enums;

namespace TalkingAppMvp.APP.Message.Application.DTOs;

public record MessageDto(
    Guid Id,
    Guid SenderId,
    string SenderName,
    string Content,
    DateTime SentAt,
    int SequenceNumber,
    MessageStatus Status,
    Guid? ReplyToMessageId,
    string? ReplyToContent
);