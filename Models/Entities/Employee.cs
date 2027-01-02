namespace VeterinaryClinicManagementSystem.Models.Entities;

public class Employee
{
    public long EmployeeId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? PhotoUrl { get; set; }
    public string? CvFileUrl { get; set; }
    public string Position { get; set; } = string.Empty;
    public DateOnly HireDate { get; set; }
    public string EmploymentStatus { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public User? User { get; set; }
    public Veterinarian? Veterinarian { get; set; }
}
