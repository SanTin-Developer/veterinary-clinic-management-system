using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.DTOs;

public record EmployeeDto(
    long EmployeeId,
    string FullName,
    string Phone,
    string? Email,
    string? Address,
    string? PhotoUrl,
    string? CvFileUrl,
    string Position,
    DateOnly HireDate,
    string EmploymentStatus,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public class EmployeeRequest
{
    [Required, MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress, MaxLength(150)]
    public string? Email { get; set; }

    public string? Address { get; set; }
    public string? PhotoUrl { get; set; }
    public string? CvFileUrl { get; set; }

    [Required, MaxLength(50)]
    public string Position { get; set; } = string.Empty;

    public DateOnly HireDate { get; set; }

    [Required, MaxLength(20)]
    public string EmploymentStatus { get; set; } = "Active";
}
