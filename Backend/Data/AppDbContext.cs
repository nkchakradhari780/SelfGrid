using Backend.BuildingBlocks.Outbox;
using Backend.Modules.Identity.Domain;
using Backend.Modules.Profiles.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<UserSession> UserSessions => Set<UserSession>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<UserPreference> UserPreferences => Set<UserPreference>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("users", "identity");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.NormalizedEmail).IsUnique();
            e.Property(x => x.Email).HasMaxLength(320).IsRequired();
            e.Property(x => x.NormalizedEmail).HasMaxLength(320).IsRequired();
            e.Property(x => x.PasswordHash).IsRequired();
            e.Property(x => x.Version).IsConcurrencyToken();
        });

        modelBuilder.Entity<UserSession>(e =>
        {
            e.ToTable("user_sessions", "identity");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.UserId, x.IsRevoked });
            e.Property(x => x.DeviceName).HasMaxLength(120).IsRequired();
        });

        modelBuilder.Entity<RefreshToken>(e =>
        {
            e.ToTable("refresh_tokens", "identity");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.TokenHash).IsUnique();
            e.HasIndex(x => x.FamilyId);
            e.Property(x => x.TokenHash).HasMaxLength(128).IsRequired();
        });

        modelBuilder.Entity<UserProfile>(e =>
        {
            e.ToTable("user_profiles", "profiles");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.UserId).IsUnique();
            e.Property(x => x.DisplayName).HasMaxLength(120).IsRequired();
            e.Property(x => x.TimezoneId).HasMaxLength(64).IsRequired();
            e.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
            e.Property(x => x.Version).IsConcurrencyToken();
        });

        modelBuilder.Entity<UserPreference>(e =>
        {
            e.ToTable("user_preferences", "profiles");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.UserId, x.Key }).IsUnique();
            e.Property(x => x.Key).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<OutboxMessage>(e =>
        {
            e.ToTable("outbox_messages", "shared");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.ProcessedAtUtc, x.OccurredAtUtc });
            e.Property(x => x.EventType).HasMaxLength(160).IsRequired();
        });
    }
}
