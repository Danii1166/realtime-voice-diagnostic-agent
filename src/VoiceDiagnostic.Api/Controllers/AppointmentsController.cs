using Microsoft.AspNetCore.Mvc;
using VoiceDiagnostic.Application.Services;
using VoiceDiagnostic.Domain.Entities;

namespace VoiceDiagnostic.Api.Controllers;

[ApiController]
[Route("api/appointments")]
public sealed class AppointmentsController : ControllerBase
{
    private readonly IDiagnosticOrchestrator _orchestrator;

    public AppointmentsController(IDiagnosticOrchestrator orchestrator)
    {
        _orchestrator = orchestrator;
    }

    [HttpGet("slots")]
    public async Task<ActionResult<IReadOnlyList<AppointmentSlot>>> GetSlots(CancellationToken cancellationToken)
    {
        var slots = await _orchestrator.GetSlotsAsync(cancellationToken);
        return Ok(slots);
    }
}
