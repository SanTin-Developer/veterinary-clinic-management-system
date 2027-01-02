using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.DTOs;

public record TreatmentDto(
    long TreatmentId,
    long AppointmentId,
    string Diagnosis,
    string TreatmentDetails,
    DateTimeOffset TreatmentDate,
    DateOnly? FollowUpDate,
    string? Notes,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public class TreatmentRequest
{
    [Range(1, long.MaxValue)]
    public long AppointmentId { get; set; }

    [Required]
    public string Diagnosis { get; set; } = string.Empty;

    [Required]
    public string TreatmentDetails { get; set; } = string.Empty;

    public DateTimeOffset? TreatmentDate { get; set; }
    public DateOnly? FollowUpDate { get; set; }
    public string? Notes { get; set; }
}
