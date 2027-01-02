using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Data.Configurations;

public class PetConfiguration : IEntityTypeConfiguration<Pet>
{
    public void Configure(EntityTypeBuilder<Pet> builder)
    {
        builder.ToTable("pets", tb =>
        {
            tb.HasCheckConstraint(
                "ck_pets_gender",
                "gender IN ('Male', 'Female', 'Unknown')");
            tb.HasCheckConstraint(
                "ck_pets_weight_kg_positive",
                "weight_kg > 0");
        });

        builder.HasKey(x => x.PetId);
        builder.Property(x => x.PetId).HasColumnName("pet_id").ValueGeneratedOnAdd();

        builder.Property(x => x.OwnerId).HasColumnName("owner_id").IsRequired();
        builder.Property(x => x.PetName).HasColumnName("pet_name").HasMaxLength(100).IsRequired();
        builder.Property(x => x.Species).HasColumnName("species").HasMaxLength(50).IsRequired();
        builder.Property(x => x.Breed).HasColumnName("breed").HasMaxLength(100);
        builder.Property(x => x.Gender).HasColumnName("gender").HasMaxLength(10).IsRequired();
        builder.Property(x => x.DateOfBirth).HasColumnName("date_of_birth");
        builder.Property(x => x.Color).HasColumnName("color").HasMaxLength(50);
        builder.Property(x => x.WeightKg).HasColumnName("weight_kg").HasPrecision(6, 2);
        builder.Property(x => x.MedicalNotes).HasColumnName("medical_notes").HasColumnType("text");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()").IsRequired();

        builder.HasOne(x => x.Owner)
            .WithMany(o => o.Pets)
            .HasForeignKey(x => x.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
