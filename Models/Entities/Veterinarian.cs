namespace VeterinaryClinicManagementSystem.Models.Entities;

public class Veterinarian
{
    public long VeterinarianId { get; set; }
    public long EmployeeId { get; set; }
    public string? Specialization { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;
    public string? LicenseDocUrl { get; set; }
    public string? DegreeDocUrl { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public Employee Employee { get; set; } = null!;
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
