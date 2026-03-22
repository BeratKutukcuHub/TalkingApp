using AutoMapper;
using TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Responses;
using TalkingAppMvp.APP.Message.Domain.Entities;

namespace TalkingAppMvp.APP.Message.Application.Mappings;

public class MessageSettingsMappingProfile : Profile
{
    public MessageSettingsMappingProfile()
    {
        CreateMap<MessageSettings, MessageSettingsResponse>();
        CreateMap<MessageSettings, InviteSettingsResponse>();
    }
}
