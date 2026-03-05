using Microsoft.EntityFrameworkCore;

namespace TalkingAppMvp.APP.Report.Infrastructure.Persistence;

public class ReportDbContext : DbContext
{
    public DbSet<Domain.Entities.Report> Reports { get; set; }

    public ReportDbContext(DbContextOptions<ReportDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Domain.Entities.Report>(entity =>
        {
            entity.ToTable("Reports");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Type).IsRequired();
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.Title).IsRequired().HasMaxLength(500);
            entity.Property(e => e.ErrorMessage).HasMaxLength(1000);
            entity.Property(e => e.ParametersJson).IsRequired();
            
            entity.OwnsOne(e => e.DateRange, dr =>
            {
                dr.Property(d => d.StartDate).HasColumnName("StartDate").IsRequired();
                dr.Property(d => d.EndDate).HasColumnName("EndDate").IsRequired();
            });
            
            entity.OwnsOne(e => e.FileMetadata, fm =>
            {
                fm.Property(f => f.FileName).HasColumnName("FileName").HasMaxLength(500);
                fm.Property(f => f.FilePath).HasColumnName("FilePath").HasMaxLength(1000);
                fm.Property(f => f.FileSizeBytes).HasColumnName("FileSizeBytes");
                fm.Property(f => f.ContentType).HasColumnName("ContentType").HasMaxLength(200);
                fm.Property(f => f.DownloadUrl).HasColumnName("DownloadUrl").HasMaxLength(1000);
                fm.Property(f => f.ExpiresAt).HasColumnName("ExpiresAt");
            });
            
            entity.HasIndex(e => e.Type);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.RequestedByUserId);
            entity.HasIndex(e => e.CreatedAt);
        });

        base.OnModelCreating(modelBuilder);
    }
}