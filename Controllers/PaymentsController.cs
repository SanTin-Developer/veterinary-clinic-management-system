using Microsoft.AspNetCore.Mvc;
using VeterinaryClinicManagementSystem.DTOs;
using VeterinaryClinicManagementSystem.Security;
using VeterinaryClinicManagementSystem.Services;

namespace VeterinaryClinicManagementSystem.Controllers;

[ApiController]
[Route("api/payments")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _service;

    public PaymentsController(IPaymentService service)
    {
        _service = service;
    }

    [HttpGet]
    [HasPermission("payments.view")]
    public async Task<ActionResult<IReadOnlyList<PaymentDto>>> GetAll(CancellationToken ct)
        => Ok(await _service.GetAllAsync(ct));

    [HttpGet("{id:long}")]
    [HasPermission("payments.view")]
    public async Task<ActionResult<PaymentDto>> GetById(long id, CancellationToken ct)
        => Ok(await _service.GetByIdAsync(id, ct));

    [HttpPost]
    [HasPermission("payments.create")]
    public async Task<ActionResult<PaymentDto>> Create(PaymentRequest request, CancellationToken ct)
    {
        var created = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.PaymentId }, created);
    }

    [HttpPut("{id:long}")]
    [HasPermission("payments.update")]
    public async Task<ActionResult<PaymentDto>> Update(long id, PaymentRequest request, CancellationToken ct)
        => Ok(await _service.UpdateAsync(id, request, ct));

    [HttpPost("{id:long}/void")]
    [HasPermission("payments.void")]
    public async Task<ActionResult<PaymentDto>> Void(long id, VoidPaymentRequest request, CancellationToken ct)
        => Ok(await _service.VoidAsync(id, request, ct));

    [HttpDelete("{id:long}")]
    [HasPermission("payments.delete")]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }
}
