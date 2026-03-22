using AutoMapper;
using TalkingAppMvp.APP.Message.Application.Features.Room.Responses;
using TalkingAppMvp.APP.Message.Domain.Entities;

namespace TalkingAppMvp.APP.Message.Application.Mappings;

public class RoomMappingProfile : Profile
{
    public RoomMappingProfile()
    {
        CreateMap<Room, CreateRoomResponse>()
            .ForMember(dest => dest.RoomId, opt => opt.MapFrom(src => src.Id));

        CreateMap<Room, RoomDto>()
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()));
    }
}
