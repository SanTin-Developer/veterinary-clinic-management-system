using Microsoft.AspNetCore.Mvc;
using VeterinaryClinicManagementSystem.DTOs;
using VeterinaryClinicManagementSystem.Security;
using VeterinaryClinicManagementSystem.Services;

namespace VeterinaryClinicManagementSystem.Controllers;

[ApiController]
[Route("api/medicines")]
public class MedicinesController : ControllerBase
{
    private readonly IMedicineService _service;

    public MedicinesController(IMedicineService service)
    {
        _service = service;
    }

    [HttpGet]
    [HasPermission("medicines.view")]
    public async Task<ActionResult<IReadOnlyList<MedicineDto>>> GetAll(CancellationToken ct)
        => Ok(await _service.GetAllAsync(ct));

    [HttpGet("{id:long}")]
    [HasPermission("medicines.view")]
    public async Task<ActionResult<MedicineDto>> GetById(long id, CancellationToken ct)
        => Ok(await _service.GetByIdAsync(id, ct));

    [HttpPost]
    [HasPermission("medicines.create")]
    public async Task<ActionResult<MedicineDto>> Create(MedicineRequest request, CancellationToken ct)
    {
        var created = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.MedicineId }, created);
    }

    [HttpPut("{id:long}")]
    [HasPermission("medicines.update")]
    public async Task<ActionResult<MedicineDto>> Update(long id, MedicineRequest request, CancellationToken ct)
        => Ok(await _service.UpdateAsync(id, request, ct));

    [HttpDelete("{id:long}")]
    [HasPermission("medicines.delete")]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }
}
