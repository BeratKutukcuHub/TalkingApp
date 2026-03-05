using Microsoft.EntityFrameworkCore;

namespace TalkingAppMvp.APP.Payment.Infrastructure.Persistence;

public class PaymentDbContext : DbContext
{
    public DbSet<Domain.Entities.Payment> Payments { get; set; }

    public PaymentDbContext(DbContextOptions<PaymentDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Domain.Entities.Payment>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.HasIndex(p => p.ConversationId)
                .IsUnique();

            entity.HasIndex(p => p.OrderId);
            entity.HasIndex(p => p.UserId);

            entity.Property(p => p.OrderId).IsRequired();
            entity.Property(p => p.UserId).IsRequired();
            entity.Property(p => p.PlanId).IsRequired();
            entity.Property(p => p.Amount).IsRequired().HasColumnType("decimal(18,2)");
            entity.Property(p => p.ConversationId).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Status).IsRequired();
            entity.Property(p => p.IyzicoPaymentId).HasMaxLength(100);
            entity.Property(p => p.IyzicoTransactionId).HasMaxLength(100);
            entity.Property(p => p.PaymentDate).IsRequired();
            entity.Property(p => p.CreatedAt).IsRequired();
        });
    }
}
