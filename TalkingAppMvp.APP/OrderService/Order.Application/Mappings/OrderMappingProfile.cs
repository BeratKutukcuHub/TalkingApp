using AutoMapper;
using TalkingAppMvp.APP.Order.Application.Features.Order.Responses;
using TalkingAppMvp.APP.Order.Application.Interfaces;

namespace TalkingAppMvp.APP.Order.Application.Mappings;

public class OrderMappingProfile : Profile
{
    public OrderMappingProfile()
    {
        CreateMap<Domain.Entities.Order, OrderDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => (OrderStatusDto)src.Status));
        
        CreateMap<Domain.Entities.Order, GetOrderResponse>()
            .ForMember(dest => dest.OrderId, opt => opt.MapFrom(src => src.Id));
        
        CreateMap<Domain.Entities.Order, CreateOrderResponse>()
            .ForMember(dest => dest.OrderId, opt => opt.MapFrom(src => src.Id));
    }
}
