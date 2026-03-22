using AutoMapper;
using TalkingAppMvp.APP.Subscriber.Application.Features.Plan.Responses;
using TalkingAppMvp.APP.Subscriber.Application.Features.Subscription.Responses;
using TalkingAppMvp.APP.Subscriber.Application.Interfaces;
using TalkingAppMvp.APP.Subscriber.Domain.Entities;
using TalkingAppMvp.APP.Subscriber.Domain.ValueObjects;

namespace TalkingAppMvp.APP.Subscriber.Application.Mappings;

public class SubscriptionMappingProfile : Profile
{
    public SubscriptionMappingProfile()
    {
        CreateMap<Subscription, GetUserSubscriptionResponse>();
        CreateMap<Subscription, CreateSubscriptionResponse>();
        CreateMap<Subscription, UpgradeSubscriptionResponse>()
            .ForMember(dest => dest.NewPlanId, opt => opt.MapFrom(src => src.PlanId))
            .ForMember(dest => dest.NewEndDate, opt => opt.MapFrom(src => src.EndDate));
        CreateMap<Subscription, CancelSubscriptionResponse>()
            .ForMember(dest => dest.Success, opt => opt.MapFrom(src => !src.IsActive));
        
        CreateMap<Subscription, UserSubscriptionDto>()
            .ForMember(dest => dest.Limits, opt => opt.MapFrom(src => src.Plan.Limits));
        
        CreateMap<Subscription, UserSubscriptionWithPlanDto>()
            .ForMember(dest => dest.Plan, opt => opt.MapFrom(src => src.Plan));
        
        CreateMap<Plan, PlanDto>();
        
        CreateMap<PlanLimits, Interfaces.PlanLimitsDto>();
        
        CreateMap<Plan, PlanResponse>();
        CreateMap<PlanLimits, PlanLimitsResponse>();
    }
}
