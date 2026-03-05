using Microsoft.EntityFrameworkCore;

namespace TalkingAppMvp.APP.Order.Infrastructure.Persistence;

public class OrderDbContext : DbContext
{
    public DbSet<Domain.Entities.Order> Orders { get; set; }

    public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Domain.Entities.Order>(entity =>
        {
            entity.HasKey(o => o.Id);

            entity.HasIndex(o => o.ConversationId)
                .IsUnique();

            entity.HasIndex(o => o.UserId);
            entity.HasIndex(o => o.Status);

            entity.Property(o => o.UserId).IsRequired();
            entity.Property(o => o.PlanId).IsRequired();
            entity.Property(o => o.PlanName).IsRequired().HasMaxLength(200);
            entity.Property(o => o.Amount).IsRequired().HasColumnType("decimal(18,2)");
            entity.Property(o => o.ConversationId).IsRequired().HasMaxLength(100);
            entity.Property(o => o.Status).IsRequired();
            entity.Property(o => o.IyzicoPaymentUrl).HasMaxLength(500);
            entity.Property(o => o.CreatedOrderAt).IsRequired();
            entity.Property(o => o.CreatedAt).IsRequired();
        });
    }
}
