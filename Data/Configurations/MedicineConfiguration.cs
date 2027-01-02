using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Data.Configurations;

public class MedicineConfiguration : IEntityTypeConfiguration<Medicine>
{
    public void Configure(EntityTypeBuilder<Medicine> builder)
    {
        builder.ToTable("medicines", tb =>
        {
            tb.HasCheckConstraint(
                "ck_medicines_unit_price_nonnegative",
                "unit_price >= 0");
            tb.HasCheckConstraint(
                "ck_medicines_stock_quantity_nonnegative",
                "stock_quantity >= 0");
        });

        builder.HasKey(x => x.MedicineId);
        builder.Property(x => x.MedicineId).HasColumnName("medicine_id").ValueGeneratedOnAdd();

        builder.Property(x => x.MedicineName).HasColumnName("medicine_name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.Description).HasColumnName("description").HasColumnType("text");
        builder.Property(x => x.Unit).HasColumnName("unit").HasMaxLength(30).IsRequired();
        builder.Property(x => x.UnitPrice).HasColumnName("unit_price").HasPrecision(12, 2).IsRequired();
        builder.Property(x => x.StockQuantity).HasColumnName("stock_quantity").HasDefaultValue(0).IsRequired();
        builder.Property(x => x.ExpiryDate).HasColumnName("expiry_date");
        builder.Property(x => x.IsActive).HasColumnName("is_active").HasDefaultValue(true).IsRequired();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()").IsRequired();
    }
}
