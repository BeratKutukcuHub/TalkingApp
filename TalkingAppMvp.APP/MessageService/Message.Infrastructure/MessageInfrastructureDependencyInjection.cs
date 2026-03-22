using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Message.Infrastructure.Repositories;

namespace TalkingAppMvp.APP.Message.Infrastructure;

public static class MessageInfrastructureDependencyInjection
{
    public static IServiceCollection AddMessageInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IRoomRepository, RoomRepository>();
        services.AddScoped<IChatMessageRepository, ChatMessageRepository>();
        services.AddScoped<IRoomMemberRepository, RoomMemberRepository>();
        services.AddScoped<IMessageSettingsRepository, MessageSettingsRepository>();
        services.AddScoped<IRoomInviteRepository, RoomInviteRepository>();

        return services;
    }
}
