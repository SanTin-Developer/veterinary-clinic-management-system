using Microsoft.EntityFrameworkCore;
using VeterinaryClinicManagementSystem.Common;
using VeterinaryClinicManagementSystem.Data;
using VeterinaryClinicManagementSystem.DTOs;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Services;

public interface IEmployeeService
{
    Task<IReadOnlyList<EmployeeDto>> GetAllAsync(CancellationToken ct = default);
    Task<EmployeeDto> GetByIdAsync(long id, CancellationToken ct = default);
    Task<EmployeeDto> CreateAsync(EmployeeRequest request, CancellationToken ct = default);
    Task<EmployeeDto> UpdateAsync(long id, EmployeeRequest request, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}

public class EmployeeService : IEmployeeService
{
    private readonly ApplicationDbContext _db;

    public EmployeeService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<EmployeeDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.Employees
            .AsNoTracking()
            .OrderBy(e => e.EmployeeId)
            .Select(e => new EmployeeDto(
                e.EmployeeId,
                e.FullName,
                e.Phone,
                e.Email,
                e.Address,
                e.PhotoUrl,
                e.CvFileUrl,
                e.Position,
                e.HireDate,
                e.EmploymentStatus,
                e.CreatedAt,
                e.UpdatedAt))
            .ToListAsync(ct);
    }

    public async Task<EmployeeDto> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.EmployeeId == id, ct)
            ?? throw new NotFoundException("Employee not found.");

        return Map(entity);
    }

    public async Task<EmployeeDto> CreateAsync(EmployeeRequest request, CancellationToken ct = default)
    {
        var entity = new Employee();
        Apply(entity, request);

        _db.Employees.Add(entity);
        await _db.SaveChangesAsync(ct);

        return Map(entity);
    }

    public async Task<EmployeeDto> UpdateAsync(long id, EmployeeRequest request, CancellationToken ct = default)
    {
        var entity = await _db.Employees.FirstOrDefaultAsync(e => e.EmployeeId == id, ct)
            ?? throw new NotFoundException("Employee not found.");

        Apply(entity, request);

        await _db.SaveChangesAsync(ct);
        return Map(entity);
    }

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.Employees.FirstOrDefaultAsync(e => e.EmployeeId == id, ct)
            ?? throw new NotFoundException("Employee not found.");

        _db.Employees.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    private static void Apply(Employee entity, EmployeeRequest request)
    {
        entity.FullName = Guard.Required(request.FullName, nameof(request.FullName));
        entity.Phone = Guard.Required(request.Phone, nameof(request.Phone));
        entity.Email = Guard.Optional(request.Email);
        entity.Address = Guard.Optional(request.Address);
        entity.PhotoUrl = Guard.Optional(request.PhotoUrl);
        entity.CvFileUrl = Guard.Optional(request.CvFileUrl);
        entity.Position = Guard.Required(request.Position, nameof(request.Position));
        entity.HireDate = request.HireDate;
        entity.EmploymentStatus = string.IsNullOrWhiteSpace(request.EmploymentStatus)
            ? "Active"
            : request.EmploymentStatus.Trim();
    }

    private static EmployeeDto Map(Employee e)
        => new(
            e.EmployeeId,
            e.FullName,
            e.Phone,
            e.Email,
            e.Address,
            e.PhotoUrl,
            e.CvFileUrl,
            e.Position,
            e.HireDate,
            e.EmploymentStatus,
            e.CreatedAt,
            e.UpdatedAt);
}
