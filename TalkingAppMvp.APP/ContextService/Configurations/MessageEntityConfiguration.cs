using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.APP.Message.Domain.Entities;

namespace TalkingAppMvp.APP.ContextService.Configurations;

public static class MessageEntityConfiguration
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Room>(entity =>
        {
            entity.HasKey(r => r.Id);

            entity.Property(r => r.Name).IsRequired().HasMaxLength(200);
            entity.Property(r => r.Avatar).HasMaxLength(10);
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

        modelBuilder.Entity<RoomInvite>(entity =>
        {
            entity.HasKey(ri => ri.Id);

            entity.Property(ri => ri.RoomId).IsRequired();
            entity.Property(ri => ri.InviterId).IsRequired();
            entity.Property(ri => ri.InvitedUserId).IsRequired();
            entity.Property(ri => ri.Status).IsRequired();
            entity.Property(ri => ri.InvitedAt).IsRequired();

            entity.HasIndex(ri => ri.InvitedUserId);
            entity.HasIndex(ri => new { ri.RoomId, ri.InvitedUserId });
            entity.HasIndex(ri => new { ri.InvitedUserId, ri.Status });
        });

        modelBuilder.Entity<MessageSettings>(entity =>
        {
            entity.HasKey(ms => ms.Id);

            entity.Property(ms => ms.UserId).IsRequired();
            entity.Property(ms => ms.AutoSave).IsRequired();
            entity.Property(ms => ms.BubbleColor).IsRequired().HasMaxLength(20);
            entity.Property(ms => ms.FontColor).IsRequired().HasMaxLength(20);
            entity.Property(ms => ms.RequireApproval).IsRequired();

            entity.HasIndex(ms => ms.UserId).IsUnique();
        });
    }
}
