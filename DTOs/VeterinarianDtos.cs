using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.DTOs;

public record VeterinarianDto(
    long VeterinarianId,
    long EmployeeId,
    string? Specialization,
    string LicenseNumber,
    string? LicenseDocUrl,
    string? DegreeDocUrl,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public class VeterinarianRequest
{
    [Range(1, long.MaxValue)]
    public long EmployeeId { get; set; }

    [MaxLength(100)]
    public string? Specialization { get; set; }

    [Required, MaxLength(100)]
    public string LicenseNumber { get; set; } = string.Empty;

    public string? LicenseDocUrl { get; set; }
    public string? DegreeDocUrl { get; set; }
}
