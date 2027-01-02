using Microsoft.AspNetCore.Mvc;
using VeterinaryClinicManagementSystem.DTOs;
using VeterinaryClinicManagementSystem.Security;
using VeterinaryClinicManagementSystem.Services;

namespace VeterinaryClinicManagementSystem.Controllers;

[ApiController]
[Route("api/treatment-medicines")]
public class TreatmentMedicinesController : ControllerBase
{
    private readonly ITreatmentMedicineService _service;

    public TreatmentMedicinesController(ITreatmentMedicineService service)
    {
        _service = service;
    }

    [HttpGet]
    [HasPermission("treatment_medicines.view")]
    public async Task<ActionResult<IReadOnlyList<TreatmentMedicineDto>>> GetAll(CancellationToken ct)
        => Ok(await _service.GetAllAsync(ct));

    [HttpGet("{id:long}")]
    [HasPermission("treatment_medicines.view")]
    public async Task<ActionResult<TreatmentMedicineDto>> GetById(long id, CancellationToken ct)
        => Ok(await _service.GetByIdAsync(id, ct));

    [HttpPost]
    [HasPermission("treatment_medicines.create")]
    public async Task<ActionResult<TreatmentMedicineDto>> Create(TreatmentMedicineRequest request, CancellationToken ct)
    {
        var created = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.TreatmentMedicineId }, created);
    }

    [HttpPut("{id:long}")]
    [HasPermission("treatment_medicines.update")]
    public async Task<ActionResult<TreatmentMedicineDto>> Update(long id, TreatmentMedicineRequest request, CancellationToken ct)
        => Ok(await _service.UpdateAsync(id, request, ct));

    [HttpDelete("{id:long}")]
    [HasPermission("treatment_medicines.delete")]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }
}
