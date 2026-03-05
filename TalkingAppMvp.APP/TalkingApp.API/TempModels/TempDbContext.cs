using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace TalkingApp.API.TempModels;

public partial class TempDbContext : DbContext
{
    public TempDbContext()
    {
    }

    public TempDbContext(DbContextOptions<TempDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AggregatedCounter> AggregatedCounters { get; set; }

    public virtual DbSet<AnalyticsEvent> AnalyticsEvents { get; set; }

    public virtual DbSet<AnalyticsServiceAuditLog> AnalyticsServiceAuditLogs { get; set; }

    public virtual DbSet<ChatMessage> ChatMessages { get; set; }

    public virtual DbSet<Counter> Counters { get; set; }

    public virtual DbSet<Hash> Hashes { get; set; }

    public virtual DbSet<Job> Jobs { get; set; }

    public virtual DbSet<JobParameter> JobParameters { get; set; }

    public virtual DbSet<JobQueue> JobQueues { get; set; }

    public virtual DbSet<List> Lists { get; set; }

    public virtual DbSet<NotificationLog> NotificationLogs { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<Plan> Plans { get; set; }

    public virtual DbSet<Profile> Profiles { get; set; }

    public virtual DbSet<Report> Reports { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Room> Rooms { get; set; }

    public virtual DbSet<RoomMember> RoomMembers { get; set; }

    public virtual DbSet<Schema> Schemas { get; set; }

    public virtual DbSet<Server> Servers { get; set; }

    public virtual DbSet<Set> Sets { get; set; }

    public virtual DbSet<SocialMedium> SocialMedia { get; set; }

    public virtual DbSet<State> States { get; set; }

    public virtual DbSet<Subscription> Subscriptions { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=TalkingApp;Integrated Security=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AggregatedCounter>(entity =>
        {
            entity.HasKey(e => e.Key).HasName("PK_HangFire_CounterAggregated");

            entity.ToTable("AggregatedCounter", "HangFire");

            entity.HasIndex(e => e.ExpireAt, "IX_HangFire_AggregatedCounter_ExpireAt").HasFilter("([ExpireAt] IS NOT NULL)");

            entity.Property(e => e.Key).HasMaxLength(100);
            entity.Property(e => e.ExpireAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<AnalyticsEvent>(entity =>
        {
            entity.HasIndex(e => e.EventType, "IX_AnalyticsEvents_EventType");

            entity.HasIndex(e => new { e.EventType, e.Timestamp }, "IX_AnalyticsEvents_EventType_Timestamp");

            entity.HasIndex(e => e.Timestamp, "IX_AnalyticsEvents_Timestamp");

            entity.HasIndex(e => e.UserId, "IX_AnalyticsEvents_UserId");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CorrelationId).HasMaxLength(100);
            entity.Property(e => e.Currency).HasMaxLength(3);
            entity.Property(e => e.EventType).HasMaxLength(100);
        });

        modelBuilder.Entity<AnalyticsServiceAuditLog>(entity =>
        {
            entity.HasIndex(e => e.CreatedAt, "IX_AuditLog_CreatedAt");

            entity.HasIndex(e => e.EntityName, "IX_AuditLog_EntityName");

            entity.HasIndex(e => e.ServiceType, "IX_AuditLog_ServiceType");

            entity.HasIndex(e => new { e.ServiceType, e.CreatedAt }, "IX_AuditLog_ServiceType_CreatedAt");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Action).HasMaxLength(50);
            entity.Property(e => e.EntityName).HasMaxLength(100);
            entity.Property(e => e.IpAddress).HasMaxLength(50);
            entity.Property(e => e.ServiceType).HasMaxLength(50);
            entity.Property(e => e.UserAgent).HasMaxLength(500);
        });

        modelBuilder.Entity<ChatMessage>(entity =>
        {
            entity.HasIndex(e => e.RoomId, "IX_ChatMessages_RoomId");

            entity.HasIndex(e => new { e.RoomId, e.CreatedAt }, "IX_ChatMessages_RoomId_CreatedAt");

            entity.HasIndex(e => e.SenderId, "IX_ChatMessages_SenderId");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Content).HasMaxLength(4000);
        });

        modelBuilder.Entity<Counter>(entity =>
        {
            entity.HasKey(e => new { e.Key, e.Id }).HasName("PK_HangFire_Counter");

            entity.ToTable("Counter", "HangFire");

            entity.Property(e => e.Key).HasMaxLength(100);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.ExpireAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<Hash>(entity =>
        {
            entity.HasKey(e => new { e.Key, e.Field }).HasName("PK_HangFire_Hash");

            entity.ToTable("Hash", "HangFire");

            entity.HasIndex(e => e.ExpireAt, "IX_HangFire_Hash_ExpireAt").HasFilter("([ExpireAt] IS NOT NULL)");

            entity.Property(e => e.Key).HasMaxLength(100);
            entity.Property(e => e.Field).HasMaxLength(100);
        });

        modelBuilder.Entity<Job>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_HangFire_Job");

            entity.ToTable("Job", "HangFire");

            entity.HasIndex(e => e.ExpireAt, "IX_HangFire_Job_ExpireAt").HasFilter("([ExpireAt] IS NOT NULL)");

            entity.HasIndex(e => e.StateName, "IX_HangFire_Job_StateName").HasFilter("([StateName] IS NOT NULL)");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.ExpireAt).HasColumnType("datetime");
            entity.Property(e => e.StateName).HasMaxLength(20);
        });

        modelBuilder.Entity<JobParameter>(entity =>
        {
            entity.HasKey(e => new { e.JobId, e.Name }).HasName("PK_HangFire_JobParameter");

            entity.ToTable("JobParameter", "HangFire");

            entity.Property(e => e.Name).HasMaxLength(40);

            entity.HasOne(d => d.Job).WithMany(p => p.JobParameters)
                .HasForeignKey(d => d.JobId)
                .HasConstraintName("FK_HangFire_JobParameter_Job");
        });

        modelBuilder.Entity<JobQueue>(entity =>
        {
            entity.HasKey(e => new { e.Queue, e.Id }).HasName("PK_HangFire_JobQueue");

            entity.ToTable("JobQueue", "HangFire");

            entity.Property(e => e.Queue).HasMaxLength(50);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.FetchedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<List>(entity =>
        {
            entity.HasKey(e => new { e.Key, e.Id }).HasName("PK_HangFire_List");

            entity.ToTable("List", "HangFire");

            entity.HasIndex(e => e.ExpireAt, "IX_HangFire_List_ExpireAt").HasFilter("([ExpireAt] IS NOT NULL)");

            entity.Property(e => e.Key).HasMaxLength(100);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.ExpireAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<NotificationLog>(entity =>
        {
            entity.HasIndex(e => e.CreatedAt, "IX_NotificationLogs_CreatedAt");

            entity.HasIndex(e => e.Status, "IX_NotificationLogs_Status");

            entity.HasIndex(e => e.Type, "IX_NotificationLogs_Type");

            entity.HasIndex(e => e.UserId, "IX_NotificationLogs_UserId");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ErrorMessage).HasMaxLength(1000);
            entity.Property(e => e.RecipientEmail).HasMaxLength(256);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasIndex(e => e.ConversationId, "IX_Orders_ConversationId").IsUnique();

            entity.HasIndex(e => e.Status, "IX_Orders_Status");

            entity.HasIndex(e => e.UserId, "IX_Orders_UserId");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ConversationId).HasMaxLength(100);
            entity.Property(e => e.IyzicoPaymentUrl).HasMaxLength(500);
            entity.Property(e => e.PlanName).HasMaxLength(200);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasIndex(e => e.ConversationId, "IX_Payments_ConversationId").IsUnique();

            entity.HasIndex(e => e.OrderId, "IX_Payments_OrderId");

            entity.HasIndex(e => e.UserId, "IX_Payments_UserId");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ConversationId).HasMaxLength(100);
            entity.Property(e => e.IyzicoPaymentId).HasMaxLength(100);
            entity.Property(e => e.IyzicoTransactionId).HasMaxLength(100);
        });

        modelBuilder.Entity<Plan>(entity =>
        {
            entity.HasIndex(e => e.Name, "IX_Plans_Name").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.LimitsCanApplyRoomRestrictions).HasColumnName("Limits_CanApplyRoomRestrictions");
            entity.Property(e => e.LimitsCanCustomizeRoomAppearance).HasColumnName("Limits_CanCustomizeRoomAppearance");
            entity.Property(e => e.LimitsCanToggleRoomVisibility).HasColumnName("Limits_CanToggleRoomVisibility");
            entity.Property(e => e.LimitsMaxDailyMessages).HasColumnName("Limits_MaxDailyMessages");
            entity.Property(e => e.LimitsMaxRoomParticipants).HasColumnName("Limits_MaxRoomParticipants");
            entity.Property(e => e.LimitsMaxRooms).HasColumnName("Limits_MaxRooms");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<Profile>(entity =>
        {
            entity.HasIndex(e => e.UserId, "IX_Profiles_UserId").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AddressCity)
                .HasMaxLength(100)
                .HasColumnName("Address_City");
            entity.Property(e => e.AddressCountry)
                .HasMaxLength(100)
                .HasColumnName("Address_Country");
            entity.Property(e => e.AddressPostalCode)
                .HasMaxLength(20)
                .HasColumnName("Address_PostalCode");
            entity.Property(e => e.AddressStreet)
                .HasMaxLength(200)
                .HasColumnName("Address_Street");

            entity.HasOne(d => d.User).WithOne(p => p.Profile).HasForeignKey<Profile>(d => d.UserId);
        });

        modelBuilder.Entity<Report>(entity =>
        {
            entity.HasIndex(e => e.CreatedAt, "IX_Reports_CreatedAt");

            entity.HasIndex(e => e.RequestedByUserId, "IX_Reports_RequestedByUserId");

            entity.HasIndex(e => e.Status, "IX_Reports_Status");

            entity.HasIndex(e => e.Type, "IX_Reports_Type");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ContentType).HasMaxLength(200);
            entity.Property(e => e.DownloadUrl).HasMaxLength(1000);
            entity.Property(e => e.ErrorMessage).HasMaxLength(1000);
            entity.Property(e => e.FileName).HasMaxLength(500);
            entity.Property(e => e.FilePath).HasMaxLength(1000);
            entity.Property(e => e.Title).HasMaxLength(500);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasIndex(e => e.Name, "IX_Roles_Name").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Room>(entity =>
        {
            entity.HasIndex(e => e.CreatedBy, "IX_Rooms_CreatedBy");

            entity.HasIndex(e => new { e.IsActive, e.CreatedAt }, "IX_Rooms_IsActive_CreatedAt");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(200);
        });

        modelBuilder.Entity<RoomMember>(entity =>
        {
            entity.HasIndex(e => new { e.RoomId, e.IsActive }, "IX_RoomMembers_RoomId_IsActive");

            entity.HasIndex(e => new { e.RoomId, e.UserId }, "IX_RoomMembers_RoomId_UserId").IsUnique();

            entity.HasIndex(e => e.UserId, "IX_RoomMembers_UserId");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.Room).WithMany(p => p.RoomMembers).HasForeignKey(d => d.RoomId);
        });

        modelBuilder.Entity<Schema>(entity =>
        {
            entity.HasKey(e => e.Version).HasName("PK_HangFire_Schema");

            entity.ToTable("Schema", "HangFire");

            entity.Property(e => e.Version).ValueGeneratedNever();
        });

        modelBuilder.Entity<Server>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_HangFire_Server");

            entity.ToTable("Server", "HangFire");

            entity.HasIndex(e => e.LastHeartbeat, "IX_HangFire_Server_LastHeartbeat");

            entity.Property(e => e.Id).HasMaxLength(200);
            entity.Property(e => e.LastHeartbeat).HasColumnType("datetime");
        });

        modelBuilder.Entity<Set>(entity =>
        {
            entity.HasKey(e => new { e.Key, e.Value }).HasName("PK_HangFire_Set");

            entity.ToTable("Set", "HangFire");

            entity.HasIndex(e => e.ExpireAt, "IX_HangFire_Set_ExpireAt").HasFilter("([ExpireAt] IS NOT NULL)");

            entity.HasIndex(e => new { e.Key, e.Score }, "IX_HangFire_Set_Score");

            entity.Property(e => e.Key).HasMaxLength(100);
            entity.Property(e => e.Value).HasMaxLength(256);
            entity.Property(e => e.ExpireAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<SocialMedium>(entity =>
        {
            entity.HasKey(e => new { e.ProfileId, e.Id });

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Platform).HasMaxLength(50);
            entity.Property(e => e.Url).HasMaxLength(500);

            entity.HasOne(d => d.Profile).WithMany(p => p.SocialMedia).HasForeignKey(d => d.ProfileId);
        });

        modelBuilder.Entity<State>(entity =>
        {
            entity.HasKey(e => new { e.JobId, e.Id }).HasName("PK_HangFire_State");

            entity.ToTable("State", "HangFire");

            entity.HasIndex(e => e.CreatedAt, "IX_HangFire_State_CreatedAt");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(20);
            entity.Property(e => e.Reason).HasMaxLength(100);

            entity.HasOne(d => d.Job).WithMany(p => p.States)
                .HasForeignKey(d => d.JobId)
                .HasConstraintName("FK_HangFire_State_Job");
        });

        modelBuilder.Entity<Subscription>(entity =>
        {
            entity.HasKey(e => new { e.PlanId, e.Id });

            entity.ToTable("Subscription");

            entity.HasIndex(e => e.UserId, "IX_Subscription_UserId");

            entity.HasIndex(e => new { e.UserId, e.IsActive }, "IX_Subscription_UserId_IsActive");

            entity.HasOne(d => d.Plan).WithMany(p => p.Subscriptions).HasForeignKey(d => d.PlanId);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Email, "IX_Users_Email").IsUnique();

            entity.HasIndex(e => e.RefreshTokenToken, "IX_Users_RefreshToken_Token")
                .IsUnique()
                .HasFilter("([RefreshToken_Token] IS NOT NULL)");

            entity.HasIndex(e => e.Username, "IX_Users_Username").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.RefreshTokenExpiresAt).HasColumnName("RefreshToken_ExpiresAt");
            entity.Property(e => e.RefreshTokenIsRevoked).HasColumnName("RefreshToken_IsRevoked");
            entity.Property(e => e.RefreshTokenRevokedAt).HasColumnName("RefreshToken_RevokedAt");
            entity.Property(e => e.RefreshTokenToken).HasColumnName("RefreshToken_Token");
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasIndex(e => e.RoleId, "IX_UserRoles_RoleId");

            entity.HasIndex(e => new { e.UserId, e.RoleId }, "IX_UserRoles_UserId_RoleId").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.Role).WithMany(p => p.UserRoles).HasForeignKey(d => d.RoleId);

            entity.HasOne(d => d.User).WithMany(p => p.UserRoles).HasForeignKey(d => d.UserId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
