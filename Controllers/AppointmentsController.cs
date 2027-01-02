using Microsoft.AspNetCore.Mvc;
using VeterinaryClinicManagementSystem.DTOs;
using VeterinaryClinicManagementSystem.Security;
using VeterinaryClinicManagementSystem.Services;

namespace VeterinaryClinicManagementSystem.Controllers;

[ApiController]
[Route("api/appointments")]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _service;

    public AppointmentsController(IAppointmentService service)
    {
        _service = service;
    }

    [HttpGet]
    [HasPermission("appointments.view")]
    public async Task<ActionResult<IReadOnlyList<AppointmentDto>>> GetAll(CancellationToken ct)
        => Ok(await _service.GetAllAsync(ct));

    [HttpGet("{id:long}")]
    [HasPermission("appointments.view")]
    public async Task<ActionResult<AppointmentDto>> GetById(long id, CancellationToken ct)
        => Ok(await _service.GetByIdAsync(id, ct));

    [HttpPost]
    [HasPermission("appointments.create")]
    public async Task<ActionResult<AppointmentDto>> Create(AppointmentRequest request, CancellationToken ct)
    {
        var created = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.AppointmentId }, created);
    }

    [HttpPut("{id:long}")]
    [HasPermission("appointments.update")]
    public async Task<ActionResult<AppointmentDto>> Update(long id, AppointmentRequest request, CancellationToken ct)
        => Ok(await _service.UpdateAsync(id, request, ct));

    [HttpDelete("{id:long}")]
    [HasPermission("appointments.delete")]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }
}
