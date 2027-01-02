using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.DTOs;

public record OwnerDto(
    long OwnerId,
    string FullName,
    string Phone,
    string? Email,
    string? Address,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public class OwnerRequest
{
    [Required, MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress, MaxLength(150)]
    public string? Email { get; set; }

    public string? Address { get; set; }
}
