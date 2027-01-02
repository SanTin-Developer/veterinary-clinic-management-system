using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Data.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("payments", tb =>
        {
            tb.HasCheckConstraint(
                "ck_payments_amount_positive",
                "amount > 0");
            tb.HasCheckConstraint(
                "ck_payments_payment_method",
                "payment_method IN ('Cash', 'Card', 'BankTransfer', 'MobilePayment', 'Other')");
            tb.HasCheckConstraint(
                "ck_payments_payment_status",
                "payment_status IN ('Completed', 'Voided')");
            tb.HasCheckConstraint(
                "ck_payments_void_fields_match_status",
                "(payment_status = 'Completed' AND voided_at IS NULL AND void_reason IS NULL) OR (payment_status = 'Voided' AND voided_at IS NOT NULL AND void_reason IS NOT NULL AND btrim(void_reason) <> '')");
        });

        builder.HasKey(x => x.PaymentId);
        builder.Property(x => x.PaymentId).HasColumnName("payment_id").ValueGeneratedOnAdd();

        builder.Property(x => x.InvoiceId).HasColumnName("invoice_id").IsRequired();
        builder.Property(x => x.ReceivedByUserId).HasColumnName("received_by_user_id").IsRequired();
        builder.Property(x => x.Amount).HasColumnName("amount").HasPrecision(12, 2).IsRequired();
        builder.Property(x => x.PaymentMethod).HasColumnName("payment_method").HasMaxLength(30).IsRequired();
        builder.Property(x => x.PaymentDate).HasColumnName("payment_date").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.ReferenceNumber).HasColumnName("reference_number").HasMaxLength(100);
        builder.Property(x => x.Notes).HasColumnName("notes").HasColumnType("text");
        builder.Property(x => x.PaymentStatus).HasColumnName("payment_status").HasMaxLength(20).HasDefaultValue("Completed").IsRequired();
        builder.Property(x => x.VoidedAt).HasColumnName("voided_at");
        builder.Property(x => x.VoidReason).HasColumnName("void_reason").HasColumnType("text");
        builder.Property(x => x.VoidedByUserId).HasColumnName("voided_by_user_id");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()").IsRequired();

        builder.HasOne(x => x.Invoice)
            .WithMany()
            .HasForeignKey(x => x.InvoiceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.ReceivedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.VoidedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
