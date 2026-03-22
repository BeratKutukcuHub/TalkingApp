using AutoMapper;
using TalkingAppMvp.APP.Identity.Application.Features.Profile.Responses;
using TalkingAppMvp.APP.Identity.Domain.ValueObjects;
using DomainProfile = TalkingAppMvp.APP.Identity.Domain.Entities.Profile;

namespace TalkingAppMvp.APP.Identity.Application.Mappings;

public class ProfileMappingProfile : AutoMapper.Profile
{
    public ProfileMappingProfile()
    {
        CreateMap<DomainProfile, GetProfileResponse>();
        CreateMap<DomainProfile, UpdateProfileResponse>()
            .ForMember(dest => dest.ProfileId, opt => opt.MapFrom(src => src.Id));
        CreateMap<DomainProfile, CreateProfileResponse>()
            .ForMember(dest => dest.ProfileId, opt => opt.MapFrom(src => src.Id));
        
        CreateMap<Address, AddressDto>();
        CreateMap<SocialMedia, SocialMediaDto>();
    }
}
