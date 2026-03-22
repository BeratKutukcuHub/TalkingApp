using AutoMapper;
using TalkingAppMvp.APP.Payment.Application.Features.Payment.Responses;

namespace TalkingAppMvp.APP.Payment.Application.Mappings;

public class PaymentMappingProfile : Profile
{
    public PaymentMappingProfile()
    {
        CreateMap<Domain.Entities.Payment, GetPaymentResponse>();
    }
}
