namespace TalkingAppMvp.App.Shared.Application.Interfaces;

public interface IServiceContext
{
    IUnitOfWork UnitOfWork { get; }
    ICurrentUser CurrentUser { get; }
}
