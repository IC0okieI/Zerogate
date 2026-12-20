using Microsoft.EntityFrameworkCore;
using Zerogate.Data.Entities;

namespace Zerogate.Data.EntityFramework;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<UserPermission> UserPermissions => Set<UserPermission>();
    public DbSet<RoleEntityPermission> RoleEntityPermissions => Set<RoleEntityPermission>();
    public DbSet<UserEntityPermission> UserEntityPermissions => Set<UserEntityPermission>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(p => p.NameOnDisk)
                .IsRequired()
                .HasMaxLength(1024);

            entity.HasIndex(p => p.Name)
                .IsUnique();

            entity.HasMany(p => p.Assets)
                .WithOne(a => a.Project)
                .HasForeignKey(a => a.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Asset>(entity =>
        {
            entity.HasKey(a => a.Id);

            entity.Property(a => a.Name)
                .IsRequired()
                .HasMaxLength(512);

            entity.Property(a => a.Extension)
                .HasMaxLength(32);

            entity.Property(a => a.Status)
                .HasConversion<string>()
                .HasMaxLength(32);

            entity.Property(a => a.MimeType)
                .HasConversion<string>()
                .HasMaxLength(32);

            entity.HasIndex(a => a.ProjectId);
            entity.HasIndex(a => a.ParentId);

            entity.HasOne<Asset>()
                .WithMany()
                .HasForeignKey(a => a.ParentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);

            entity.Property(u => u.Username)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(u => u.PasswordHash)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(u => u.PasswordSalt)
                .IsRequired()
                .HasMaxLength(256);

            entity.HasIndex(u => u.Username)
                .IsUnique();
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(r => r.Id);

            entity.Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(r => r.Description)
                .HasMaxLength(500);

            entity.HasIndex(r => r.Name)
                .IsUnique();
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(ur => ur.Id);

            entity.HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ur => ur.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => ur.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(ur => new { ur.UserId, ur.RoleId })
                .IsUnique();
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(p => p.Description)
                .HasMaxLength(500);

            entity.HasIndex(p => p.Name)
                .IsUnique();
        });

        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.HasKey(rp => rp.Id);

            entity.HasOne(rp => rp.Role)
                .WithMany()
                .HasForeignKey(rp => rp.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(rp => rp.Permission)
                .WithMany()
                .HasForeignKey(rp => rp.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(rp => new { rp.RoleId, rp.PermissionId })
                .IsUnique();
        });

        modelBuilder.Entity<UserPermission>(entity =>
        {
            entity.HasKey(up => up.Id);

            entity.HasOne(up => up.User)
                .WithMany()
                .HasForeignKey(up => up.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(up => up.Permission)
                .WithMany()
                .HasForeignKey(up => up.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(up => new { up.UserId, up.PermissionId })
                .IsUnique();
        });

        modelBuilder.Entity<RoleEntityPermission>(entity =>
        {
            entity.HasKey(rep => rep.Id);

            entity.Property(rep => rep.EntityType)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasOne(rep => rep.Role)
                .WithMany()
                .HasForeignKey(rep => rep.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(rep => rep.Permission)
                .WithMany()
                .HasForeignKey(rep => rep.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(rep => new { rep.RoleId, rep.PermissionId, rep.EntityType, rep.EntityId })
                .IsUnique();
        });

        modelBuilder.Entity<UserEntityPermission>(entity =>
        {
            entity.HasKey(uep => uep.Id);

            entity.Property(uep => uep.EntityType)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasOne(uep => uep.User)
                .WithMany()
                .HasForeignKey(uep => uep.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(uep => uep.Permission)
                .WithMany()
                .HasForeignKey(uep => uep.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(uep => new { uep.UserId, uep.PermissionId, uep.EntityType, uep.EntityId })
                .IsUnique();
        });
    }

    public override int SaveChanges() => SaveChanges(true);

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        AddTimestamps();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        SaveChangesAsync(true, cancellationToken);

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        AddTimestamps();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void AddTimestamps()
    {
        var entities = ChangeTracker.Entries()
            .Where(x => x.Entity is EntityBase && (x.State == EntityState.Added || x.State == EntityState.Modified));

        foreach (var entity in entities)
        {
            var now = DateTime.UtcNow;

            if (entity.State == EntityState.Added)
            {
                ((EntityBase)entity.Entity).CreatedAt = now;
            }

            ((EntityBase)entity.Entity).UpdatedAt = now;
        }
    }
}