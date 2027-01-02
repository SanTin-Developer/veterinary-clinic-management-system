using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.DTOs;

public record PermissionDto(
    long PermissionId,
    string PermissionName,
    string Module,
    string Action,
    string? Description);

public class PermissionRequest
{
    [Required, MaxLength(100)]
    public string PermissionName { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Module { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string Action { get; set; } = string.Empty;

    public string? Description { get; set; }
}
