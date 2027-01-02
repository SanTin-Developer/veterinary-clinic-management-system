namespace VeterinaryClinicManagementSystem.Models.Entities;

public class Appointment
{
    public long AppointmentId { get; set; }
    public long PetId { get; set; }
    public long VeterinarianId { get; set; }
    public DateTimeOffset AppointmentDate { get; set; }
    public DateTimeOffset AppointmentEnd { get; set; }
    public string? Reason { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public Pet Pet { get; set; } = null!;
    public Veterinarian Veterinarian { get; set; } = null!;
    public ICollection<Treatment> Treatments { get; set; } = new List<Treatment>();
    public Invoice? Invoice { get; set; }
}
