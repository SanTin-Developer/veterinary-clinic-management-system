using Microsoft.EntityFrameworkCore;
using VeterinaryClinicManagementSystem.Common;
using VeterinaryClinicManagementSystem.Data;
using VeterinaryClinicManagementSystem.DTOs;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Services;

public interface IPetService
{
    Task<IReadOnlyList<PetDto>> GetAllAsync(CancellationToken ct = default);
    Task<PetDto> GetByIdAsync(long id, CancellationToken ct = default);
    Task<PetDto> CreateAsync(PetRequest request, CancellationToken ct = default);
    Task<PetDto> UpdateAsync(long id, PetRequest request, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}

public class PetService : IPetService
{
    private readonly ApplicationDbContext _db;

    public PetService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<PetDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.Pets
            .AsNoTracking()
            .OrderByDescending(p => p.PetId)
            .Select(p => new PetDto(
                p.PetId,
                p.OwnerId,
                p.PetName,
                p.Species,
                p.Breed,
                p.Gender,
                p.DateOfBirth,
                p.Color,
                p.WeightKg,
                p.MedicalNotes,
                p.CreatedAt,
                p.UpdatedAt))
            .ToListAsync(ct);
    }

    public async Task<PetDto> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.Pets
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PetId == id, ct)
            ?? throw new NotFoundException("Pet not found.");

        return Map(entity);
    }

    public async Task<PetDto> CreateAsync(PetRequest request, CancellationToken ct = default)
    {
        var entity = new Pet();
        Apply(entity, request);

        _db.Pets.Add(entity);
        await _db.SaveChangesAsync(ct);

        return Map(entity);
    }

    public async Task<PetDto> UpdateAsync(long id, PetRequest request, CancellationToken ct = default)
    {
        var entity = await _db.Pets.FirstOrDefaultAsync(p => p.PetId == id, ct)
            ?? throw new NotFoundException("Pet not found.");

        Apply(entity, request);

        await _db.SaveChangesAsync(ct);
        return Map(entity);
    }

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.Pets.FirstOrDefaultAsync(p => p.PetId == id, ct)
            ?? throw new NotFoundException("Pet not found.");

        _db.Pets.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    private static void Apply(Pet entity, PetRequest request)
    {
        entity.OwnerId = request.OwnerId;
        entity.PetName = Guard.Required(request.PetName, nameof(request.PetName));
        entity.Species = Guard.Required(request.Species, nameof(request.Species));
        entity.Breed = Guard.Optional(request.Breed);
        entity.Gender = Guard.Required(request.Gender, nameof(request.Gender));
        entity.DateOfBirth = request.DateOfBirth;
        entity.Color = Guard.Optional(request.Color);
        entity.WeightKg = request.WeightKg;
        entity.MedicalNotes = Guard.Optional(request.MedicalNotes);
    }

    private static PetDto Map(Pet p)
        => new(
            p.PetId,
            p.OwnerId,
            p.PetName,
            p.Species,
            p.Breed,
            p.Gender,
            p.DateOfBirth,
            p.Color,
            p.WeightKg,
            p.MedicalNotes,
            p.CreatedAt,
            p.UpdatedAt);
}
