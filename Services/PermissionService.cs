using Microsoft.EntityFrameworkCore;
using VeterinaryClinicManagementSystem.Common;
using VeterinaryClinicManagementSystem.Data;
using VeterinaryClinicManagementSystem.DTOs;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Services;

public interface IPermissionService
{
    Task<IReadOnlyList<PermissionDto>> GetAllAsync(CancellationToken ct = default);
    Task<PermissionDto> GetByIdAsync(long id, CancellationToken ct = default);
    Task<PermissionDto> CreateAsync(PermissionRequest request, CancellationToken ct = default);
    Task<PermissionDto> UpdateAsync(long id, PermissionRequest request, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}

public class PermissionService : IPermissionService
{
    private readonly ApplicationDbContext _db;

    public PermissionService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<PermissionDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.Permissions
            .AsNoTracking()
            .OrderBy(p => p.PermissionId)
            .Select(p => new PermissionDto(
                p.PermissionId,
                p.PermissionName,
                p.Module,
                p.Action,
                p.Description))
            .ToListAsync(ct);
    }

    public async Task<PermissionDto> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.Permissions
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PermissionId == id, ct)
            ?? throw new NotFoundException("Permission not found.");

        return Map(entity);
    }

    public async Task<PermissionDto> CreateAsync(PermissionRequest request, CancellationToken ct = default)
    {
        var entity = new Permission
        {
            PermissionName = Guard.Required(request.PermissionName, nameof(request.PermissionName)),
            Module = Guard.Required(request.Module, nameof(request.Module)),
            Action = Guard.Required(request.Action, nameof(request.Action)),
            Description = Guard.Optional(request.Description)
        };

        _db.Permissions.Add(entity);
        await _db.SaveChangesAsync(ct);

        return Map(entity);
    }

    public async Task<PermissionDto> UpdateAsync(long id, PermissionRequest request, CancellationToken ct = default)
    {
        var entity = await _db.Permissions.FirstOrDefaultAsync(p => p.PermissionId == id, ct)
            ?? throw new NotFoundException("Permission not found.");

        entity.PermissionName = Guard.Required(request.PermissionName, nameof(request.PermissionName));
        entity.Module = Guard.Required(request.Module, nameof(request.Module));
        entity.Action = Guard.Required(request.Action, nameof(request.Action));
        entity.Description = Guard.Optional(request.Description);

        await _db.SaveChangesAsync(ct);
        return Map(entity);
    }

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.Permissions.FirstOrDefaultAsync(p => p.PermissionId == id, ct)
            ?? throw new NotFoundException("Permission not found.");

        _db.Permissions.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    private static PermissionDto Map(Permission p)
        => new(p.PermissionId, p.PermissionName, p.Module, p.Action, p.Description);
}
