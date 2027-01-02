using Microsoft.AspNetCore.Mvc;
using VeterinaryClinicManagementSystem.DTOs;
using VeterinaryClinicManagementSystem.Security;
using VeterinaryClinicManagementSystem.Services;

namespace VeterinaryClinicManagementSystem.Controllers;

[ApiController]
[Route("api/treatments")]
public class TreatmentsController : ControllerBase
{
    private readonly ITreatmentService _service;

    public TreatmentsController(ITreatmentService service)
    {
        _service = service;
    }

    [HttpGet]
    [HasPermission("treatments.view")]
    public async Task<ActionResult<IReadOnlyList<TreatmentDto>>> GetAll(CancellationToken ct)
        => Ok(await _service.GetAllAsync(ct));

    [HttpGet("{id:long}")]
    [HasPermission("treatments.view")]
    public async Task<ActionResult<TreatmentDto>> GetById(long id, CancellationToken ct)
        => Ok(await _service.GetByIdAsync(id, ct));

    [HttpPost]
    [HasPermission("treatments.create")]
    public async Task<ActionResult<TreatmentDto>> Create(TreatmentRequest request, CancellationToken ct)
    {
        var created = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.TreatmentId }, created);
    }

    [HttpPut("{id:long}")]
    [HasPermission("treatments.update")]
    public async Task<ActionResult<TreatmentDto>> Update(long id, TreatmentRequest request, CancellationToken ct)
        => Ok(await _service.UpdateAsync(id, request, ct));

    [HttpDelete("{id:long}")]
    [HasPermission("treatments.delete")]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }
}
