using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.DTOs;

public record AppointmentDto(
    long AppointmentId,
    long PetId,
    long VeterinarianId,
    DateTimeOffset AppointmentDate,
    DateTimeOffset AppointmentEnd,
    string? Reason,
    string Status,
    string? Notes,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public class AppointmentRequest
{
    [Range(1, long.MaxValue)]
    public long PetId { get; set; }

    [Range(1, long.MaxValue)]
    public long VeterinarianId { get; set; }

    public DateTimeOffset AppointmentDate { get; set; }
    public DateTimeOffset AppointmentEnd { get; set; }
    public string? Reason { get; set; }

    [Required, MaxLength(20)]
    public string Status { get; set; } = "Scheduled";

    public string? Notes { get; set; }
}
