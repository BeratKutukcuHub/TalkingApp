using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Analytics.Infrastructure.Persistence;

public class AnalyticsDbContext : DbContext
{
    public DbSet<AnalyticsEvent> AnalyticsEvents { get; set; }
    public DbSet<AuditLog> AnalyticsServiceAuditLogs { get; set; }

    public AnalyticsDbContext(DbContextOptions<AnalyticsDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AnalyticsEvent>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.EventType)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Timestamp)
                .IsRequired();

            entity.Property(e => e.CorrelationId)
                .IsRequired()
                .HasMaxLength(100);

            entity.OwnsOne(e => e.Metadata, metadata =>
            {
                metadata.ToJson("Metadata");
            });

            entity.Property(e => e.Currency)
                .HasMaxLength(3);

            entity.HasIndex(e => e.Timestamp)
                .HasDatabaseName("IX_AnalyticsEvents_Timestamp");

            entity.HasIndex(e => e.EventType)
                .HasDatabaseName("IX_AnalyticsEvents_EventType");

            entity.HasIndex(e => e.UserId)
                .HasDatabaseName("IX_AnalyticsEvents_UserId");

            entity.HasIndex(e => new { e.EventType, e.Timestamp })
                .HasDatabaseName("IX_AnalyticsEvents_EventType_Timestamp");
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.ServiceType)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.EntityName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Action)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.IpAddress)
                .HasMaxLength(50);

            entity.Property(e => e.UserAgent)
                .HasMaxLength(500);

            entity.HasIndex(e => e.ServiceType)
                .HasDatabaseName("IX_AuditLog_ServiceType");

            entity.HasIndex(e => e.EntityName)
                .HasDatabaseName("IX_AuditLog_EntityName");

            entity.HasIndex(e => e.CreatedAt)
                .HasDatabaseName("IX_AuditLog_CreatedAt");

            entity.HasIndex(e => new { e.ServiceType, e.CreatedAt })
                .HasDatabaseName("IX_AuditLog_ServiceType_CreatedAt");
        });
    }
}
