using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;

namespace TalkingAppMvp.APP.ContextService.Persistence;

public class BaseDatabaseContextFactory : IDesignTimeDbContextFactory<BaseDatabaseContext>
{
    public BaseDatabaseContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../TalkingApp.API"))
            .AddJsonFile("appsettings.json")
            .Build();

        var connectionString = configuration.GetSection("MSSQL:ConnectionString").Value;

        var optionsBuilder = new DbContextOptionsBuilder<BaseDatabaseContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new BaseDatabaseContext(optionsBuilder.Options);
    }
}