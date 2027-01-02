using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.DTOs;

public record RoleDto(
    long RoleId,
    string RoleName,
    string? Description,
    DateTimeOffset CreatedAt);

public class RoleRequest
{
    [Required, MaxLength(50)]
    public string RoleName { get; set; } = string.Empty;

    public string? Description { get; set; }
}
