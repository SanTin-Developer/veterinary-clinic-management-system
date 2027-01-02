using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Data.Configurations;

public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.ToTable("invoices", tb =>
        {
            tb.HasCheckConstraint(
                "ck_invoices_subtotal_nonnegative",
                "subtotal >= 0");
            tb.HasCheckConstraint(
                "ck_invoices_discount_amount_range",
                "discount_amount >= 0 AND discount_amount <= subtotal");
            tb.HasCheckConstraint(
                "ck_invoices_tax_amount_nonnegative",
                "tax_amount >= 0");
            tb.HasCheckConstraint(
                "ck_invoices_total_amount",
                "total_amount = subtotal - discount_amount + tax_amount");
            tb.HasCheckConstraint(
                "ck_invoices_payment_status",
                "payment_status IN ('Unpaid', 'PartiallyPaid', 'Paid')");
            tb.HasCheckConstraint(
                "ck_invoices_paid_at_matches_status",
                "(payment_status = 'Paid') = (paid_at IS NOT NULL)");
        });

        builder.HasKey(x => x.InvoiceId);
        builder.Property(x => x.InvoiceId).HasColumnName("invoice_id").ValueGeneratedOnAdd();

        builder.Property(x => x.AppointmentId).HasColumnName("appointment_id").IsRequired();
        builder.Property(x => x.InvoiceNumber).HasColumnName("invoice_number").HasMaxLength(50).IsRequired();
        builder.Property(x => x.InvoiceDate).HasColumnName("invoice_date").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.Subtotal).HasColumnName("subtotal").HasPrecision(12, 2).IsRequired();
        builder.Property(x => x.DiscountAmount).HasColumnName("discount_amount").HasPrecision(12, 2).HasDefaultValue(0m).IsRequired();
        builder.Property(x => x.TaxAmount).HasColumnName("tax_amount").HasPrecision(12, 2).HasDefaultValue(0m).IsRequired();
        builder.Property(x => x.TotalAmount).HasColumnName("total_amount").HasPrecision(12, 2).IsRequired();
        builder.Property(x => x.PaymentStatus).HasColumnName("payment_status").HasMaxLength(20).HasDefaultValue("Unpaid").IsRequired();
        builder.Property(x => x.PaidAt).HasColumnName("paid_at");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()").IsRequired();

        builder.HasIndex(x => x.AppointmentId).IsUnique();
        builder.HasIndex(x => x.InvoiceNumber).IsUnique();

        builder.HasOne(x => x.Appointment)
            .WithOne(a => a.Invoice)
            .HasForeignKey<Invoice>(x => x.AppointmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
