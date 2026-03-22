using AutoMapper;
using TalkingAppMvp.APP.Message.Application.Features.Room.Responses;
using TalkingAppMvp.APP.Message.Domain.Entities;

namespace TalkingAppMvp.APP.Message.Application.Mappings;

public class ChatMessageMappingProfile : Profile
{
    public ChatMessageMappingProfile()
    {
        CreateMap<ChatMessage, RoomMessageDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.SenderUsername, opt => opt.Ignore());
    }
}
