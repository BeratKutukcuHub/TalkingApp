using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Application.Features.Profile.Queries_Commands;
using TalkingAppMvp.APP.Identity.Application.Features.Profile.Responses;
using TalkingAppMvp.APP.Identity.Application.Services;

namespace TalkingAppMvp.APP.Identity.Application.Features.Profile.Handlers;

public class CreateProfileCommandHandler : BaseHandler<CreateProfileCommand, CreateProfileResponse, CreateProfileCommandHandler>
{
    private readonly IProfileService _profileService;

    public CreateProfileCommandHandler(
        IServiceContext context,
        IProfileService profileService)
        : base(context)
    {
        _profileService = profileService;
    }

    public override async Task<CreateProfileResponse> Handle(CreateProfileCommand request, CancellationToken cancellationToken)
    {
        var profileId = await _profileService.CreateProfileAsync(request.UserId, cancellationToken);

        return new CreateProfileResponse(profileId);
    }
}







