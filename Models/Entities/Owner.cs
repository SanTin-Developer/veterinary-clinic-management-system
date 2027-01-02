namespace VeterinaryClinicManagementSystem.Models.Entities;

public class Owner
{
    public long OwnerId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Address { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public ICollection<Pet> Pets { get; set; } = new List<Pet>();
}
