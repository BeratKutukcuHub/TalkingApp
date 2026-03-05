using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TalkingAppMvp.APP.Report.Application.Interfaces;
using TalkingAppMvp.APP.Report.Application.Services;
using TalkingAppMvp.APP.Report.Application.Consumers;

namespace TalkingAppMvp.APP.Report.Application;

public static class ReportApplicationDependencyInjection
{
    public static IServiceCollection AddReportApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);

        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<SalesReportEventConsumer>();

        return services;
    }
}


