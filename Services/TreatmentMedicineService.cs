using Microsoft.EntityFrameworkCore;
using VeterinaryClinicManagementSystem.Common;
using VeterinaryClinicManagementSystem.Data;
using VeterinaryClinicManagementSystem.DTOs;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Services;

public interface ITreatmentMedicineService
{
    Task<IReadOnlyList<TreatmentMedicineDto>> GetAllAsync(CancellationToken ct = default);
    Task<TreatmentMedicineDto> GetByIdAsync(long id, CancellationToken ct = default);
    Task<TreatmentMedicineDto> CreateAsync(TreatmentMedicineRequest request, CancellationToken ct = default);
    Task<TreatmentMedicineDto> UpdateAsync(long id, TreatmentMedicineRequest request, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}

public class TreatmentMedicineService : ITreatmentMedicineService
{
    private readonly ApplicationDbContext _db;

    public TreatmentMedicineService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<TreatmentMedicineDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.TreatmentMedicines
            .AsNoTracking()
            .OrderBy(tm => tm.TreatmentMedicineId)
            .Select(tm => new TreatmentMedicineDto(
                tm.TreatmentMedicineId,
                tm.TreatmentId,
                tm.MedicineId,
                tm.Dosage,
                tm.Frequency,
                tm.DurationDays,
                tm.Quantity,
                tm.Instructions))
            .ToListAsync(ct);
    }

    public async Task<TreatmentMedicineDto> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.TreatmentMedicines
            .AsNoTracking()
            .FirstOrDefaultAsync(tm => tm.TreatmentMedicineId == id, ct)
            ?? throw new NotFoundException("Treatment medicine not found.");

        return Map(entity);
    }

    public async Task<TreatmentMedicineDto> CreateAsync(TreatmentMedicineRequest request, CancellationToken ct = default)
    {
        var entity = new TreatmentMedicine();
        Apply(entity, request);

        _db.TreatmentMedicines.Add(entity);
        await _db.SaveChangesAsync(ct);

        return Map(entity);
    }

    public async Task<TreatmentMedicineDto> UpdateAsync(long id, TreatmentMedicineRequest request, CancellationToken ct = default)
    {
        var entity = await _db.TreatmentMedicines
            .FirstOrDefaultAsync(tm => tm.TreatmentMedicineId == id, ct)
            ?? throw new NotFoundException("Treatment medicine not found.");

        Apply(entity, request);

        await _db.SaveChangesAsync(ct);
        return Map(entity);
    }

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.TreatmentMedicines
            .FirstOrDefaultAsync(tm => tm.TreatmentMedicineId == id, ct)
            ?? throw new NotFoundException("Treatment medicine not found.");

        _db.TreatmentMedicines.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    private static void Apply(TreatmentMedicine entity, TreatmentMedicineRequest request)
    {
        entity.TreatmentId = request.TreatmentId;
        entity.MedicineId = request.MedicineId;
        entity.Dosage = Guard.Required(request.Dosage, nameof(request.Dosage));
        entity.Frequency = Guard.Required(request.Frequency, nameof(request.Frequency));
        entity.DurationDays = request.DurationDays;
        entity.Quantity = request.Quantity;
        entity.Instructions = Guard.Optional(request.Instructions);
    }

    private static TreatmentMedicineDto Map(TreatmentMedicine tm)
        => new(
            tm.TreatmentMedicineId,
            tm.TreatmentId,
            tm.MedicineId,
            tm.Dosage,
            tm.Frequency,
            tm.DurationDays,
            tm.Quantity,
            tm.Instructions);
}
