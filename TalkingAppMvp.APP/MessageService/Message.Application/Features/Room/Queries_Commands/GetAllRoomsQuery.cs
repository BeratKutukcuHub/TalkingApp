using MediatR;
using TalkingAppMvp.APP.Message.Application.DTOs;

namespace TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;

public class GetAllRoomsQuery : IRequest<List<RoomDto>>
{
}

public record RoomDto(
    Guid Id,
    string Name,
    string? Description,
    string? Avatar,
    bool IsActive,
    DateTime CreatedAt,
    int MemberCount,
    int MessageCount
);