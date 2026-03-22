using AutoMapper;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Features.Room.Responses;
using TalkingAppMvp.APP.Message.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Features.Room.Handlers;

public class GetRoomsQueryHandler : BaseHandler<GetRoomsQuery, GetRoomsResponse, GetRoomsQueryHandler>
{
    private readonly IRoomService _roomService;
    private readonly IMapper _mapper;

    public GetRoomsQueryHandler(
        IServiceContext context,
        IRoomService roomService,
        IMapper mapper)
        : base(context)
    {
        _roomService = roomService;
        _mapper = mapper;
    }

    public override async Task<GetRoomsResponse> Handle(GetRoomsQuery request, CancellationToken ct)
    {
        var rooms = await _roomService.GetUserRoomsAsync(Context.CurrentUser.Id, ct);
        var roomDtos = _mapper.Map<List<Responses.RoomDto>>(rooms);
        
        return new GetRoomsResponse(roomDtos);
    }
}