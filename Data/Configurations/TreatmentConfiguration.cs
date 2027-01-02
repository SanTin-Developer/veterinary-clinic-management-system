using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Data.Configurations;

public class TreatmentConfiguration : IEntityTypeConfiguration<Treatment>
{
    public void Configure(EntityTypeBuilder<Treatment> builder)
    {
        builder.ToTable("treatments");

        builder.HasKey(x => x.TreatmentId);
        builder.Property(x => x.TreatmentId).HasColumnName("treatment_id").ValueGeneratedOnAdd();

        builder.Property(x => x.AppointmentId).HasColumnName("appointment_id").IsRequired();
        builder.Property(x => x.Diagnosis).HasColumnName("diagnosis").HasColumnType("text").IsRequired();
        builder.Property(x => x.TreatmentDetails).HasColumnName("treatment_details").HasColumnType("text").IsRequired();
        builder.Property(x => x.TreatmentDate).HasColumnName("treatment_date").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.FollowUpDate).HasColumnName("follow_up_date");
        builder.Property(x => x.Notes).HasColumnName("notes").HasColumnType("text");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()").IsRequired();

        builder.HasOne(x => x.Appointment)
            .WithMany(a => a.Treatments)
            .HasForeignKey(x => x.AppointmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
