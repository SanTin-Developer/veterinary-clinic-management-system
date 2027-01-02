using Microsoft.EntityFrameworkCore;
using VeterinaryClinicManagementSystem.Common;
using VeterinaryClinicManagementSystem.Data;
using VeterinaryClinicManagementSystem.DTOs;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Services;

public interface IOwnerService
{
    Task<IReadOnlyList<OwnerDto>> GetAllAsync(CancellationToken ct = default);
    Task<OwnerDto> GetByIdAsync(long id, CancellationToken ct = default);
    Task<OwnerDto> CreateAsync(OwnerRequest request, CancellationToken ct = default);
    Task<OwnerDto> UpdateAsync(long id, OwnerRequest request, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}

public class OwnerService : IOwnerService
{
    private readonly ApplicationDbContext _db;

    public OwnerService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<OwnerDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.Owners
            .AsNoTracking()
            .OrderByDescending(o => o.OwnerId)
            .Select(o => new OwnerDto(
                o.OwnerId,
                o.FullName,
                o.Phone,
                o.Email,
                o.Address,
                o.CreatedAt,
                o.UpdatedAt))
            .ToListAsync(ct);
    }

    public async Task<OwnerDto> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.Owners
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.OwnerId == id, ct)
            ?? throw new NotFoundException("Owner not found.");

        return Map(entity);
    }

    public async Task<OwnerDto> CreateAsync(OwnerRequest request, CancellationToken ct = default)
    {
        var entity = new Owner();
        Apply(entity, request);

        _db.Owners.Add(entity);
        await _db.SaveChangesAsync(ct);

        return Map(entity);
    }

    public async Task<OwnerDto> UpdateAsync(long id, OwnerRequest request, CancellationToken ct = default)
    {
        var entity = await _db.Owners.FirstOrDefaultAsync(o => o.OwnerId == id, ct)
            ?? throw new NotFoundException("Owner not found.");

        Apply(entity, request);

        await _db.SaveChangesAsync(ct);
        return Map(entity);
    }

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.Owners.FirstOrDefaultAsync(o => o.OwnerId == id, ct)
            ?? throw new NotFoundException("Owner not found.");

        _db.Owners.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    private static void Apply(Owner entity, OwnerRequest request)
    {
        entity.FullName = Guard.Required(request.FullName, nameof(request.FullName));
        entity.Phone = Guard.Required(request.Phone, nameof(request.Phone));
        entity.Email = Guard.Optional(request.Email);
        entity.Address = Guard.Optional(request.Address);
    }

    private static OwnerDto Map(Owner o)
        => new(
            o.OwnerId,
            o.FullName,
            o.Phone,
            o.Email,
            o.Address,
            o.CreatedAt,
            o.UpdatedAt);
}
