using Microsoft.EntityFrameworkCore;
using VeterinaryClinicManagementSystem.Common;
using VeterinaryClinicManagementSystem.Data;
using VeterinaryClinicManagementSystem.DTOs;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Services;

public interface ITreatmentService
{
    Task<IReadOnlyList<TreatmentDto>> GetAllAsync(CancellationToken ct = default);
    Task<TreatmentDto> GetByIdAsync(long id, CancellationToken ct = default);
    Task<TreatmentDto> CreateAsync(TreatmentRequest request, CancellationToken ct = default);
    Task<TreatmentDto> UpdateAsync(long id, TreatmentRequest request, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}

public class TreatmentService : ITreatmentService
{
    private readonly ApplicationDbContext _db;

    public TreatmentService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<TreatmentDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.Treatments
            .AsNoTracking()
            .OrderByDescending(t => t.TreatmentDate)
            .Select(t => new TreatmentDto(
                t.TreatmentId,
                t.AppointmentId,
                t.Diagnosis,
                t.TreatmentDetails,
                t.TreatmentDate,
                t.FollowUpDate,
                t.Notes,
                t.CreatedAt,
                t.UpdatedAt))
            .ToListAsync(ct);
    }

    public async Task<TreatmentDto> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.Treatments
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.TreatmentId == id, ct)
            ?? throw new NotFoundException("Treatment not found.");

        return Map(entity);
    }

    public async Task<TreatmentDto> CreateAsync(TreatmentRequest request, CancellationToken ct = default)
    {
        var entity = new Treatment
        {
            AppointmentId = request.AppointmentId,
            Diagnosis = Guard.Required(request.Diagnosis, nameof(request.Diagnosis)),
            TreatmentDetails = Guard.Required(request.TreatmentDetails, nameof(request.TreatmentDetails)),
            TreatmentDate = request.TreatmentDate ?? DateTimeOffset.UtcNow,
            FollowUpDate = request.FollowUpDate,
            Notes = Guard.Optional(request.Notes)
        };

        _db.Treatments.Add(entity);
        await _db.SaveChangesAsync(ct);

        return Map(entity);
    }

    public async Task<TreatmentDto> UpdateAsync(long id, TreatmentRequest request, CancellationToken ct = default)
    {
        var entity = await _db.Treatments.FirstOrDefaultAsync(t => t.TreatmentId == id, ct)
            ?? throw new NotFoundException("Treatment not found.");

        entity.AppointmentId = request.AppointmentId;
        entity.Diagnosis = Guard.Required(request.Diagnosis, nameof(request.Diagnosis));
        entity.TreatmentDetails = Guard.Required(request.TreatmentDetails, nameof(request.TreatmentDetails));

        if (request.TreatmentDate.HasValue)
        {
            entity.TreatmentDate = request.TreatmentDate.Value;
        }

        entity.FollowUpDate = request.FollowUpDate;
        entity.Notes = Guard.Optional(request.Notes);

        await _db.SaveChangesAsync(ct);
        return Map(entity);
    }

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.Treatments.FirstOrDefaultAsync(t => t.TreatmentId == id, ct)
            ?? throw new NotFoundException("Treatment not found.");

        _db.Treatments.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    private static TreatmentDto Map(Treatment t)
        => new(
            t.TreatmentId,
            t.AppointmentId,
            t.Diagnosis,
            t.TreatmentDetails,
            t.TreatmentDate,
            t.FollowUpDate,
            t.Notes,
            t.CreatedAt,
            t.UpdatedAt);
}
