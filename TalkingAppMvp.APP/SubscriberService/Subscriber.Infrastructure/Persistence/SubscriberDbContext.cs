using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.APP.Subscriber.Domain.Entities;
using TalkingAppMvp.APP.Subscriber.Domain.ValueObjects;

namespace TalkingAppMvp.APP.Subscriber.Infrastructure.Persistence;

public class SubscriberDbContext : DbContext
{
    public DbSet<Plan> Plans { get; set; }

    public SubscriberDbContext(DbContextOptions<SubscriberDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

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
                limits.Property(l => l.CanApplyRoomRestrictions).IsRequired();
                limits.Property(l => l.CanCustomizeRoomAppearance).IsRequired();
                limits.Property(l => l.CanToggleRoomVisibility).IsRequired();
            });

            entity.OwnsMany(p => p.Subscriptions, subscription =>
            {
                subscription.Property(s => s.UserId).IsRequired();
                subscription.Property(s => s.StartDate).IsRequired();
                subscription.Property(s => s.IsActive).IsRequired();
                subscription.Property(s => s.AutoRenew).IsRequired();
                subscription.Property(s => s.CurrentRoomCount).IsRequired();
                subscription.Property(s => s.DailyMessageCount).IsRequired();
                subscription.Property(s => s.LastMessageResetDate).IsRequired();
                
                subscription.HasIndex(s => s.UserId);
                subscription.HasIndex(s => new { s.UserId, s.IsActive });
            });
        });

        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        var freePlanId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        var premiumPlanId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
        var advancedPlanId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");
        var seedDate = new DateTime(2026, 2, 28, 0, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<Plan>().HasData(
            new
            {
                Id = freePlanId,
                Name = "Free",
                Description = "Free plan with basic features",
                Price = 0m,
                DurationInDays = 0,
                IsActive = true,
                CreatedAt = seedDate,
                UpdatedAt = (DateTime?)null,
                CreatedBy = (Guid?)null,
                UpdatedBy = (Guid?)null,
                IsDeleted = false
            },
            new
            {
                Id = premiumPlanId,
                Name = "Premium",
                Description = "Premium plan with advanced features",
                Price = 9.99m,
                DurationInDays = 30,
                IsActive = true,
                CreatedAt = seedDate,
                UpdatedAt = (DateTime?)null,
                CreatedBy = (Guid?)null,
                UpdatedBy = (Guid?)null,
                IsDeleted = false
            },
            new
            {
                Id = advancedPlanId,
                Name = "Advanced",
                Description = "Advanced plan with unlimited features",
                Price = 29.99m,
                DurationInDays = 30,
                IsActive = true,
                CreatedAt = seedDate,
                UpdatedAt = (DateTime?)null,
                CreatedBy = (Guid?)null,
                UpdatedBy = (Guid?)null,
                IsDeleted = false
            }
        );

        modelBuilder.Entity<Plan>().OwnsOne(p => p.Limits).HasData(
            new
            {
                PlanId = freePlanId,
                MaxRooms = 2,
                MaxRoomParticipants = 5,
                MaxDailyMessages = 50,
                CanApplyRoomRestrictions = false,
                CanCustomizeRoomAppearance = false,
                CanToggleRoomVisibility = false
            },
            new
            {
                PlanId = premiumPlanId,
                MaxRooms = 10,
                MaxRoomParticipants = 25,
                MaxDailyMessages = 500,
                CanApplyRoomRestrictions = true,
                CanCustomizeRoomAppearance = true,
                CanToggleRoomVisibility = true
            },
            new
            {
                PlanId = advancedPlanId,
                MaxRooms = -1,
                MaxRoomParticipants = 100,
                MaxDailyMessages = -1,
                CanApplyRoomRestrictions = true,
                CanCustomizeRoomAppearance = true,
                CanToggleRoomVisibility = true
            }
        );

        var adminUserId = Guid.Parse("33333333-3333-3333-3333-333333333333");
        
        modelBuilder.Entity<Plan>().OwnsMany(p => p.Subscriptions).HasData(
            new
            {
                Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                PlanId = freePlanId,
                UserId = adminUserId,
                StartDate = seedDate,
                EndDate = (DateTime?)null,
                IsActive = true,
                AutoRenew = false,
                CurrentRoomCount = 0,
                DailyMessageCount = 0,
                LastMessageResetDate = seedDate,
                CreatedAt = seedDate,
                UpdatedAt = (DateTime?)null,
                CreatedBy = (Guid?)null,
                UpdatedBy = (Guid?)null,
                IsDeleted = false
            }
        );
    }
}
