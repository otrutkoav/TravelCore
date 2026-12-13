using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace TourCore.Identity.Infrastructure.Persistence;

public sealed class IdentityUser : Microsoft.AspNetCore.Identity.IdentityUser
{
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? LastLoginAtUtc { get; set; }
}

public sealed class IdentitySecurityEvent
{
    public long Id { get; set; }
    public DateTime OccurredAtUtc { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string? SubjectId { get; set; }
    public string? ActorId { get; set; }
    public string? ClientId { get; set; }
    public string? IpAddress { get; set; }
    public string? TraceId { get; set; }
    public bool Succeeded { get; set; }
}

public sealed class IdentityDbContext(DbContextOptions<IdentityDbContext> options)
    : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<IdentitySecurityEvent> SecurityEvents => Set<IdentitySecurityEvent>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.UseOpenIddict();

        builder.Entity<IdentityUser>(entity =>
        {
            entity.Property(user => user.CreatedAtUtc).IsRequired();
            entity.HasIndex(user => user.NormalizedUserName).IsUnique();
        });
        builder.Entity<IdentitySecurityEvent>(entity =>
        {
            entity.ToTable("IdentitySecurityEvents");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.EventType).HasMaxLength(64).IsRequired();
            entity.Property(item => item.SubjectId).HasMaxLength(450);
            entity.Property(item => item.ActorId).HasMaxLength(450);
            entity.Property(item => item.ClientId).HasMaxLength(100);
            entity.Property(item => item.IpAddress).HasMaxLength(64);
            entity.Property(item => item.TraceId).HasMaxLength(64);
            entity.HasIndex(item => item.OccurredAtUtc);
            entity.HasIndex(item => new { item.SubjectId, item.OccurredAtUtc });
        });
    }
}
