using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Data.Configurations;

public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.ToTable("permissions");

        builder.HasKey(x => x.PermissionId);
        builder.Property(x => x.PermissionId).HasColumnName("permission_id").ValueGeneratedOnAdd();

        builder.Property(x => x.PermissionName).HasColumnName("permission_name").HasMaxLength(100).IsRequired();
        builder.Property(x => x.Module).HasColumnName("module").HasMaxLength(50).IsRequired();
        builder.Property(x => x.Action).HasColumnName("action").HasMaxLength(30).IsRequired();
        builder.Property(x => x.Description).HasColumnName("description").HasColumnType("text");

        builder.HasIndex(x => x.PermissionName).IsUnique();
        builder.HasIndex(x => new { x.Module, x.Action }).IsUnique();
    }
}
