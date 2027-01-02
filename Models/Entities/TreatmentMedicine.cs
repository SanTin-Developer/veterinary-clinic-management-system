namespace VeterinaryClinicManagementSystem.Models.Entities;

public class TreatmentMedicine
{
    public long TreatmentMedicineId { get; set; }
    public long TreatmentId { get; set; }
    public long MedicineId { get; set; }
    public string Dosage { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public int DurationDays { get; set; }
    public int Quantity { get; set; }
    public string? Instructions { get; set; }

    public Treatment Treatment { get; set; } = null!;
    public Medicine Medicine { get; set; } = null!;
}
