using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Data.Configurations;

public class InvoiceItemConfiguration : IEntityTypeConfiguration<InvoiceItem>
{
    public void Configure(EntityTypeBuilder<InvoiceItem> builder)
    {
        builder.ToTable("invoice_items", tb =>
        {
            tb.HasCheckConstraint(
                "ck_invoice_items_item_type",
                "item_type IN ('Service', 'Medicine')");
            tb.HasCheckConstraint(
                "ck_invoice_items_medicine_matches_type",
                "(item_type = 'Medicine' AND medicine_id IS NOT NULL) OR (item_type = 'Service' AND medicine_id IS NULL)");
            tb.HasCheckConstraint(
                "ck_invoice_items_quantity_positive",
                "quantity > 0");
            tb.HasCheckConstraint(
                "ck_invoice_items_unit_price_nonnegative",
                "unit_price >= 0");
            tb.HasCheckConstraint(
                "ck_invoice_items_subtotal",
                "subtotal = quantity * unit_price");
        });

        builder.HasKey(x => x.InvoiceItemId);
        builder.Property(x => x.InvoiceItemId).HasColumnName("invoice_item_id").ValueGeneratedOnAdd();

        builder.Property(x => x.InvoiceId).HasColumnName("invoice_id").IsRequired();
        builder.Property(x => x.MedicineId).HasColumnName("medicine_id");
        builder.Property(x => x.ItemType).HasColumnName("item_type").HasMaxLength(20).IsRequired();
        builder.Property(x => x.Description).HasColumnName("description").HasMaxLength(255).IsRequired();
        builder.Property(x => x.Quantity).HasColumnName("quantity").IsRequired();
        builder.Property(x => x.UnitPrice).HasColumnName("unit_price").HasPrecision(12, 2).IsRequired();
        builder.Property(x => x.Subtotal).HasColumnName("subtotal").HasPrecision(12, 2).IsRequired();

        builder.HasOne(x => x.Invoice)
            .WithMany(i => i.InvoiceItems)
            .HasForeignKey(x => x.InvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Medicine)
            .WithMany(m => m.InvoiceItems)
            .HasForeignKey(x => x.MedicineId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
