using MediatR;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.APP.Identity.Application.Features.User.Queries_Commands;
using TalkingAppMvp.APP.Identity.Application.Services;

namespace TalkingAppMvp.APP.Identity.Application.Features.User.Handlers;

public class BanUserCommandHandler : BaseHandler<BanUserCommand, Unit, BanUserCommandHandler>
{
    private readonly IUserService _userService;

    public BanUserCommandHandler(
        IServiceContext context,
        IUserService userService)
        : base(context)
    {
        _userService = userService;
    }

    public override async Task<Unit> Handle(BanUserCommand request, CancellationToken ct)
    {
        await _userService.BanUserAsync(request.UserId, ct);
        await Context.UnitOfWork.SaveChangesAsync(ct);
        
        return Unit.Value;
    }
}