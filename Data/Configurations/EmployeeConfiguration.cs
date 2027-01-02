using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Data.Configurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("employees", tb =>
        {
            tb.HasCheckConstraint(
                "ck_employees_employment_status",
                "employment_status IN ('Active', 'OnLeave', 'Inactive')");
        });

        builder.HasKey(x => x.EmployeeId);
        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").ValueGeneratedOnAdd();

        builder.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(20).IsRequired();
        builder.Property(x => x.Email).HasColumnName("email").HasMaxLength(150);
        builder.Property(x => x.Address).HasColumnName("address").HasColumnType("text");
        builder.Property(x => x.PhotoUrl).HasColumnName("photo_url").HasColumnType("text");
        builder.Property(x => x.CvFileUrl).HasColumnName("cv_file_url").HasColumnType("text");
        builder.Property(x => x.Position).HasColumnName("position").HasMaxLength(50).IsRequired();
        builder.Property(x => x.HireDate).HasColumnName("hire_date").IsRequired();
        builder.Property(x => x.EmploymentStatus).HasColumnName("employment_status").HasMaxLength(20).HasDefaultValue("Active").IsRequired();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()").IsRequired();

        builder.HasIndex(x => x.Email).IsUnique();
    }
}
