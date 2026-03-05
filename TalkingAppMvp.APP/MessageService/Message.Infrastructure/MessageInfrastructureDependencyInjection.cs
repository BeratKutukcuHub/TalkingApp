using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Infrastructure;
using TalkingAppMvp.App.Shared.Infrastructure.Concrete;
using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Message.Infrastructure.Persistence;
using TalkingAppMvp.APP.Message.Infrastructure.Repositories;

namespace TalkingAppMvp.APP.Message.Infrastructure;

public static class MessageInfrastructureDependencyInjection
{
    public static IServiceCollection AddMessageInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSharedInfrastructure<MessageDbContext>(configuration);

        services.AddScoped<IRoomRepository, RoomRepository>();
        services.AddScoped<IChatMessageRepository, ChatMessageRepository>();
        services.AddScoped<IRoomMemberRepository, RoomMemberRepository>();
        
        services.AddScoped<IUnitOfWork>(sp => new UnitOfWork<MessageDbContext>(sp.GetRequiredService<MessageDbContext>()));

        return services;
    }
}
