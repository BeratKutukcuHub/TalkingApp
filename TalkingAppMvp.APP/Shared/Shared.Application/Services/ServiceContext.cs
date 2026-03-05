using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.App.Shared.Application.Services;

public class ServiceContext : IServiceContext
{
    public IUnitOfWork UnitOfWork { get; }
    public ICurrentUser CurrentUser { get; }

    public ServiceContext(
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser)
    {
        UnitOfWork = unitOfWork;
        CurrentUser = currentUser;
    }
}
