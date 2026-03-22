using Microsoft.Extensions.Options;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Application.Features.User.Queries_Commands;
using TalkingAppMvp.APP.Identity.Application.Configuration;
using TalkingAppMvp.APP.Identity.Application.Features.User.Responses;
using TalkingAppMvp.APP.Identity.Application.Services;

namespace TalkingAppMvp.APP.Identity.Application.Features.User.Handlers;

public class RegisterUserCommandHandler : BaseHandler<RegisterUserCommand, RegisterUserResponse, RegisterUserCommandHandler>
{
    private readonly IUserService _userService;
    private readonly DefaultPlanConfiguration _defaultPlanConfig;

    public RegisterUserCommandHandler(
        IServiceContext context,
        IUserService userService,
        IOptions<DefaultPlanConfiguration> defaultPlanConfig)
        : base(context)
    {
        _userService = userService;
        _defaultPlanConfig = defaultPlanConfig.Value;
    }

    public override async Task<RegisterUserResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var userId = await _userService.RegisterUserAsync(
            request.Username,
            request.Email,
            request.Password,
            request.FirstName,
            request.LastName,
            _defaultPlanConfig.PlanId,
            cancellationToken);

        return new RegisterUserResponse(userId);
    }
}







