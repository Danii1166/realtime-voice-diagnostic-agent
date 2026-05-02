using VoiceDiagnostic.Application.Abstractions;
using VoiceDiagnostic.Application.Models;
using VoiceDiagnostic.Domain.Entities;
using VoiceDiagnostic.Domain.Enums;

namespace VoiceDiagnostic.Application.Services;

public interface IDiagnosticOrchestrator
{
    Task<SessionSnapshot> StartCallAsync(StartCallRequest request, CancellationToken cancellationToken = default);
    Task<UtteranceResult> ProcessUtteranceAsync(Guid sessionId, ProcessUtteranceRequest request, CancellationToken cancellationToken = default);
    Task<AppointmentSlot> BookTechnicianAsync(Guid sessionId, BookTechnicianRequest request, CancellationToken cancellationToken = default);
    Task<PhotoAnalysisResult> AttachPhotoAnalysisAsync(Guid sessionId, AttachPhotoAnalysisRequest request, CancellationToken cancellationToken = default);
    Task<SessionSnapshot?> GetSessionAsync(Guid sessionId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AppointmentSlot>> GetSlotsAsync(CancellationToken cancellationToken = default);
}

public sealed class DiagnosticOrchestrator : IDiagnosticOrchestrator
{
    private readonly ICallSessionStore _sessions;
    private readonly IDiagnosticAgent _agent;
    private readonly ISchedulingService _scheduling;
    private readonly IVisionInspectionService _vision;

    public DiagnosticOrchestrator(
        ICallSessionStore sessions,
        IDiagnosticAgent agent,
        ISchedulingService scheduling,
        IVisionInspectionService vision)
    {
        _sessions = sessions;
        _agent = agent;
        _scheduling = scheduling;
        _vision = vision;
    }

    public async Task<SessionSnapshot> StartCallAsync(StartCallRequest request, CancellationToken cancellationToken = default)
    {
        var session = new CallSession
        {
            CallerLabel = string.IsNullOrWhiteSpace(request.CallerLabel) ? "Guest caller" : request.CallerLabel.Trim(),
            ApplianceHint = request.ApplianceHint?.Trim(),
            State = CallSessionState.Ringing
        };

        session.Turns.Add(new UtteranceTurn
        {
            Speaker = "system",
            Text = "Inbound call connected. Awaiting customer description."
        });

        session.MarkInProgress();
        await _sessions.CreateAsync(session, cancellationToken);

        var greeting = BuildGreeting(session);
        session.Turns.Add(new UtteranceTurn { Speaker = "agent", Text = greeting });
        await _sessions.UpdateAsync(session, cancellationToken);

        return ToSnapshot(session);
    }

    public async Task<UtteranceResult> ProcessUtteranceAsync(
        Guid sessionId,
        ProcessUtteranceRequest request,
        CancellationToken cancellationToken = default)
    {
        var session = await RequireSessionAsync(sessionId, cancellationToken);
        if (session.State is CallSessionState.Resolved or CallSessionState.Escalated)
        {
            throw new InvalidOperationException($"Session {sessionId} is already {session.State}.");
        }

        var text = request.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("Utterance text is required.", nameof(request));
        }

        session.Turns.Add(new UtteranceTurn { Speaker = "caller", Text = text });
        session.MarkInProgress();

        var turn = await _agent.ProcessAsync(session, text, cancellationToken);
        session.Turns.Add(new UtteranceTurn { Speaker = "agent", Text = turn.Reply });
        session.ToolInvocations.AddRange(turn.Tools);

        if (turn.Hypothesis is not null)
        {
            session.Hypotheses.Add(turn.Hypothesis);
        }

        if (turn.Escalate)
        {
            session.Escalate();
        }
        else if (turn.Resolved)
        {
            session.Resolve();
        }

        await _sessions.UpdateAsync(session, cancellationToken);

        return new UtteranceResult(
            session.Id,
            turn.Reply,
            turn.Hypothesis,
            session.State,
            turn.Tools);
    }

    public async Task<AppointmentSlot> BookTechnicianAsync(
        Guid sessionId,
        BookTechnicianRequest request,
        CancellationToken cancellationToken = default)
    {
        var session = await RequireSessionAsync(sessionId, cancellationToken);
        var slot = await _scheduling.BookAsync(request.SlotId, sessionId, request.Notes, cancellationToken);

        session.BookedAppointmentId = slot.Id;
        session.ToolInvocations.Add(new ToolInvocation
        {
            ToolName = "book_technician",
            InputSummary = $"slot={slot.Id}",
            OutputSummary = $"Booked {slot.TechnicianName} at {slot.StartUtc:u}",
            Succeeded = true
        });
        session.Escalate();
        await _sessions.UpdateAsync(session, cancellationToken);
        return slot;
    }

    public async Task<PhotoAnalysisResult> AttachPhotoAnalysisAsync(
        Guid sessionId,
        AttachPhotoAnalysisRequest request,
        CancellationToken cancellationToken = default)
    {
        var session = await RequireSessionAsync(sessionId, cancellationToken);
        var result = await _vision.AnalyzeAsync(sessionId, request.ImageBase64, request.FileName, cancellationToken);

        session.PhotoAnalysisSummary = result.Summary;
        session.ToolInvocations.Add(new ToolInvocation
        {
            ToolName = "vision_inspect",
            InputSummary = request.FileName ?? "uploaded-image",
            OutputSummary = result.Summary,
            Succeeded = true
        });
        session.Touch();
        await _sessions.UpdateAsync(session, cancellationToken);
        return result;
    }

    public async Task<SessionSnapshot?> GetSessionAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var session = await _sessions.GetAsync(sessionId, cancellationToken);
        return session is null ? null : ToSnapshot(session);
    }

    public Task<IReadOnlyList<AppointmentSlot>> GetSlotsAsync(CancellationToken cancellationToken = default)
        => _scheduling.GetAvailableSlotsAsync(cancellationToken: cancellationToken);

    private async Task<CallSession> RequireSessionAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        var session = await _sessions.GetAsync(sessionId, cancellationToken);
        return session ?? throw new KeyNotFoundException($"Session {sessionId} was not found.");
    }

    private static string BuildGreeting(CallSession session)
    {
        var appliance = string.IsNullOrWhiteSpace(session.ApplianceHint)
            ? "your appliance"
            : session.ApplianceHint;
        return $"Hi {session.CallerLabel}, I'm your realtime diagnostic agent. Tell me what is happening with {appliance}.";
    }

    private static SessionSnapshot ToSnapshot(CallSession session) => new(
        session.Id,
        session.State,
        session.CallerLabel,
        session.ApplianceHint,
        session.CreatedAt,
        session.UpdatedAt,
        session.Turns.ToList(),
        session.Hypotheses.ToList(),
        session.ToolInvocations.ToList(),
        session.BookedAppointmentId,
        session.PhotoAnalysisSummary);
}
