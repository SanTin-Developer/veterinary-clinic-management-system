namespace VeterinaryClinicManagementSystem.Models.Entities;

public class Payment
{
    public long PaymentId { get; set; }
    public long InvoiceId { get; set; }
    public long ReceivedByUserId { get; set; }
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public DateTimeOffset PaymentDate { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? Notes { get; set; }
    public string PaymentStatus { get; set; } = string.Empty;
    public DateTimeOffset? VoidedAt { get; set; }
    public string? VoidReason { get; set; }
    public long? VoidedByUserId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public Invoice Invoice { get; set; } = null!;
}
