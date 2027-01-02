using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.DTOs;

public record PaymentDto(
    long PaymentId,
    long InvoiceId,
    long ReceivedByUserId,
    decimal Amount,
    string PaymentMethod,
    DateTimeOffset PaymentDate,
    string? ReferenceNumber,
    string? Notes,
    string PaymentStatus,
    DateTimeOffset? VoidedAt,
    string? VoidReason,
    long? VoidedByUserId,
    DateTimeOffset CreatedAt);

public class PaymentRequest
{
    [Range(1, long.MaxValue)]
    public long InvoiceId { get; set; }

    [Range(1, long.MaxValue)]
    public long ReceivedByUserId { get; set; }

    public decimal Amount { get; set; }

    [Required, MaxLength(30)]
    public string PaymentMethod { get; set; } = string.Empty;

    public DateTimeOffset? PaymentDate { get; set; }

    [MaxLength(100)]
    public string? ReferenceNumber { get; set; }

    public string? Notes { get; set; }

    [Required, MaxLength(20)]
    public string PaymentStatus { get; set; } = "Completed";

    public DateTimeOffset? VoidedAt { get; set; }
    public string? VoidReason { get; set; }
    public long? VoidedByUserId { get; set; }
}

public class VoidPaymentRequest
{
    [Required]
    public string VoidReason { get; set; } = string.Empty;

    public long? VoidedByUserId { get; set; }
}
