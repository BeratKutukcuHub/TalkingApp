using TalkingAppMvp.APP.Message.Domain.Enums;

namespace TalkingAppMvp.APP.Message.Application.Features.RoomInvite.Responses;

public record GetInvitesByUserIdResponse(List<UserInviteDto> Invites);

public record UserInviteDto(
    Guid Id,
    Guid RoomId,
    string RoomName,
    Guid InviterId,
    string InviterUsername,
    InviteStatus Status,
    DateTime InvitedAt,
    DateTime? RespondedAt
);