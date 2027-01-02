using Microsoft.EntityFrameworkCore;
using VeterinaryClinicManagementSystem.Common;
using VeterinaryClinicManagementSystem.Data;
using VeterinaryClinicManagementSystem.DTOs;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Services;

public interface IRolePermissionService
{
    Task<IReadOnlyList<RolePermissionDto>> GetAllAsync(CancellationToken ct = default);
    Task<RolePermissionDto> GetByIdAsync(long id, CancellationToken ct = default);
    Task<RolePermissionDto> CreateAsync(RolePermissionRequest request, CancellationToken ct = default);
    Task<RolePermissionDto> UpdateAsync(long id, RolePermissionRequest request, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}

public class RolePermissionService : IRolePermissionService
{
    private readonly ApplicationDbContext _db;

    public RolePermissionService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<RolePermissionDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.RolePermissions
            .AsNoTracking()
            .OrderBy(rp => rp.RolePermissionId)
            .Select(rp => new RolePermissionDto(
                rp.RolePermissionId,
                rp.RoleId,
                rp.PermissionId))
            .ToListAsync(ct);
    }

    public async Task<RolePermissionDto> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.RolePermissions
            .AsNoTracking()
            .FirstOrDefaultAsync(rp => rp.RolePermissionId == id, ct)
            ?? throw new NotFoundException("Role permission not found.");

        return Map(entity);
    }

    public async Task<RolePermissionDto> CreateAsync(RolePermissionRequest request, CancellationToken ct = default)
    {
        var entity = new RolePermission
        {
            RoleId = request.RoleId,
            PermissionId = request.PermissionId
        };

        _db.RolePermissions.Add(entity);
        await _db.SaveChangesAsync(ct);

        return Map(entity);
    }

    public async Task<RolePermissionDto> UpdateAsync(long id, RolePermissionRequest request, CancellationToken ct = default)
    {
        var entity = await _db.RolePermissions.FirstOrDefaultAsync(rp => rp.RolePermissionId == id, ct)
            ?? throw new NotFoundException("Role permission not found.");

        entity.RoleId = request.RoleId;
        entity.PermissionId = request.PermissionId;

        await _db.SaveChangesAsync(ct);
        return Map(entity);
    }

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.RolePermissions.FirstOrDefaultAsync(rp => rp.RolePermissionId == id, ct)
            ?? throw new NotFoundException("Role permission not found.");

        _db.RolePermissions.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    private static RolePermissionDto Map(RolePermission rp)
        => new(rp.RolePermissionId, rp.RoleId, rp.PermissionId);
}
