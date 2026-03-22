using Microsoft.EntityFrameworkCore;

namespace TalkingAppMvp.APP.ContextService.Configurations;

public static class PaymentEntityConfiguration
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<APP.Payment.Domain.Entities.Payment>(entity =>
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
