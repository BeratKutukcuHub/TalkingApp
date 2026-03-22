using AutoMapper;
using TalkingAppMvp.APP.Identity.Application.Features.User.Responses;
using DomainUser = TalkingAppMvp.APP.Identity.Domain.Entities.User;

namespace TalkingAppMvp.APP.Identity.Application.Mappings;

public class UserMappingProfile : AutoMapper.Profile
{
    public UserMappingProfile()
    {
        CreateMap<DomainUser, GetUserResponse>();
        CreateMap<DomainUser, LoginUserResponse>()
            .ForMember(dest => dest.AccessToken, opt => opt.Ignore())
            .ForMember(dest => dest.RefreshToken, opt => opt.Ignore())
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id));
        CreateMap<DomainUser, RegisterUserResponse>()
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id));
    }
}
