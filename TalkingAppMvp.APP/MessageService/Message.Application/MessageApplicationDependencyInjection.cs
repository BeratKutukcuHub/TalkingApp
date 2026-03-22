using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Message.Application.Services;

namespace TalkingAppMvp.APP.Message.Application;

public static class MessageApplicationDependencyInjection
{
    public static IServiceCollection AddMessageApplicationServices(
        this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);

        services.AddScoped<IRoomService, RoomService>();
        services.AddScoped<IChatMessageService, ChatMessageService>();
        services.AddScoped<IRoomMemberService, RoomMemberService>();
        services.AddScoped<IMessageSettingsService, MessageSettingsService>();
        services.AddScoped<IRoomInviteService, RoomInviteService>();
        services.AddScoped<IChatListService, ChatListService>();

        return services;
    }
}
