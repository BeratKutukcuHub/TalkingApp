using AutoMapper;
using TalkingAppMvp.APP.Subscriber.Application.Features.Plan.Responses;
using TalkingAppMvp.APP.Subscriber.Application.Interfaces;
using TalkingAppMvp.APP.Subscriber.Domain.Entities;
using TalkingAppMvp.APP.Subscriber.Domain.ValueObjects;

namespace TalkingAppMvp.APP.Subscriber.Application.Mappings;

public class PlanMappingProfile : Profile
{
    public PlanMappingProfile()
    {
        CreateMap<Plan, GetPlanResponse>();
        CreateMap<Plan, CreatePlanResponse>();
        CreateMap<Plan, PlanDto>()
            .ForMember(dest => dest.Limits, opt => opt.MapFrom(src => src.Limits));
        CreateMap<PlanLimits, PlanLimitsDto>();
    }
}
