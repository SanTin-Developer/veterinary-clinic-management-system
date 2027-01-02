using Microsoft.EntityFrameworkCore;
using VeterinaryClinicManagementSystem.Common;
using VeterinaryClinicManagementSystem.Data;
using VeterinaryClinicManagementSystem.DTOs;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Services;

public interface IVeterinarianService
{
    Task<IReadOnlyList<VeterinarianDto>> GetAllAsync(CancellationToken ct = default);
    Task<VeterinarianDto> GetByIdAsync(long id, CancellationToken ct = default);
    Task<VeterinarianDto> CreateAsync(VeterinarianRequest request, CancellationToken ct = default);
    Task<VeterinarianDto> UpdateAsync(long id, VeterinarianRequest request, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}

public class VeterinarianService : IVeterinarianService
{
    private readonly ApplicationDbContext _db;

    public VeterinarianService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<VeterinarianDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.Veterinarians
            .AsNoTracking()
            .OrderBy(v => v.VeterinarianId)
            .Select(v => new VeterinarianDto(
                v.VeterinarianId,
                v.EmployeeId,
                v.Specialization,
                v.LicenseNumber,
                v.LicenseDocUrl,
                v.DegreeDocUrl,
                v.CreatedAt,
                v.UpdatedAt))
            .ToListAsync(ct);
    }

    public async Task<VeterinarianDto> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.Veterinarians
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.VeterinarianId == id, ct)
            ?? throw new NotFoundException("Veterinarian not found.");

        return Map(entity);
    }

    public async Task<VeterinarianDto> CreateAsync(VeterinarianRequest request, CancellationToken ct = default)
    {
        var entity = new Veterinarian();
        Apply(entity, request);

        _db.Veterinarians.Add(entity);
        await _db.SaveChangesAsync(ct);

        return Map(entity);
    }

    public async Task<VeterinarianDto> UpdateAsync(long id, VeterinarianRequest request, CancellationToken ct = default)
    {
        var entity = await _db.Veterinarians.FirstOrDefaultAsync(v => v.VeterinarianId == id, ct)
            ?? throw new NotFoundException("Veterinarian not found.");

        Apply(entity, request);

        await _db.SaveChangesAsync(ct);
        return Map(entity);
    }

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.Veterinarians.FirstOrDefaultAsync(v => v.VeterinarianId == id, ct)
            ?? throw new NotFoundException("Veterinarian not found.");

        _db.Veterinarians.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    private static void Apply(Veterinarian entity, VeterinarianRequest request)
    {
        entity.EmployeeId = request.EmployeeId;
        entity.Specialization = Guard.Optional(request.Specialization);
        entity.LicenseNumber = Guard.Required(request.LicenseNumber, nameof(request.LicenseNumber));
        entity.LicenseDocUrl = Guard.Optional(request.LicenseDocUrl);
        entity.DegreeDocUrl = Guard.Optional(request.DegreeDocUrl);
    }

    private static VeterinarianDto Map(Veterinarian v)
        => new(
            v.VeterinarianId,
            v.EmployeeId,
            v.Specialization,
            v.LicenseNumber,
            v.LicenseDocUrl,
            v.DegreeDocUrl,
            v.CreatedAt,
            v.UpdatedAt);
}
