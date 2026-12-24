using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Zerogate.Data.Entities;
using Zerogate.Data.EntityFramework;
using Zerogate.Data.Perms;
using Zerogate.Core.Services;
using Zerogate.Data.DTOs;

namespace Zerogate.API;

public class DatabaseSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DatabaseSeeder> _logger;


    public DatabaseSeeder(
        ApplicationDbContext context,
        ILogger<DatabaseSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }


    public async Task SeedAsync()
    {
        _logger.LogInformation("Starting database seeding...");

        try
        {
            await SeedPermissionsAsync();
            await SeedRolesAsync();
            await SeedRolePermissionsAdminAsync();
            await SeedRolePermissionsScgMemberAsync();
            await SeedAdminUserAsync();
            await SeedScgUserAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }

        await _context.SaveChangesAsync();

        _logger.LogInformation("Database seeding completed.");
    }


    private async Task SeedPermissionsAsync()
    {
        var permissions = Permissions.AllPermissions().Select(p => new Permission(p));

        // add missing permissions to the database
        foreach (var permission in permissions)
        {
            var existingPermission = await _context.Permissions.FirstOrDefaultAsync(p => p.Name == permission.Name);
            if (existingPermission == null)
            {
                await _context.Permissions.AddAsync(permission);
            }
        }
        await _context.SaveChangesAsync();

        _logger.LogInformation("Permissions seeded successfully.");
    }


    private async Task SeedRolesAsync()
    {
        var roles = new List<Role>
        {
            new Role
            {
                Id = Guid.NewGuid(),
                Name = RoleNames.Admin,
                Description = "Administrator role with full access to the system."
            },
            new Role
            {
                Id = Guid.NewGuid(),
                Name = RoleNames.User,
                Description = "Standard user role with limited access."
            },
            new Role
            {
                Id = Guid.NewGuid(),
                Name = RoleNames.ScgMember,
                Description = "SCG member role with full access to all stolen cow games projects."
            }
        };

        // add missing roles to the database
        foreach (var role in roles)
        {
            var existingRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == role.Name);
            if (existingRole == null)
            {
                await _context.Roles.AddAsync(role);

                _logger.LogInformation("Role '{RoleName}' seeded successfully with ID: {RoleId}", role.Name, role.Id);
            }
        }
        await _context.SaveChangesAsync();

        _logger.LogInformation("Roles seeded successfully.");
    }


    private async Task SeedRolePermissionsAdminAsync()
    {
        // Seed admin permissions
        var adminRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == RoleNames.Admin);
        if (adminRole == null)
        {
            _logger.LogError("Admin role not found. Cannot seed role permissions.");
            return;
        }

        var allPermissions = await _context.Permissions.ToListAsync();
        foreach (var permission in allPermissions)
        {
            var existingAdminRolePermission = await _context.RolePermissions
                .FirstOrDefaultAsync(rp => rp.RoleId == adminRole.Id && rp.PermissionId == permission.Id);

            if (existingAdminRolePermission == null)
            {
                var rolePermission = new RolePermission
                {
                    RoleId = adminRole.Id,
                    PermissionId = permission.Id
                };
                await _context.RolePermissions.AddAsync(rolePermission);
            }
        }

        await _context.SaveChangesAsync();

        _logger.LogInformation("Role permissions seeded successfully.");
    }

    private async Task SeedRolePermissionsScgMemberAsync()
    {
        // Seed SCG member permissions
        var scgRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == RoleNames.ScgMember);
        if (scgRole == null)
        {
            _logger.LogError("SCG member role not found. Cannot seed role permissions.");
            return;
        }

        // scg members have permission to create scg role scoped projects
        var roleScopedProjectPermission = new List<PermissionType>();
        roleScopedProjectPermission.Add(
            Permissions.Project.CreateProjects);

        foreach (var permissionType in roleScopedProjectPermission)
        {
            Guid roleId = scgRole.Id;
            string permissionName = permissionType.Name;
            Guid entityId = scgRole.Id;
            string entityType = EntityTypeNames.Role;

            var permission = await _context.Permissions.FirstOrDefaultAsync(p => p.Name == permissionName);
            if (permission == null)
            {
                _logger.LogError("Permission '{PermissionName}' not found. Cannot seed role permissions.", permissionName);
                continue;
            }

            var existing = await _context.RoleEntityPermissions
                .FirstOrDefaultAsync(rep =>
                    rep.RoleId == roleId &&
                    rep.PermissionId == permission.Id &&
                    rep.EntityId == entityId &&
                    rep.EntityType == entityType);


            if (existing is null)
            {
                _context.RoleEntityPermissions.Add(new RoleEntityPermission
                {
                    RoleId = roleId,
                    PermissionId = permission.Id,
                    EntityId = entityId,
                    EntityType = entityType
                });
                await _context.SaveChangesAsync();
                _logger.LogInformation(
                    "Granted permission '{PermissionName}' on {EntityType} {EntityId} to role {RoleId}.",
                    permissionName, entityType, entityId, roleId);
            }
        }

        await _context.SaveChangesAsync();

        _logger.LogInformation("SCG member role permissions seeded successfully.");
    }


    private async Task SeedAdminUserAsync()
    {
        var adminUsername = Environment.GetEnvironmentVariable("ADMIN_USERNAME") ?? string.Empty;
        var adminPassword = Environment.GetEnvironmentVariable("ADMIN_PASSWORD") ?? string.Empty;
        if (string.IsNullOrEmpty(adminUsername) || string.IsNullOrEmpty(adminPassword))
        {
            _logger.LogWarning("ADMIN_USERNAME or ADMIN_PASSWORD environment variable is not set. Skipping admin user seeding.");
            return;
        }

        var existingAdminUser = await _context.Users.FirstOrDefaultAsync(u => u.Username == adminUsername);
        if (existingAdminUser == null)
        {
            var adminRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == RoleNames.Admin);
            if (adminRole == null)
            {
                _logger.LogError("Admin role not found. Cannot seed admin user.");
                return;
            }

            JwtHelper.CreatePasswordHash(adminPassword, out byte[] passwordHash, out byte[] passwordSalt);
            var adminUser = new User
            {
                Id = Guid.NewGuid(),
                Username = adminUsername,
                PasswordHash = Convert.ToBase64String(passwordHash),
                PasswordSalt = Convert.ToBase64String(passwordSalt),
            };
            await _context.Users.AddAsync(adminUser);

            var adminUserRole = new UserRole
            {
                Id = Guid.NewGuid(),
                UserId = adminUser.Id,
                RoleId = adminRole.Id,
                AssignedAt = DateTime.UtcNow
            };
            await _context.UserRoles.AddAsync(adminUserRole);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Admin user seeded successfully with username: {Username} and ID: {UserId}", adminUsername, adminUser.Id);
        }
        else
        {
            _logger.LogInformation("Admin user already exists with username: {Username}", adminUsername);
        }
    }


    private async Task SeedScgUserAsync()
    {
        var scgUsername = Environment.GetEnvironmentVariable("SCG_MEMBER_USERNAME") ?? string.Empty;
        var scgPassword = Environment.GetEnvironmentVariable("SCG_MEMBER_PASSWORD") ?? string.Empty;
        if (string.IsNullOrEmpty(scgUsername) || string.IsNullOrEmpty(scgPassword))
        {
            _logger.LogWarning("SCG_MEMBER_USERNAME or SCG_MEMBER_PASSWORD environment variable is not set. Skipping SCG user seeding.");
            return;
        }

        var existingScgUser = _context.Users.FirstOrDefault(u => u.Username == scgUsername);
        if (existingScgUser == null)
        {
            var scgRole = _context.Roles.FirstOrDefault(r => r.Name == RoleNames.ScgMember);
            if (scgRole == null)
            {
                _logger.LogError("SCG member role not found. Cannot seed SCG user.");
                return;
            }

            JwtHelper.CreatePasswordHash(scgPassword, out byte[] passwordHash, out byte[] passwordSalt);
            var scgUser = new User
            {
                Id = Guid.NewGuid(),
                Username = scgUsername,
                PasswordHash = Convert.ToBase64String(passwordHash),
                PasswordSalt = Convert.ToBase64String(passwordSalt),
            };
            _context.Users.Add(scgUser);

            var scgUserRole = new UserRole
            {
                Id = Guid.NewGuid(),
                UserId = scgUser.Id,
                RoleId = scgRole.Id,
                AssignedAt = DateTime.UtcNow
            };
            _context.UserRoles.Add(scgUserRole);
            _context.SaveChanges();

            _logger.LogInformation("SCG user seeded successfully with username: {Username} and ID: {UserId}", scgUsername, scgUser.Id);
        }
        else
        {
            _logger.LogInformation("SCG user already exists with username: {Username}", scgUsername);
        }
    }
}