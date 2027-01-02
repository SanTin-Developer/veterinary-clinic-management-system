namespace VeterinaryClinicManagementSystem.Models.Entities;

public class InvoiceItem
{
    public long InvoiceItemId { get; set; }
    public long InvoiceId { get; set; }
    public long? MedicineId { get; set; }
    public string ItemType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }

    public Medicine? Medicine { get; set; }
    public Invoice Invoice { get; set; } = null!;
}
