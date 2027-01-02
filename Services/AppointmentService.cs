using Microsoft.EntityFrameworkCore;
using VeterinaryClinicManagementSystem.Common;
using VeterinaryClinicManagementSystem.Data;
using VeterinaryClinicManagementSystem.DTOs;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Services;

public interface IAppointmentService
{
    Task<IReadOnlyList<AppointmentDto>> GetAllAsync(CancellationToken ct = default);
    Task<AppointmentDto> GetByIdAsync(long id, CancellationToken ct = default);
    Task<AppointmentDto> CreateAsync(AppointmentRequest request, CancellationToken ct = default);
    Task<AppointmentDto> UpdateAsync(long id, AppointmentRequest request, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}

public class AppointmentService : IAppointmentService
{
    private readonly ApplicationDbContext _db;

    public AppointmentService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<AppointmentDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.Appointments
            .AsNoTracking()
            .OrderByDescending(a => a.AppointmentDate)
            .Select(a => new AppointmentDto(
                a.AppointmentId,
                a.PetId,
                a.VeterinarianId,
                a.AppointmentDate,
                a.AppointmentEnd,
                a.Reason,
                a.Status,
                a.Notes,
                a.CreatedAt,
                a.UpdatedAt))
            .ToListAsync(ct);
    }

    public async Task<AppointmentDto> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.Appointments
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.AppointmentId == id, ct)
            ?? throw new NotFoundException("Appointment not found.");

        return Map(entity);
    }

    public async Task<AppointmentDto> CreateAsync(AppointmentRequest request, CancellationToken ct = default)
    {
        var entity = new Appointment();
        Apply(entity, request);

        _db.Appointments.Add(entity);
        await _db.SaveChangesAsync(ct);

        return Map(entity);
    }

    public async Task<AppointmentDto> UpdateAsync(long id, AppointmentRequest request, CancellationToken ct = default)
    {
        var entity = await _db.Appointments.FirstOrDefaultAsync(a => a.AppointmentId == id, ct)
            ?? throw new NotFoundException("Appointment not found.");

        Apply(entity, request);

        await _db.SaveChangesAsync(ct);
        return Map(entity);
    }

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.Appointments.FirstOrDefaultAsync(a => a.AppointmentId == id, ct)
            ?? throw new NotFoundException("Appointment not found.");

        _db.Appointments.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    private static void Apply(Appointment entity, AppointmentRequest request)
    {
        Guard.That(
            request.AppointmentEnd > request.AppointmentDate,
            "appointmentEnd must be greater than appointmentDate.");

        entity.PetId = request.PetId;
        entity.VeterinarianId = request.VeterinarianId;
        entity.AppointmentDate = request.AppointmentDate;
        entity.AppointmentEnd = request.AppointmentEnd;
        entity.Reason = Guard.Optional(request.Reason);
        entity.Status = string.IsNullOrWhiteSpace(request.Status)
            ? "Scheduled"
            : request.Status.Trim();
        entity.Notes = Guard.Optional(request.Notes);
    }

    private static AppointmentDto Map(Appointment a)
        => new(
            a.AppointmentId,
            a.PetId,
            a.VeterinarianId,
            a.AppointmentDate,
            a.AppointmentEnd,
            a.Reason,
            a.Status,
            a.Notes,
            a.CreatedAt,
            a.UpdatedAt);
}
