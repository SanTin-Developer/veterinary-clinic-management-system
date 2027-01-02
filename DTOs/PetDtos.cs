using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.DTOs;

public record PetDto(
    long PetId,
    long OwnerId,
    string PetName,
    string Species,
    string? Breed,
    string Gender,
    DateOnly? DateOfBirth,
    string? Color,
    decimal? WeightKg,
    string? MedicalNotes,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public class PetRequest
{
    [Range(1, long.MaxValue)]
    public long OwnerId { get; set; }

    [Required, MaxLength(100)]
    public string PetName { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Species { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Breed { get; set; }

    [Required, MaxLength(10)]
    public string Gender { get; set; } = "Unknown";

    public DateOnly? DateOfBirth { get; set; }

    [MaxLength(50)]
    public string? Color { get; set; }

    public decimal? WeightKg { get; set; }
    public string? MedicalNotes { get; set; }
}
