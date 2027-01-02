using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Data.Configurations;

public class TreatmentMedicineConfiguration : IEntityTypeConfiguration<TreatmentMedicine>
{
    public void Configure(EntityTypeBuilder<TreatmentMedicine> builder)
    {
        builder.ToTable("treatment_medicines", tb =>
        {
            tb.HasCheckConstraint(
                "ck_treatment_medicines_duration_days_positive",
                "duration_days > 0");
            tb.HasCheckConstraint(
                "ck_treatment_medicines_quantity_positive",
                "quantity > 0");
        });

        builder.HasKey(x => x.TreatmentMedicineId);
        builder.Property(x => x.TreatmentMedicineId).HasColumnName("treatment_medicine_id").ValueGeneratedOnAdd();

        builder.Property(x => x.TreatmentId).HasColumnName("treatment_id").IsRequired();
        builder.Property(x => x.MedicineId).HasColumnName("medicine_id").IsRequired();
        builder.Property(x => x.Dosage).HasColumnName("dosage").HasMaxLength(100).IsRequired();
        builder.Property(x => x.Frequency).HasColumnName("frequency").HasMaxLength(100).IsRequired();
        builder.Property(x => x.DurationDays).HasColumnName("duration_days").IsRequired();
        builder.Property(x => x.Quantity).HasColumnName("quantity").IsRequired();
        builder.Property(x => x.Instructions).HasColumnName("instructions").HasColumnType("text");

        builder.HasIndex(x => new { x.TreatmentId, x.MedicineId }).IsUnique();

        builder.HasOne(x => x.Treatment)
            .WithMany(t => t.TreatmentMedicines)
            .HasForeignKey(x => x.TreatmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Medicine)
            .WithMany(m => m.TreatmentMedicines)
            .HasForeignKey(x => x.MedicineId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
