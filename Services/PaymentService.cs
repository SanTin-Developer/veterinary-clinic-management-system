using Microsoft.EntityFrameworkCore;
using VeterinaryClinicManagementSystem.Common;
using VeterinaryClinicManagementSystem.Data;
using VeterinaryClinicManagementSystem.DTOs;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Services;

public interface IPaymentService
{
    Task<IReadOnlyList<PaymentDto>> GetAllAsync(CancellationToken ct = default);
    Task<PaymentDto> GetByIdAsync(long id, CancellationToken ct = default);
    Task<PaymentDto> CreateAsync(PaymentRequest request, CancellationToken ct = default);
    Task<PaymentDto> UpdateAsync(long id, PaymentRequest request, CancellationToken ct = default);
    Task<PaymentDto> VoidAsync(long id, VoidPaymentRequest request, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}

public class PaymentService : IPaymentService
{
    private static readonly string[] AllowedMethods =
    {
        "Cash", "Card", "BankTransfer", "MobilePayment", "Other"
    };

    private readonly ApplicationDbContext _db;

    public PaymentService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<PaymentDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.Payments
            .AsNoTracking()
            .OrderByDescending(p => p.PaymentId)
            .Select(p => new PaymentDto(
                p.PaymentId,
                p.InvoiceId,
                p.ReceivedByUserId,
                p.Amount,
                p.PaymentMethod,
                p.PaymentDate,
                p.ReferenceNumber,
                p.Notes,
                p.PaymentStatus,
                p.VoidedAt,
                p.VoidReason,
                p.VoidedByUserId,
                p.CreatedAt))
            .ToListAsync(ct);
    }

    public async Task<PaymentDto> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.Payments
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PaymentId == id, ct)
            ?? throw new NotFoundException("Payment not found.");

        return Map(entity);
    }

    public async Task<PaymentDto> CreateAsync(PaymentRequest request, CancellationToken ct = default)
    {
        var entity = new Payment
        {
            PaymentDate = request.PaymentDate ?? DateTimeOffset.UtcNow
        };

        Apply(entity, request);

        _db.Payments.Add(entity);
        await _db.SaveChangesAsync(ct);

        return Map(entity);
    }

    public async Task<PaymentDto> UpdateAsync(long id, PaymentRequest request, CancellationToken ct = default)
    {
        var entity = await _db.Payments.FirstOrDefaultAsync(p => p.PaymentId == id, ct)
            ?? throw new NotFoundException("Payment not found.");

        if (request.PaymentDate.HasValue)
        {
            entity.PaymentDate = request.PaymentDate.Value;
        }

        Apply(entity, request);

        await _db.SaveChangesAsync(ct);
        return Map(entity);
    }

    public async Task<PaymentDto> VoidAsync(long id, VoidPaymentRequest request, CancellationToken ct = default)
    {
        var entity = await _db.Payments.FirstOrDefaultAsync(p => p.PaymentId == id, ct)
            ?? throw new NotFoundException("Payment not found.");

        Guard.That(entity.PaymentStatus != "Voided", "Payment is already voided.");

        entity.PaymentStatus = "Voided";
        entity.VoidedAt = DateTimeOffset.UtcNow;
        entity.VoidReason = Guard.Required(request.VoidReason, nameof(request.VoidReason));
        entity.VoidedByUserId = request.VoidedByUserId;

        await _db.SaveChangesAsync(ct);
        return Map(entity);
    }

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        var exists = await _db.Payments.AnyAsync(p => p.PaymentId == id, ct);
        if (!exists)
        {
            throw new NotFoundException("Payment not found.");
        }

        throw new ConflictException("Payments cannot be deleted; void the payment instead.");
    }

    private static void Apply(Payment entity, PaymentRequest request)
    {
        var method = Guard.Required(request.PaymentMethod, nameof(request.PaymentMethod));
        Guard.That(AllowedMethods.Contains(method), "Invalid paymentMethod.");
        Guard.That(request.Amount > 0, "amount must be greater than 0.");

        var status = string.IsNullOrWhiteSpace(request.PaymentStatus)
            ? "Completed"
            : request.PaymentStatus.Trim();
        Guard.That(status is "Completed" or "Voided", "paymentStatus must be Completed or Voided.");

        entity.InvoiceId = request.InvoiceId;
        entity.ReceivedByUserId = request.ReceivedByUserId;
        entity.Amount = request.Amount;
        entity.PaymentMethod = method;
        entity.ReferenceNumber = Guard.Optional(request.ReferenceNumber);
        entity.Notes = Guard.Optional(request.Notes);
        entity.PaymentStatus = status;
        entity.VoidedAt = request.VoidedAt;
        entity.VoidReason = Guard.Optional(request.VoidReason);
        entity.VoidedByUserId = request.VoidedByUserId;
    }

    private static PaymentDto Map(Payment p)
        => new(
            p.PaymentId,
            p.InvoiceId,
            p.ReceivedByUserId,
            p.Amount,
            p.PaymentMethod,
            p.PaymentDate,
            p.ReferenceNumber,
            p.Notes,
            p.PaymentStatus,
            p.VoidedAt,
            p.VoidReason,
            p.VoidedByUserId,
            p.CreatedAt);
}
