using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Infrastructure;
using TalkingAppMvp.App.Shared.Infrastructure.Concrete;
using TalkingAppMvp.App.Shared.Infrastructure.Repositories;
using TalkingAppMvp.APP.Report.Application.Interfaces;
using TalkingAppMvp.APP.Report.Infrastructure.Configuration;
using TalkingAppMvp.APP.Report.Infrastructure.Persistence;
using TalkingAppMvp.APP.Report.Infrastructure.Repositories;
using TalkingAppMvp.APP.Report.Infrastructure.Services;

namespace TalkingAppMvp.APP.Report.Infrastructure;

public static class ReportInfrastructureDependencyInjection
{
    public static IServiceCollection AddReportInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSharedInfrastructure<ReportDbContext>(configuration);
        
        services.Configure<FileStorageSettings>(configuration.GetSection("FILESTORAGE"));

        services.AddScoped<IReportRepository, ReportRepository>();
        
        services.AddScoped<IExcelService, ExcelService>();
        services.AddScoped<IPdfService, PdfService>();
        services.AddScoped<IFileStorageService, FileStorageService>();
        services.AddSingleton<ITemplateEngine, ScribanTemplateEngine>();
        
        services.AddScoped<IUnitOfWork>(sp => new UnitOfWork<ReportDbContext>(sp.GetRequiredService<ReportDbContext>()));

        return services;
    }
}
