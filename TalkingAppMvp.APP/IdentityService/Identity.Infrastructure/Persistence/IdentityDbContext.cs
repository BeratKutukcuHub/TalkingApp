using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.APP.Identity.Domain.Entities;

namespace TalkingAppMvp.APP.Identity.Infrastructure.Persistence;

public class IdentityDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Profile> Profiles { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }

    public IdentityDbContext(DbContextOptions<IdentityDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);

            entity.HasIndex(u => u.Email).IsUnique();
            entity.HasIndex(u => u.Username).IsUnique();

            entity.Property(u => u.Username).IsRequired();
            entity.Property(u => u.Email).IsRequired();
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.Property(u => u.FirstName).IsRequired();
            entity.Property(u => u.LastName).IsRequired();

            entity.OwnsOne(u => u.RefreshToken, rt =>
            {
                rt.Property(r => r.Token).IsRequired();
                rt.HasIndex(r => r.Token).IsUnique();
                rt.Property(r => r.IsRevoked).IsRequired();
            });

            entity.HasOne(u => u.Profile)
                .WithOne(p => p.User)
                .HasForeignKey<Profile>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(u => u.UserRoles)
                .WithOne(ur => ur.User)
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(r => r.Id);

            entity.HasIndex(r => r.Name).IsUnique();

            entity.Property(r => r.Name).IsRequired().HasMaxLength(100);
            entity.Property(r => r.Description).IsRequired().HasMaxLength(500);
            entity.Property(r => r.IsActive).IsRequired();

            entity.HasMany(r => r.UserRoles)
                .WithOne(ur => ur.Role)
                .HasForeignKey(ur => ur.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Profile>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.HasIndex(p => p.UserId).IsUnique();

            entity.Property(p => p.UserId).IsRequired();

            entity.OwnsOne(p => p.Address, a =>
            {
                a.Property(ad => ad.Country).IsRequired().HasMaxLength(100);
                a.Property(ad => ad.City).IsRequired().HasMaxLength(100);
                a.Property(ad => ad.Street).HasMaxLength(200);
                a.Property(ad => ad.PostalCode).HasMaxLength(20);
            });

            entity.OwnsMany(p => p.SocialMedias, sm =>
            {
                sm.Property(s => s.Platform).IsRequired().HasMaxLength(50);
                sm.Property(s => s.Url).IsRequired().HasMaxLength(500);
            });
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(ur => ur.Id);

            entity.HasIndex(ur => new { ur.UserId, ur.RoleId }).IsUnique();

            entity.Property(ur => ur.AssignedAt).IsRequired();
        });

        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        var adminRoleId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var userRoleId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var adminUserId = Guid.Parse("33333333-3333-3333-3333-333333333333");
        var seedDate = new DateTime(2026, 2, 28, 0, 0, 0, DateTimeKind.Utc);
        var adminPasswordHash = "$2a$11$xQZ9J5J5J5J5J5J5J5J5J.J5J5J5J5J5J5J5J5J5J5J5J5J5J5";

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

        modelBuilder.Entity<User>().HasData(
            new
            {
                Id = adminUserId,
                Username = "admin",
                Email = "admin@talkingapp.com",
                PasswordHash = adminPasswordHash,
                FirstName = "System",
                LastName = "Administrator",
                PlanId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                CreatedAt = seedDate,
                UpdatedAt = (DateTime?)null,
                CreatedBy = (Guid?)null,
                UpdatedBy = (Guid?)null,
                IsDeleted = false
            }
        );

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
    }
}

