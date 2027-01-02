using Microsoft.EntityFrameworkCore;
using VeterinaryClinicManagementSystem.Common;
using VeterinaryClinicManagementSystem.Data;
using VeterinaryClinicManagementSystem.DTOs;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Services;

public interface IInvoiceItemService
{
    Task<IReadOnlyList<InvoiceItemDto>> GetAllAsync(long? invoiceId, CancellationToken ct = default);
    Task<InvoiceItemDto> GetByIdAsync(long id, CancellationToken ct = default);
    Task<InvoiceItemDto> CreateAsync(InvoiceItemRequest request, CancellationToken ct = default);
    Task<InvoiceItemDto> UpdateAsync(long id, UpdateInvoiceItemRequest request, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}

public class InvoiceItemService : IInvoiceItemService
{
    private readonly ApplicationDbContext _db;

    public InvoiceItemService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<InvoiceItemDto>> GetAllAsync(long? invoiceId, CancellationToken ct = default)
    {
        var query = _db.InvoiceItems.AsNoTracking();

        if (invoiceId.HasValue)
        {
            query = query.Where(ii => ii.InvoiceId == invoiceId.Value);
        }

        return await query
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
            .ToListAsync(ct);
    }

    public async Task<InvoiceItemDto> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.InvoiceItems
            .AsNoTracking()
            .FirstOrDefaultAsync(ii => ii.InvoiceItemId == id, ct)
            ?? throw new NotFoundException("Invoice item not found.");

        return Map(entity);
    }

    public async Task<InvoiceItemDto> CreateAsync(InvoiceItemRequest request, CancellationToken ct = default)
    {
        var invoice = await _db.Invoices
            .FirstOrDefaultAsync(i => i.InvoiceId == request.InvoiceId, ct)
            ?? throw new NotFoundException("Invoice not found.");

        var item = new InvoiceItem { InvoiceId = invoice.InvoiceId };
        ApplyItem(item, request.ItemType, request.MedicineId, request.Description, request.Quantity, request.UnitPrice);

        var existingSubtotal = await _db.InvoiceItems
            .Where(ii => ii.InvoiceId == invoice.InvoiceId)
            .SumAsync(ii => (decimal?)ii.Subtotal, ct) ?? 0m;

        UpdateInvoiceTotals(invoice, existingSubtotal + item.Subtotal);

        _db.InvoiceItems.Add(item);
        await _db.SaveChangesAsync(ct);

        return Map(item);
    }

    public async Task<InvoiceItemDto> UpdateAsync(long id, UpdateInvoiceItemRequest request, CancellationToken ct = default)
    {
        var item = await _db.InvoiceItems
            .FirstOrDefaultAsync(ii => ii.InvoiceItemId == id, ct)
            ?? throw new NotFoundException("Invoice item not found.");

        var invoice = await _db.Invoices
            .FirstOrDefaultAsync(i => i.InvoiceId == item.InvoiceId, ct)
            ?? throw new NotFoundException("Invoice not found.");

        ApplyItem(item, request.ItemType, request.MedicineId, request.Description, request.Quantity, request.UnitPrice);

        var otherSubtotal = await _db.InvoiceItems
            .Where(ii => ii.InvoiceId == item.InvoiceId && ii.InvoiceItemId != item.InvoiceItemId)
            .SumAsync(ii => (decimal?)ii.Subtotal, ct) ?? 0m;

        UpdateInvoiceTotals(invoice, otherSubtotal + item.Subtotal);

        await _db.SaveChangesAsync(ct);
        return Map(item);
    }

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        var item = await _db.InvoiceItems
            .FirstOrDefaultAsync(ii => ii.InvoiceItemId == id, ct)
            ?? throw new NotFoundException("Invoice item not found.");

        var invoice = await _db.Invoices
            .FirstOrDefaultAsync(i => i.InvoiceId == item.InvoiceId, ct)
            ?? throw new NotFoundException("Invoice not found.");

        var remainingSubtotal = await _db.InvoiceItems
            .Where(ii => ii.InvoiceId == item.InvoiceId && ii.InvoiceItemId != item.InvoiceItemId)
            .SumAsync(ii => (decimal?)ii.Subtotal, ct) ?? 0m;

        UpdateInvoiceTotals(invoice, remainingSubtotal);

        _db.InvoiceItems.Remove(item);
        await _db.SaveChangesAsync(ct);
    }

    private static void ApplyItem(
        InvoiceItem item,
        string? itemType,
        long? medicineId,
        string? description,
        int quantity,
        decimal unitPrice)
    {
        var normalizedType = Guard.Required(itemType, nameof(itemType));
        Guard.That(
            normalizedType is "Service" or "Medicine",
            "itemType must be Service or Medicine.");
        Guard.That(
            normalizedType == "Medicine" ? medicineId.HasValue : !medicineId.HasValue,
            "medicineId is required for Medicine items and must be null for Service items.");
        Guard.That(quantity > 0, "quantity must be greater than 0.");
        Guard.That(unitPrice >= 0, "unitPrice must be greater than or equal to 0.");

        item.ItemType = normalizedType;
        item.MedicineId = medicineId;
        item.Description = Guard.Required(description, nameof(description));
        item.Quantity = quantity;
        item.UnitPrice = unitPrice;
        item.Subtotal = quantity * unitPrice;
    }

    private static void UpdateInvoiceTotals(Invoice invoice, decimal newSubtotal)
    {
        Guard.That(
            invoice.DiscountAmount <= newSubtotal,
            "discountAmount cannot exceed the invoice subtotal after this change.");

        invoice.Subtotal = newSubtotal;
        invoice.TotalAmount = newSubtotal - invoice.DiscountAmount + invoice.TaxAmount;
    }

    private static InvoiceItemDto Map(InvoiceItem ii)
        => new(
            ii.InvoiceItemId,
            ii.InvoiceId,
            ii.MedicineId,
            ii.ItemType,
            ii.Description,
            ii.Quantity,
            ii.UnitPrice,
            ii.Subtotal);
}
