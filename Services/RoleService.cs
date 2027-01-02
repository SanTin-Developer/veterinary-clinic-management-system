using Microsoft.EntityFrameworkCore;
using VeterinaryClinicManagementSystem.Common;
using VeterinaryClinicManagementSystem.Data;
using VeterinaryClinicManagementSystem.DTOs;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Services;

public interface IRoleService
{
    Task<IReadOnlyList<RoleDto>> GetAllAsync(CancellationToken ct = default);
    Task<RoleDto> GetByIdAsync(long id, CancellationToken ct = default);
    Task<RoleDto> CreateAsync(RoleRequest request, CancellationToken ct = default);
    Task<RoleDto> UpdateAsync(long id, RoleRequest request, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}

public class RoleService : IRoleService
{
    private readonly ApplicationDbContext _db;

    public RoleService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<RoleDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.Roles
            .AsNoTracking()
            .OrderBy(r => r.RoleId)
            .Select(r => new RoleDto(
                r.RoleId,
                r.RoleName,
                r.Description,
                r.CreatedAt))
            .ToListAsync(ct);
    }

    public async Task<RoleDto> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.RoleId == id, ct)
            ?? throw new NotFoundException("Role not found.");

        return Map(entity);
    }

    public async Task<RoleDto> CreateAsync(RoleRequest request, CancellationToken ct = default)
    {
        var entity = new Role
        {
            RoleName = Guard.Required(request.RoleName, nameof(request.RoleName)),
            Description = Guard.Optional(request.Description),
            CreatedAt = DateTimeOffset.UtcNow
        };

        _db.Roles.Add(entity);
        await _db.SaveChangesAsync(ct);

        return Map(entity);
    }

    public async Task<RoleDto> UpdateAsync(long id, RoleRequest request, CancellationToken ct = default)
    {
        var entity = await _db.Roles.FirstOrDefaultAsync(r => r.RoleId == id, ct)
            ?? throw new NotFoundException("Role not found.");

        entity.RoleName = Guard.Required(request.RoleName, nameof(request.RoleName));
        entity.Description = Guard.Optional(request.Description);

        await _db.SaveChangesAsync(ct);
        return Map(entity);
    }

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.Roles.FirstOrDefaultAsync(r => r.RoleId == id, ct)
            ?? throw new NotFoundException("Role not found.");

        _db.Roles.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    private static RoleDto Map(Role r)
        => new(r.RoleId, r.RoleName, r.Description, r.CreatedAt);
}
