namespace VeterinaryClinicManagementSystem.Models.Entities;

public class User
{
    public long UserId { get; set; }
    public long RoleId { get; set; }
    public long EmployeeId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTimeOffset? LastLoginAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public Role Role { get; set; } = null!;
    public Employee Employee { get; set; } = null!;
}
