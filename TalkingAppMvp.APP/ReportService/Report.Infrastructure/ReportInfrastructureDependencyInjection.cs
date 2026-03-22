using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TalkingAppMvp.APP.Report.Application.Interfaces;
using TalkingAppMvp.APP.Report.Infrastructure.Configuration;
using TalkingAppMvp.APP.Report.Infrastructure.Repositories;
using TalkingAppMvp.APP.Report.Infrastructure.Services;

namespace TalkingAppMvp.APP.Report.Infrastructure;

public static class ReportInfrastructureDependencyInjection
{
    public static IServiceCollection AddReportInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<FileStorageSettings>(configuration.GetSection("FILESTORAGE"));

        services.AddScoped<IReportRepository, ReportRepository>();
        
        services.AddScoped<IExcelService, ExcelService>();
        services.AddScoped<IPdfService, PdfService>();
        services.AddScoped<IFileStorageService, FileStorageService>();
        services.AddSingleton<ITemplateEngine, ScribanTemplateEngine>();

        return services;
    }
}
