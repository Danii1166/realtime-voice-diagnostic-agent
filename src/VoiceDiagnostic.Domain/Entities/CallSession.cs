using VoiceDiagnostic.Domain.Enums;

namespace VoiceDiagnostic.Domain.Entities;

public sealed class CallSession
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public CallSessionState State { get; set; } = CallSessionState.Ringing;
    public string? CallerLabel { get; set; }
    public string? ApplianceHint { get; set; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    public List<UtteranceTurn> Turns { get; } = [];
    public List<DiagnosisHypothesis> Hypotheses { get; } = [];
    public List<ToolInvocation> ToolInvocations { get; } = [];
    public Guid? BookedAppointmentId { get; set; }
    public string? PhotoAnalysisSummary { get; set; }

    public void MarkInProgress()
    {
        State = CallSessionState.InProgress;
        Touch();
    }

    public void Resolve()
    {
        State = CallSessionState.Resolved;
        Touch();
    }

    public void Escalate()
    {
        State = CallSessionState.Escalated;
        Touch();
    }

    public void Touch() => UpdatedAt = DateTimeOffset.UtcNow;
}

public sealed class UtteranceTurn
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Speaker { get; init; }
    public required string Text { get; init; }
    public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.UtcNow;
}
