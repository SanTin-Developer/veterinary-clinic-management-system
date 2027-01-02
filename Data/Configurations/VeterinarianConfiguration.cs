using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Data.Configurations;

public class VeterinarianConfiguration : IEntityTypeConfiguration<Veterinarian>
{
    public void Configure(EntityTypeBuilder<Veterinarian> builder)
    {
        builder.ToTable("veterinarians");

        builder.HasKey(x => x.VeterinarianId);
        builder.Property(x => x.VeterinarianId).HasColumnName("veterinarian_id").ValueGeneratedOnAdd();

        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").IsRequired();
        builder.Property(x => x.Specialization).HasColumnName("specialization").HasMaxLength(100);
        builder.Property(x => x.LicenseNumber).HasColumnName("license_number").HasMaxLength(100).IsRequired();
        builder.Property(x => x.LicenseDocUrl).HasColumnName("license_doc_url").HasColumnType("text");
        builder.Property(x => x.DegreeDocUrl).HasColumnName("degree_doc_url").HasColumnType("text");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()").IsRequired();

        builder.HasIndex(x => x.EmployeeId).IsUnique();
        builder.HasIndex(x => x.LicenseNumber).IsUnique();

        builder.HasOne(x => x.Employee)
            .WithOne(e => e.Veterinarian)
            .HasForeignKey<Veterinarian>(x => x.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
