using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.DTOs;

public record InvoiceItemDto(
    long InvoiceItemId,
    long InvoiceId,
    long? MedicineId,
    string ItemType,
    string Description,
    int Quantity,
    decimal UnitPrice,
    decimal Subtotal);

public record InvoiceDto(
    long InvoiceId,
    long AppointmentId,
    string InvoiceNumber,
    DateTimeOffset InvoiceDate,
    decimal Subtotal,
    decimal DiscountAmount,
    decimal TaxAmount,
    decimal TotalAmount,
    string PaymentStatus,
    DateTimeOffset? PaidAt,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    IReadOnlyList<InvoiceItemDto> Items);

public class InvoiceItemInput
{
    public long? MedicineId { get; set; }

    [Required, MaxLength(20)]
    public string ItemType { get; set; } = "Service";

    [Required, MaxLength(255)]
    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class CreateInvoiceRequest
{
    [Range(1, long.MaxValue)]
    public long AppointmentId { get; set; }

    [Required, MaxLength(50)]
    public string InvoiceNumber { get; set; } = string.Empty;

    public DateTimeOffset? InvoiceDate { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }

    [MaxLength(20)]
    public string? PaymentStatus { get; set; }

    public DateTimeOffset? PaidAt { get; set; }
    public List<InvoiceItemInput>? Items { get; set; }
}

public class UpdateInvoiceRequest
{
    [Range(1, long.MaxValue)]
    public long AppointmentId { get; set; }

    [Required, MaxLength(50)]
    public string InvoiceNumber { get; set; } = string.Empty;

    public DateTimeOffset? InvoiceDate { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }

    [Required, MaxLength(20)]
    public string PaymentStatus { get; set; } = "Unpaid";

    public DateTimeOffset? PaidAt { get; set; }
}
