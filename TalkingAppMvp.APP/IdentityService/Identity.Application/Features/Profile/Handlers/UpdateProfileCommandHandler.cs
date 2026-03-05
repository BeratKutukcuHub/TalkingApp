using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Application.Features.Profile.Queries_Commands;
using TalkingAppMvp.APP.Identity.Application.Features.Profile.Responses;
using TalkingAppMvp.APP.Identity.Application.Services;

namespace TalkingAppMvp.APP.Identity.Application.Features.Profile.Handlers;

public class UpdateProfileCommandHandler : BaseHandler<UpdateProfileCommand, UpdateProfileResponse, UpdateProfileCommandHandler>
{
    private readonly IProfileService _profileService;

    public UpdateProfileCommandHandler(
        IHandlerContext context,
        IProfileService profileService)
        : base(context)
    {
        _profileService = profileService;
    }

    public override async Task<UpdateProfileResponse> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
    {
        var profileId = await _profileService.UpdateProfileAsync(
            request.UserId,
            request.Bio,
            request.AvatarUrl,
            request.PhoneNumber,
            request.DateOfBirth,
            request.Gender,
            cancellationToken);

        return new UpdateProfileResponse(profileId);
    }
}







