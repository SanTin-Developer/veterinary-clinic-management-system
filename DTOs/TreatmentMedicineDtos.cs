using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.DTOs;

public record TreatmentMedicineDto(
    long TreatmentMedicineId,
    long TreatmentId,
    long MedicineId,
    string Dosage,
    string Frequency,
    int DurationDays,
    int Quantity,
    string? Instructions);

public class TreatmentMedicineRequest
{
    [Range(1, long.MaxValue)]
    public long TreatmentId { get; set; }

    [Range(1, long.MaxValue)]
    public long MedicineId { get; set; }

    [Required, MaxLength(100)]
    public string Dosage { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Frequency { get; set; } = string.Empty;

    public int DurationDays { get; set; }
    public int Quantity { get; set; }
    public string? Instructions { get; set; }
}
