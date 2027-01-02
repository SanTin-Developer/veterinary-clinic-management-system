namespace VeterinaryClinicManagementSystem.Models.Entities;

public class RolePermission
{
    public long RolePermissionId { get; set; }
    public long RoleId { get; set; }
    public long PermissionId { get; set; }

    public Permission Permission { get; set; } = null!;
    public Role Role { get; set; } = null!;
}
