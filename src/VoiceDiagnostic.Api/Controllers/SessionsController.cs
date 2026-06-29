using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using VoiceDiagnostic.Api.Contracts;
using VoiceDiagnostic.Api.Hubs;
using VoiceDiagnostic.Application.Models;
using VoiceDiagnostic.Application.Services;

namespace VoiceDiagnostic.Api.Controllers;

[ApiController]
[Route("api/sessions")]
public sealed class SessionsController : ControllerBase
{
    private readonly IDiagnosticOrchestrator _orchestrator;
    private readonly IHubContext<VoiceHub> _hub;

    public SessionsController(IDiagnosticOrchestrator orchestrator, IHubContext<VoiceHub> hub)
    {
        _orchestrator = orchestrator;
        _hub = hub;
    }

    [HttpPost]
    public async Task<ActionResult<SessionSnapshot>> Start([FromBody] StartSessionBody body, CancellationToken cancellationToken)
    {
        var snapshot = await _orchestrator.StartCallAsync(
            new StartCallRequest(body.CallerLabel, body.ApplianceHint),
            cancellationToken);
        return CreatedAtAction(nameof(Get), new { sessionId = snapshot.Id }, snapshot);
    }

    [HttpGet("{sessionId:guid}")]
    public async Task<ActionResult<SessionSnapshot>> Get(Guid sessionId, CancellationToken cancellationToken)
    {
        var snapshot = await _orchestrator.GetSessionAsync(sessionId, cancellationToken);
        return snapshot is null ? NotFound() : Ok(snapshot);
    }

    [HttpPost("{sessionId:guid}/messages")]
    public async Task<ActionResult<UtteranceResult>> PostMessage(
        Guid sessionId,
        [FromBody] PostMessageBody body,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _orchestrator.ProcessUtteranceAsync(
                sessionId,
                new ProcessUtteranceRequest(body.Text),
                cancellationToken);

            await _hub.Clients.Group(VoiceHub.GroupName(sessionId)).SendAsync("utteranceResult", result, cancellationToken);
            var snapshot = await _orchestrator.GetSessionAsync(sessionId, cancellationToken);
            if (snapshot is not null)
            {
                await _hub.Clients.Group(VoiceHub.GroupName(sessionId)).SendAsync("sessionSnapshot", snapshot, cancellationToken);
            }

            return Ok(result);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{sessionId:guid}/appointments")]
    public async Task<IActionResult> BookAppointment(
        Guid sessionId,
        [FromBody] BookAppointmentBody body,
        CancellationToken cancellationToken)
    {
        try
        {
            var slot = await _orchestrator.BookTechnicianAsync(
                sessionId,
                new BookTechnicianRequest(body.SlotId, body.Notes),
                cancellationToken);

            var snapshot = await _orchestrator.GetSessionAsync(sessionId, cancellationToken);
            if (snapshot is not null)
            {
                await _hub.Clients.Group(VoiceHub.GroupName(sessionId)).SendAsync("sessionSnapshot", snapshot, cancellationToken);
            }

            return Ok(slot);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    [HttpPost("{sessionId:guid}/photos")]
    public async Task<ActionResult<PhotoAnalysisResult>> AttachPhoto(
        Guid sessionId,
        [FromBody] PhotoInspectionBody body,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _orchestrator.AttachPhotoAnalysisAsync(
                sessionId,
                new AttachPhotoAnalysisRequest(body.ImageBase64, body.FileName),
                cancellationToken);

            var snapshot = await _orchestrator.GetSessionAsync(sessionId, cancellationToken);
            if (snapshot is not null)
            {
                await _hub.Clients.Group(VoiceHub.GroupName(sessionId)).SendAsync("sessionSnapshot", snapshot, cancellationToken);
                await _hub.Clients.Group(VoiceHub.GroupName(sessionId)).SendAsync("photoAnalysis", result, cancellationToken);
            }

            return Ok(result);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
