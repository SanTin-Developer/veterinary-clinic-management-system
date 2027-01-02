using Microsoft.EntityFrameworkCore;
using VeterinaryClinicManagementSystem.Common;
using VeterinaryClinicManagementSystem.Data;
using VeterinaryClinicManagementSystem.DTOs;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Services;

public interface IInvoiceService
{
    Task<IReadOnlyList<InvoiceDto>> GetAllAsync(CancellationToken ct = default);
    Task<InvoiceDto> GetByIdAsync(long id, CancellationToken ct = default);
    Task<InvoiceDto> CreateAsync(CreateInvoiceRequest request, CancellationToken ct = default);
    Task<InvoiceDto> UpdateAsync(long id, UpdateInvoiceRequest request, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}

public class InvoiceService : IInvoiceService
{
    private readonly ApplicationDbContext _db;

    public InvoiceService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<InvoiceDto>> GetAllAsync(CancellationToken ct = default)
    {
        var invoices = await _db.Invoices
            .AsNoTracking()
            .Include(i => i.InvoiceItems)
            .OrderByDescending(i => i.InvoiceId)
            .ToListAsync(ct);

        return invoices.Select(Map).ToList();
    }

    public async Task<InvoiceDto> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.Invoices
            .AsNoTracking()
            .Include(i => i.InvoiceItems)
            .FirstOrDefaultAsync(i => i.InvoiceId == id, ct)
            ?? throw new NotFoundException("Invoice not found.");

        return Map(entity);
    }

    public async Task<InvoiceDto> CreateAsync(CreateInvoiceRequest request, CancellationToken ct = default)
    {
        var status = NormalizeStatus(request.PaymentStatus);
        ValidatePaidAt(status, request.PaidAt);

        var items = (request.Items ?? new List<InvoiceItemInput>())
            .Select(BuildItem)
            .ToList();

        var subtotal = items.Sum(i => i.Subtotal);
        ValidateAmounts(subtotal, request.DiscountAmount, request.TaxAmount);

        var entity = new Invoice
        {
            AppointmentId = request.AppointmentId,
            InvoiceNumber = Guard.Required(request.InvoiceNumber, nameof(request.InvoiceNumber)),
            InvoiceDate = request.InvoiceDate ?? DateTimeOffset.UtcNow,
            Subtotal = subtotal,
            DiscountAmount = request.DiscountAmount,
            TaxAmount = request.TaxAmount,
            TotalAmount = subtotal - request.DiscountAmount + request.TaxAmount,
            PaymentStatus = status,
            PaidAt = request.PaidAt
        };

        foreach (var item in items)
        {
            entity.InvoiceItems.Add(item);
        }

        _db.Invoices.Add(entity);
        await _db.SaveChangesAsync(ct);

        return Map(entity);
    }

    public async Task<InvoiceDto> UpdateAsync(long id, UpdateInvoiceRequest request, CancellationToken ct = default)
    {
        var entity = await _db.Invoices
            .Include(i => i.InvoiceItems)
            .FirstOrDefaultAsync(i => i.InvoiceId == id, ct)
            ?? throw new NotFoundException("Invoice not found.");

        var status = NormalizeStatus(request.PaymentStatus);
        ValidatePaidAt(status, request.PaidAt);

        var subtotal = entity.InvoiceItems.Sum(i => i.Subtotal);
        ValidateAmounts(subtotal, request.DiscountAmount, request.TaxAmount);

        entity.AppointmentId = request.AppointmentId;
        entity.InvoiceNumber = Guard.Required(request.InvoiceNumber, nameof(request.InvoiceNumber));
        if (request.InvoiceDate.HasValue)
        {
            entity.InvoiceDate = request.InvoiceDate.Value;
        }

        entity.DiscountAmount = request.DiscountAmount;
        entity.TaxAmount = request.TaxAmount;
        entity.TotalAmount = subtotal - request.DiscountAmount + request.TaxAmount;
        entity.PaymentStatus = status;
        entity.PaidAt = request.PaidAt;

        await _db.SaveChangesAsync(ct);
        return Map(entity);
    }

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.Invoices.FirstOrDefaultAsync(i => i.InvoiceId == id, ct)
            ?? throw new NotFoundException("Invoice not found.");

        _db.Invoices.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    private static InvoiceItem BuildItem(InvoiceItemInput input)
    {
        var itemType = Guard.Required(input.ItemType, nameof(input.ItemType));
        Guard.That(
            itemType is "Service" or "Medicine",
            "itemType must be Service or Medicine.");
        Guard.That(
            itemType == "Medicine" ? input.MedicineId.HasValue : !input.MedicineId.HasValue,
            "medicineId is required for Medicine items and must be null for Service items.");
        Guard.That(input.Quantity > 0, "quantity must be greater than 0.");
        Guard.That(input.UnitPrice >= 0, "unitPrice must be greater than or equal to 0.");

        return new InvoiceItem
        {
            MedicineId = input.MedicineId,
            ItemType = itemType,
            Description = Guard.Required(input.Description, nameof(input.Description)),
            Quantity = input.Quantity,
            UnitPrice = input.UnitPrice,
            Subtotal = input.Quantity * input.UnitPrice
        };
    }

    private static string NormalizeStatus(string? status)
    {
        var normalized = string.IsNullOrWhiteSpace(status) ? "Unpaid" : status.Trim();
        Guard.That(
            normalized is "Unpaid" or "PartiallyPaid" or "Paid",
            "paymentStatus must be Unpaid, PartiallyPaid, or Paid.");
        return normalized;
    }

    private static void ValidatePaidAt(string status, DateTimeOffset? paidAt)
    {
        if (status == "Paid")
        {
            Guard.That(paidAt.HasValue, "paidAt is required when paymentStatus is Paid.");
        }
        else
        {
            Guard.That(!paidAt.HasValue, "paidAt must be null unless paymentStatus is Paid.");
        }
    }

    private static void ValidateAmounts(decimal subtotal, decimal discountAmount, decimal taxAmount)
    {
        Guard.That(subtotal >= 0, "subtotal must be greater than or equal to 0.");
        Guard.That(discountAmount >= 0, "discountAmount must be greater than or equal to 0.");
        Guard.That(discountAmount <= subtotal, "discountAmount cannot exceed subtotal.");
        Guard.That(taxAmount >= 0, "taxAmount must be greater than or equal to 0.");
    }

    private static InvoiceDto Map(Invoice i)
        => new(
            i.InvoiceId,
            i.AppointmentId,
            i.InvoiceNumber,
            i.InvoiceDate,
            i.Subtotal,
            i.DiscountAmount,
            i.TaxAmount,
            i.TotalAmount,
            i.PaymentStatus,
            i.PaidAt,
            i.CreatedAt,
            i.UpdatedAt,
            i.InvoiceItems
                .OrderBy(ii => ii.InvoiceItemId)
                .Select(ii => new InvoiceItemDto(
                    ii.InvoiceItemId,
                    ii.InvoiceId,
                    ii.MedicineId,
                    ii.ItemType,
                    ii.Description,
                    ii.Quantity,
                    ii.UnitPrice,
                    ii.Subtotal))
                .ToList());
}
