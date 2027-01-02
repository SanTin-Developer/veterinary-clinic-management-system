using Microsoft.EntityFrameworkCore;
using VeterinaryClinicManagementSystem.Common;
using VeterinaryClinicManagementSystem.Data;
using VeterinaryClinicManagementSystem.DTOs;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Services;

public interface IMedicineService
{
    Task<IReadOnlyList<MedicineDto>> GetAllAsync(CancellationToken ct = default);
    Task<MedicineDto> GetByIdAsync(long id, CancellationToken ct = default);
    Task<MedicineDto> CreateAsync(MedicineRequest request, CancellationToken ct = default);
    Task<MedicineDto> UpdateAsync(long id, MedicineRequest request, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}

public class MedicineService : IMedicineService
{
    private readonly ApplicationDbContext _db;

    public MedicineService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<MedicineDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.Medicines
            .AsNoTracking()
            .OrderBy(m => m.MedicineId)
            .Select(m => new MedicineDto(
                m.MedicineId,
                m.MedicineName,
                m.Description,
                m.Unit,
                m.UnitPrice,
                m.StockQuantity,
                m.ExpiryDate,
                m.IsActive,
                m.CreatedAt,
                m.UpdatedAt))
            .ToListAsync(ct);
    }

    public async Task<MedicineDto> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.Medicines
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.MedicineId == id, ct)
            ?? throw new NotFoundException("Medicine not found.");

        return Map(entity);
    }

    public async Task<MedicineDto> CreateAsync(MedicineRequest request, CancellationToken ct = default)
    {
        var entity = new Medicine();
        Apply(entity, request);

        _db.Medicines.Add(entity);
        await _db.SaveChangesAsync(ct);

        return Map(entity);
    }

    public async Task<MedicineDto> UpdateAsync(long id, MedicineRequest request, CancellationToken ct = default)
    {
        var entity = await _db.Medicines.FirstOrDefaultAsync(m => m.MedicineId == id, ct)
            ?? throw new NotFoundException("Medicine not found.");

        Apply(entity, request);

        await _db.SaveChangesAsync(ct);
        return Map(entity);
    }

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.Medicines.FirstOrDefaultAsync(m => m.MedicineId == id, ct)
            ?? throw new NotFoundException("Medicine not found.");

        _db.Medicines.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    private static void Apply(Medicine entity, MedicineRequest request)
    {
        entity.MedicineName = Guard.Required(request.MedicineName, nameof(request.MedicineName));
        entity.Description = Guard.Optional(request.Description);
        entity.Unit = Guard.Required(request.Unit, nameof(request.Unit));
        entity.UnitPrice = request.UnitPrice;
        entity.StockQuantity = request.StockQuantity;
        entity.ExpiryDate = request.ExpiryDate;
        entity.IsActive = request.IsActive;
    }

    private static MedicineDto Map(Medicine m)
        => new(
            m.MedicineId,
            m.MedicineName,
            m.Description,
            m.Unit,
            m.UnitPrice,
            m.StockQuantity,
            m.ExpiryDate,
            m.IsActive,
            m.CreatedAt,
            m.UpdatedAt);
}
