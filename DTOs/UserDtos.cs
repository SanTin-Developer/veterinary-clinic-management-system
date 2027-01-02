using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.DTOs;

public record UserDto(
    long UserId,
    long RoleId,
    long EmployeeId,
    string Username,
    string Email,
    bool IsActive,
    DateTimeOffset? LastLoginAt,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public class CreateUserRequest
{
    [Range(1, long.MaxValue)]
    public long RoleId { get; set; }

    [Range(1, long.MaxValue)]
    public long EmployeeId { get; set; }

    [Required, MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(8), MaxLength(100)]
    public string Password { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}

public class UpdateUserRequest
{
    [Range(1, long.MaxValue)]
    public long RoleId { get; set; }

    [Range(1, long.MaxValue)]
    public long EmployeeId { get; set; }

    [Required, MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    [MinLength(8), MaxLength(100)]
    public string? Password { get; set; }
}
