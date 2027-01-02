using Microsoft.AspNetCore.Mvc;
using VeterinaryClinicManagementSystem.DTOs;
using VeterinaryClinicManagementSystem.Security;
using VeterinaryClinicManagementSystem.Services;

namespace VeterinaryClinicManagementSystem.Controllers;

[ApiController]
[Route("api/invoice-items")]
public class InvoiceItemsController : ControllerBase
{
    private readonly IInvoiceItemService _service;

    public InvoiceItemsController(IInvoiceItemService service)
    {
        _service = service;
    }

    [HttpGet]
    [HasPermission("invoice_items.view")]
    public async Task<ActionResult<IReadOnlyList<InvoiceItemDto>>> GetAll(
        [FromQuery] long? invoiceId,
        CancellationToken ct)
        => Ok(await _service.GetAllAsync(invoiceId, ct));

    [HttpGet("{id:long}")]
    [HasPermission("invoice_items.view")]
    public async Task<ActionResult<InvoiceItemDto>> GetById(long id, CancellationToken ct)
        => Ok(await _service.GetByIdAsync(id, ct));

    [HttpPost]
    [HasPermission("invoice_items.create")]
    public async Task<ActionResult<InvoiceItemDto>> Create(InvoiceItemRequest request, CancellationToken ct)
    {
        var created = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.InvoiceItemId }, created);
    }

    [HttpPut("{id:long}")]
    [HasPermission("invoice_items.update")]
    public async Task<ActionResult<InvoiceItemDto>> Update(long id, UpdateInvoiceItemRequest request, CancellationToken ct)
        => Ok(await _service.UpdateAsync(id, request, ct));

    [HttpDelete("{id:long}")]
    [HasPermission("invoice_items.delete")]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }
}
