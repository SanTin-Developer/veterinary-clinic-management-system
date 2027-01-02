using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.DTOs;

public class ApiLoginRequest
{
    public string? Email { get; set; }
    public string? Username { get; set; }

    [Required]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
}

public record AuthUserDto(
    long UserId,
    string Username,
    string Email,
    string Role,
    IReadOnlyList<string> Permissions);
