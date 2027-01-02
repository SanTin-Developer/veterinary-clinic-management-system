using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.DTOs;

public record RolePermissionDto(
    long RolePermissionId,
    long RoleId,
    long PermissionId);

public class RolePermissionRequest
{
    [Range(1, long.MaxValue)]
    public long RoleId { get; set; }

    [Range(1, long.MaxValue)]
    public long PermissionId { get; set; }
}
