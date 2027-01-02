using Microsoft.AspNetCore.Mvc;
using VeterinaryClinicManagementSystem.DTOs;
using VeterinaryClinicManagementSystem.Security;
using VeterinaryClinicManagementSystem.Services;

namespace VeterinaryClinicManagementSystem.Controllers;

[ApiController]
[Route("api/veterinarians")]
public class VeterinariansController : ControllerBase
{
    private readonly IVeterinarianService _service;

    public VeterinariansController(IVeterinarianService service)
    {
        _service = service;
    }

    [HttpGet]
    [HasPermission("veterinarians.view")]
    public async Task<ActionResult<IReadOnlyList<VeterinarianDto>>> GetAll(CancellationToken ct)
        => Ok(await _service.GetAllAsync(ct));

    [HttpGet("{id:long}")]
    [HasPermission("veterinarians.view")]
    public async Task<ActionResult<VeterinarianDto>> GetById(long id, CancellationToken ct)
        => Ok(await _service.GetByIdAsync(id, ct));

    [HttpPost]
    [HasPermission("veterinarians.create")]
    public async Task<ActionResult<VeterinarianDto>> Create(VeterinarianRequest request, CancellationToken ct)
    {
        var created = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.VeterinarianId }, created);
    }

    [HttpPut("{id:long}")]
    [HasPermission("veterinarians.update")]
    public async Task<ActionResult<VeterinarianDto>> Update(long id, VeterinarianRequest request, CancellationToken ct)
        => Ok(await _service.UpdateAsync(id, request, ct));

    [HttpDelete("{id:long}")]
    [HasPermission("veterinarians.delete")]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }
}
