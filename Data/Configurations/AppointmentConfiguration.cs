using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Data.Configurations;

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("appointments", tb =>
        {
            tb.HasCheckConstraint(
                "ck_appointments_time_range",
                "appointment_end > appointment_date");
            tb.HasCheckConstraint(
                "ck_appointments_status",
                "status IN ('Scheduled', 'Confirmed', 'InProgress', 'Completed', 'Cancelled', 'NoShow')");
        });

        builder.HasKey(x => x.AppointmentId);
        builder.Property(x => x.AppointmentId).HasColumnName("appointment_id").ValueGeneratedOnAdd();

        builder.Property(x => x.PetId).HasColumnName("pet_id").IsRequired();
        builder.Property(x => x.VeterinarianId).HasColumnName("veterinarian_id").IsRequired();
        builder.Property(x => x.AppointmentDate).HasColumnName("appointment_date").IsRequired();
        builder.Property(x => x.AppointmentEnd).HasColumnName("appointment_end").IsRequired();
        builder.Property(x => x.Reason).HasColumnName("reason").HasColumnType("text");
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).HasDefaultValue("Scheduled").IsRequired();
        builder.Property(x => x.Notes).HasColumnName("notes").HasColumnType("text");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()").IsRequired();

        builder.HasOne(x => x.Pet)
            .WithMany(p => p.Appointments)
            .HasForeignKey(x => x.PetId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Veterinarian)
            .WithMany(v => v.Appointments)
            .HasForeignKey(x => x.VeterinarianId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
