using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Data;

public class DbSeeder
{
    public const string AdminUsername = "Administrator";
    public const string AdminEmail = "Administrator";
    public const string AdminPassword = "Admin@12345!";

    private static readonly string[] Modules =
    {
        "permissions",
        "role_permissions",
        "roles",
        "users",
        "employees",
        "owners",
        "pets",
        "appointments",
        "veterinarians",
        "medicines",
        "treatment_medicines",
        "treatments",
        "invoices",
        "invoice_items",
        "payments"
    };

    private static readonly string[] Actions =
    {
        "view", "create", "update", "delete"
    };

    private readonly ApplicationDbContext _db;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly ILogger<DbSeeder> _logger;

    public DbSeeder(
        ApplicationDbContext db,
        IPasswordHasher<User> passwordHasher,
        ILogger<DbSeeder> logger)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        if (!await _db.Database.CanConnectAsync(ct))
        {
            _logger.LogWarning("Database is not reachable; skipping seeding.");
            return;
        }

        var desiredPermissions = BuildDesiredPermissions().ToList();
        var existingPermissionNames = await _db.Permissions
            .Select(p => p.PermissionName)
            .ToListAsync(ct);
        var existingPermissionSet = existingPermissionNames.ToHashSet(StringComparer.Ordinal);

        foreach (var (module, action, name) in desiredPermissions)
        {
            if (existingPermissionSet.Contains(name))
            {
                continue;
            }

            _db.Permissions.Add(new Permission
            {
                PermissionName = name,
                Module = module,
                Action = action,
                Description = $"{action} {module}"
            });
        }

        await _db.SaveChangesAsync(ct);

        var allPermissions = await _db.Permissions.ToListAsync(ct);

        var adminRole = await _db.Roles
            .FirstOrDefaultAsync(r => r.RoleName == "Administrator", ct);

        if (adminRole is null)
        {
            adminRole = new Role
            {
                RoleName = "Administrator",
                Description = "System administrator role",
                CreatedAt = DateTimeOffset.UtcNow
            };
            _db.Roles.Add(adminRole);
            await _db.SaveChangesAsync(ct);
        }

        var assignedPermissionIds = await _db.RolePermissions
            .Where(rp => rp.RoleId == adminRole.RoleId)
            .Select(rp => rp.PermissionId)
            .ToListAsync(ct);
        var assignedSet = assignedPermissionIds.ToHashSet();

        foreach (var permission in allPermissions.Where(p => !assignedSet.Contains(p.PermissionId)))
        {
            _db.RolePermissions.Add(new RolePermission
            {
                RoleId = adminRole.RoleId,
                PermissionId = permission.PermissionId
            });
        }

        await _db.SaveChangesAsync(ct);

        var adminUser = await _db.Users
            .FirstOrDefaultAsync(
                u => u.Username == AdminUsername || u.Email == AdminEmail,
                ct);

        if (adminUser is not null && adminUser.Username != AdminUsername)
        {
            adminUser.Username = AdminUsername;
            await _db.SaveChangesAsync(ct);
        }

        if (adminUser is null)
        {
            const string adminEmployeeEmail = "admin@clinic.local";

            var adminEmployee = await _db.Employees
                .FirstOrDefaultAsync(e => e.Email == adminEmployeeEmail, ct);

            if (adminEmployee is null)
            {
                adminEmployee = new Employee
                {
                    FullName = "Administrator",
                    Phone = "0000000000",
                    Email = adminEmployeeEmail,
                    Position = "Administrator",
                    HireDate = DateOnly.FromDateTime(DateTime.UtcNow),
                    EmploymentStatus = "Active",
                    CreatedAt = DateTimeOffset.UtcNow
                };
                _db.Employees.Add(adminEmployee);
                await _db.SaveChangesAsync(ct);
            }

            adminUser = new User
            {
                RoleId = adminRole.RoleId,
                EmployeeId = adminEmployee.EmployeeId,
                Username = AdminUsername,
                Email = AdminEmail,
                IsActive = true,
                CreatedAt = DateTimeOffset.UtcNow
            };
            adminUser.PasswordHash = _passwordHasher.HashPassword(adminUser, AdminPassword);

            _db.Users.Add(adminUser);
            await _db.SaveChangesAsync(ct);

            _logger.LogInformation(
                "Seeded Administrator role, permissions, and admin user '{AdminEmail}'.",
                AdminEmail);
        }
    }

    private static IEnumerable<(string Module, string Action, string Name)> BuildDesiredPermissions()
    {
        foreach (var module in Modules)
        {
            foreach (var action in Actions)
            {
                yield return (module, action, $"{module}.{action}");
            }
        }

        yield return ("payments", "void", "payments.void");
    }
}
