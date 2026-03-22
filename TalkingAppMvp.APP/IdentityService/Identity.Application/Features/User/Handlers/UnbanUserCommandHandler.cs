using MediatR;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.APP.Identity.Application.Features.User.Queries_Commands;
using TalkingAppMvp.APP.Identity.Application.Services;

namespace TalkingAppMvp.APP.Identity.Application.Features.User.Handlers;

public class UnbanUserCommandHandler : BaseHandler<UnbanUserCommand, Unit, UnbanUserCommandHandler>
{
    private readonly IUserService _userService;

    public UnbanUserCommandHandler(
        IServiceContext context,
        IUserService userService)
        : base(context)
    {
        _userService = userService;
    }

    public override async Task<Unit> Handle(UnbanUserCommand request, CancellationToken ct)
    {
        await _userService.UnbanUserAsync(request.UserId, ct);
        await Context.UnitOfWork.SaveChangesAsync(ct);
        
        return Unit.Value;
    }
}