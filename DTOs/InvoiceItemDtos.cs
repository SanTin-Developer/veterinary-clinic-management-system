using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.DTOs;

public class InvoiceItemRequest
{
    [Range(1, long.MaxValue)]
    public long InvoiceId { get; set; }

    public long? MedicineId { get; set; }

    [Required, MaxLength(20)]
    public string ItemType { get; set; } = "Service";

    [Required, MaxLength(255)]
    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class UpdateInvoiceItemRequest
{
    public long? MedicineId { get; set; }

    [Required, MaxLength(20)]
    public string ItemType { get; set; } = "Service";

    [Required, MaxLength(255)]
    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
