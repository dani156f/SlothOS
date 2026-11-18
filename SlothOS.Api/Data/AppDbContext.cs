using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SlothOS.Api.Features.Auth;
using SlothOS.Api.Features.Notes;
using SlothOS.Api.Features.Tasks;

namespace SlothOS.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<InviteKey> InviteKeys => Set<InviteKey>();
    public DbSet<Note> Notes => Set<Note>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    // SQLite doesn't store DateTimeKind, so every DateTime read from the database is marked as UTC
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<DateTime?>().HaveConversion<UtcDateTimeConverter>();
    }

    private class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
        value => value.ToUniversalTime(),
        value => DateTime.SpecifyKind(value, DateTimeKind.Utc));

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<AppUser>(user =>
        {
            user.Property(u => u.DisplayName).HasMaxLength(100);
        });

        builder.Entity<IdentityRole>().HasData(new IdentityRole
        {
            Id = AppRoles.AdminId,
            Name = AppRoles.Admin,
            NormalizedName = AppRoles.Admin.ToUpperInvariant(),
            ConcurrencyStamp = AppRoles.AdminId,
        });

        builder.Entity<InviteKey>(invite =>
        {
            invite.HasIndex(i => i.KeyHash).IsUnique();
            invite.Property(i => i.Note).HasMaxLength(200);
            invite.HasOne<AppUser>().WithMany().HasForeignKey(i => i.CreatedByUserId).OnDelete(DeleteBehavior.SetNull);
            invite.HasOne<AppUser>().WithMany().HasForeignKey(i => i.UsedByUserId).OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<Note>(note =>
        {
            note.Property(n => n.Title).HasMaxLength(120);
            note.Property(n => n.Body).HasMaxLength(4000);
            note.Property(n => n.Tone).HasMaxLength(10);
            note.HasIndex(n => new { n.UserId, n.UpdatedAt });
            note.HasOne<AppUser>().WithMany().HasForeignKey(n => n.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<TaskItem>(task =>
        {
            task.ToTable("Tasks");
            task.Property(t => t.Title).HasMaxLength(180);
            task.Property(t => t.Priority).HasMaxLength(10);
            task.HasIndex(t => new { t.UserId, t.Completed, t.CreatedAt });
            task.HasOne<AppUser>().WithMany().HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
