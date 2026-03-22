using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.APP.Identity.Domain.Entities;

namespace TalkingAppMvp.APP.ContextService.Configurations;

public static class IdentityEntityConfiguration
{
    public static void Configure(ModelBuilder modelBuilder)
    {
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
            
            // Ignore PhoneNumber until migration is run
            entity.Ignore(u => u.PhoneNumber);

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
    }
}
