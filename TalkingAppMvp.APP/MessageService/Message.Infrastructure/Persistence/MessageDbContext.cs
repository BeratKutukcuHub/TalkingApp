using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.APP.Message.Domain.Entities;

namespace TalkingAppMvp.APP.Message.Infrastructure.Persistence;

public class MessageDbContext : DbContext
{
    public DbSet<Room> Rooms { get; set; }
    public DbSet<ChatMessage> ChatMessages { get; set; }
    public DbSet<RoomMember> RoomMembers { get; set; }

    public MessageDbContext(DbContextOptions<MessageDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Room>(entity =>
        {
            entity.HasKey(r => r.Id);

            entity.Property(r => r.Name).IsRequired().HasMaxLength(200);
            entity.Property(r => r.Type).IsRequired();
            entity.Property(r => r.CreatedBy).IsRequired();
            entity.Property(r => r.MemberCount).IsRequired();
            entity.Property(r => r.IsActive).IsRequired();

            entity.HasIndex(r => r.CreatedBy);
            entity.HasIndex(r => new { r.IsActive, r.CreatedAt });
        });

        modelBuilder.Entity<ChatMessage>(entity =>
        {
            entity.HasKey(m => m.Id);

            entity.Property(m => m.RoomId).IsRequired();
            entity.Property(m => m.SenderId).IsRequired();
            entity.Property(m => m.Content).IsRequired().HasMaxLength(4000);
            entity.Property(m => m.Status).IsRequired();

            entity.HasIndex(m => m.RoomId);
            entity.HasIndex(m => new { m.RoomId, m.CreatedAt });
            entity.HasIndex(m => m.SenderId);
        });

        modelBuilder.Entity<RoomMember>(entity =>
        {
            entity.HasKey(rm => rm.Id);

            entity.Property(rm => rm.RoomId).IsRequired();
            entity.Property(rm => rm.UserId).IsRequired();
            entity.Property(rm => rm.Role).IsRequired();
            entity.Property(rm => rm.IsActive).IsRequired();

            entity.HasIndex(rm => new { rm.RoomId, rm.UserId }).IsUnique();
            entity.HasIndex(rm => rm.UserId);
            entity.HasIndex(rm => new { rm.RoomId, rm.IsActive });
        });
    }
}
