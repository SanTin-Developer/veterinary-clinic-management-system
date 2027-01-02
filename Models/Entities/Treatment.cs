namespace VeterinaryClinicManagementSystem.Models.Entities;

public class Treatment
{
    public long TreatmentId { get; set; }
    public long AppointmentId { get; set; }
    public string Diagnosis { get; set; } = string.Empty;
    public string TreatmentDetails { get; set; } = string.Empty;
    public DateTimeOffset TreatmentDate { get; set; }
    public DateOnly? FollowUpDate { get; set; }
    public string? Notes { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public Appointment Appointment { get; set; } = null!;
    public ICollection<TreatmentMedicine> TreatmentMedicines { get; set; } = new List<TreatmentMedicine>();
}
