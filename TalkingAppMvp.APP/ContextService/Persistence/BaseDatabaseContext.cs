using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.APP.Identity.Domain.Entities;
using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.APP.Notification.Domain.Entities;
using TalkingAppMvp.APP.Subscriber.Domain.Entities;
using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.APP.ContextService.Configurations;

namespace TalkingAppMvp.APP.ContextService.Persistence;

public class BaseDatabaseContext : DbContext
{
    // Identity Service Entities
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Profile> Profiles { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }

    // Message Service Entities
    public DbSet<Room> Rooms { get; set; }
    public DbSet<ChatMessage> ChatMessages { get; set; }
    public DbSet<RoomMember> RoomMembers { get; set; }
    public DbSet<RoomInvite> RoomInvites { get; set; }
    public DbSet<MessageSettings> MessageSettings { get; set; }

    // Order Service Entities
    public DbSet<Order.Domain.Entities.Order> Orders { get; set; }

    // Payment Service Entities
    public DbSet<Payment.Domain.Entities.Payment> Payments { get; set; }

    // Subscriber Service Entities
    public DbSet<Plan> Plans { get; set; }
    public DbSet<Subscription> Subscriptions { get; set; }

    // Notification Service Entities
    public DbSet<NotificationLog> NotificationLogs { get; set; }

    // Report Service Entities
    public DbSet<Report.Domain.Entities.Report> Reports { get; set; }

    // Analytics Service Entities
    public DbSet<AnalyticsEvent> AnalyticsEvents { get; set; }
    public DbSet<AuditLog> AnalyticsServiceAuditLogs { get; set; }

    public BaseDatabaseContext(DbContextOptions<BaseDatabaseContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply configurations from separate files
        IdentityEntityConfiguration.Configure(modelBuilder);
        MessageEntityConfiguration.Configure(modelBuilder);
        OrderEntityConfiguration.Configure(modelBuilder);
        PaymentEntityConfiguration.Configure(modelBuilder);
        SubscriberEntityConfiguration.Configure(modelBuilder);
        NotificationEntityConfiguration.Configure(modelBuilder);
        ReportEntityConfiguration.Configure(modelBuilder);
        AnalyticsEntityConfiguration.Configure(modelBuilder);
        
        // Seed data
        SeedDataConfiguration.Seed(modelBuilder);
    }
}
