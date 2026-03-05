using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Application.Features.Profile.Queries_Commands;
using TalkingAppMvp.APP.Identity.Application.Features.Profile.Responses;
using TalkingAppMvp.APP.Identity.Application.Services;

namespace TalkingAppMvp.APP.Identity.Application.Features.Profile.Handlers;

public class GetProfileByUserIdQueryHandler : BaseHandler<GetProfileByUserIdQuery, GetProfileResponse?, GetProfileByUserIdQueryHandler>
{
    private readonly IProfileService _profileService;

    public GetProfileByUserIdQueryHandler(
        IHandlerContext context,
        IProfileService profileService)
        : base(context)
    {
        _profileService = profileService;
    }

    public override async Task<GetProfileResponse?> Handle(GetProfileByUserIdQuery request, CancellationToken cancellationToken)
    {
        var profile = await _profileService.GetByUserIdAsync(request.UserId, cancellationToken);

        if (profile == null)
        {
            return null;
        }

        var addressDto = profile.Address != null 
            ? new AddressDto(profile.Address.Country, profile.Address.City, profile.Address.Street, profile.Address.PostalCode)
            : null;

        var socialMediaDtos = profile.SocialMedias.Select(sm => new SocialMediaDto(sm.Platform, sm.Url)).ToList();

        return new GetProfileResponse(profile.Id, profile.UserId,
        profile.Bio, profile.AvatarUrl,
        profile.PhoneNumber, profile.DateOfBirth,
        profile.Gender, addressDto, socialMediaDtos,
        profile.CreatedAt);
    }
}







