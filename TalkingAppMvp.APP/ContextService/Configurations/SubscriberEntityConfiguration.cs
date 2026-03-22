using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.APP.Subscriber.Domain.Entities;

namespace TalkingAppMvp.APP.ContextService.Configurations;

public static class SubscriberEntityConfiguration
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Plan>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.HasIndex(p => p.Name).IsUnique();

            entity.Property(p => p.Name).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Description).IsRequired().HasMaxLength(500);
            entity.Property(p => p.Price).IsRequired().HasColumnType("decimal(18,2)");
            entity.Property(p => p.DurationInDays).IsRequired();
            entity.Property(p => p.IsActive).IsRequired();

            entity.OwnsOne(p => p.Limits, limits =>
            {
                limits.Property(l => l.MaxRooms).IsRequired();
                limits.Property(l => l.MaxRoomParticipants).IsRequired();
                limits.Property(l => l.MaxDailyMessages).IsRequired();
                limits.Property(l => l.MaxAIMessages).IsRequired();
                limits.Property(l => l.CanApplyRoomRestrictions).IsRequired();
                limits.Property(l => l.CanCustomizeRoomAppearance).IsRequired();
                limits.Property(l => l.CanToggleRoomVisibility).IsRequired();
            });
        });

        modelBuilder.Entity<Subscription>(entity =>
        {
            entity.HasKey(s => s.Id);

            entity.Property(s => s.UserId).IsRequired();
            entity.Property(s => s.PlanId).IsRequired();
            entity.Property(s => s.StartDate).IsRequired();
            entity.Property(s => s.IsActive).IsRequired();
            entity.Property(s => s.AutoRenew).IsRequired();
            entity.Property(s => s.CurrentRoomCount).IsRequired();
            entity.Property(s => s.CurrentMessageUsage).IsRequired();
            entity.Property(s => s.CurrentRoomCreatedUsage).IsRequired();
            entity.Property(s => s.CurrentJoinToRoomUsage).IsRequired();
            entity.Property(s => s.CurrentAIUsage).IsRequired();
            
            entity.HasIndex(s => s.UserId);
            entity.HasIndex(s => new { s.UserId, s.IsActive });

            entity.HasOne(s => s.Plan)
                  .WithMany()
                  .HasForeignKey(s => s.PlanId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
