using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.APP.Identity.Domain.Entities;
using TalkingAppMvp.APP.Subscriber.Domain.Entities;

namespace TalkingAppMvp.APP.ContextService.Configurations;

public static class SeedDataConfiguration
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        var adminRoleId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var userRoleId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var adminUserId = Guid.Parse("33333333-3333-3333-3333-333333333333");
        var freePlanId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        var premiumPlanId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
        var advancedPlanId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");
        var seedDate = new DateTime(2026, 2, 28, 0, 0, 0, DateTimeKind.Utc);
        
        // Password: admin123
        var adminPasswordHash = "$2a$11$1k1NSCp5Z6pLuarFPMMEIuUqerVXdA/K9L92w.4S9lG2HkotaRUc.";

        // Seed Roles
        modelBuilder.Entity<Role>().HasData(
            new
            {
                Id = adminRoleId,
                Name = "Admin",
                Description = "Administrator role with full access",
                IsActive = true,
                CreatedAt = seedDate,
                UpdatedAt = (DateTime?)null,
                CreatedBy = (Guid?)null,
                UpdatedBy = (Guid?)null,
                IsDeleted = false
            },
            new
            {
                Id = userRoleId,
                Name = "User",
                Description = "Standard user role",
                IsActive = true,
                CreatedAt = seedDate,
                UpdatedAt = (DateTime?)null,
                CreatedBy = (Guid?)null,
                UpdatedBy = (Guid?)null,
                IsDeleted = false
            }
        );

        // Seed Admin User
        modelBuilder.Entity<User>().HasData(
            new
            {
                Id = adminUserId,
                Username = "admin",
                Email = "admin@talkingapp.com",
                PasswordHash = adminPasswordHash,
                FirstName = "System",
                LastName = "Administrator",
                PlanId = freePlanId,
                IsActive = true,
                IsBanned = false,
                CreatedAt = seedDate,
                UpdatedAt = (DateTime?)null,
                CreatedBy = (Guid?)null,
                UpdatedBy = (Guid?)null,
                IsDeleted = false
            }
        );

        // Seed UserRole
        modelBuilder.Entity<UserRole>().HasData(
            new
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                UserId = adminUserId,
                RoleId = adminRoleId,
                AssignedAt = seedDate,
                CreatedAt = seedDate,
                UpdatedAt = (DateTime?)null,
                CreatedBy = (Guid?)null,
                UpdatedBy = (Guid?)null,
                IsDeleted = false
            }
        );

        // Seed Profile
        modelBuilder.Entity<Profile>().HasData(
            new
            {
                Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                UserId = adminUserId,
                Bio = (string?)null,
                AvatarUrl = (string?)null,
                PhoneNumber = (string?)null,
                DateOfBirth = (DateTime?)null,
                Gender = (int?)null,
                CreatedAt = seedDate,
                UpdatedAt = (DateTime?)null,
                CreatedBy = (Guid?)null,
                UpdatedBy = (Guid?)null,
                IsDeleted = false
            }
        );

        // Seed Plans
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

        // Seed Plan Limits
        modelBuilder.Entity<Plan>().OwnsOne(p => p.Limits).HasData(
            new
            {
                PlanId = freePlanId,
                MaxRooms = 2,
                MaxRoomParticipants = 5,
                MaxDailyMessages = 50,
                MaxAIMessages = 10,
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
                MaxAIMessages = 100,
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
                MaxAIMessages = -1,
                CanApplyRoomRestrictions = true,
                CanCustomizeRoomAppearance = true,
                CanToggleRoomVisibility = true
            }
        );

        // Seed Admin Subscription
        modelBuilder.Entity<Subscription>().HasData(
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
                CurrentMessageUsage = 0,
                CurrentRoomCreatedUsage = 0,
                CurrentJoinToRoomUsage = 0,
                CurrentAIUsage = 0,
                CreatedAt = seedDate,
                UpdatedAt = (DateTime?)null,
                CreatedBy = (Guid?)null,
                UpdatedBy = (Guid?)null,
                IsDeleted = false
            }
        );
    }
}
