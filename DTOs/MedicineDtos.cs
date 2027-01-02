using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.DTOs;

public record MedicineDto(
    long MedicineId,
    string MedicineName,
    string? Description,
    string Unit,
    decimal UnitPrice,
    int StockQuantity,
    DateOnly? ExpiryDate,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public class MedicineRequest
{
    [Required, MaxLength(150)]
    public string MedicineName { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required, MaxLength(30)]
    public string Unit { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }
    public int StockQuantity { get; set; }
    public DateOnly? ExpiryDate { get; set; }
    public bool IsActive { get; set; } = true;
}
