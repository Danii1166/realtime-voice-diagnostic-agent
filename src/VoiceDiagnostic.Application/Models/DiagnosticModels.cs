using VoiceDiagnostic.Domain.Entities;
using VoiceDiagnostic.Domain.Enums;

namespace VoiceDiagnostic.Application.Models;

public sealed record StartCallRequest(string? CallerLabel, string? ApplianceHint);

public sealed record ProcessUtteranceRequest(string Text);

public sealed record BookTechnicianRequest(Guid SlotId, string? Notes);

public sealed record AttachPhotoAnalysisRequest(string ImageBase64, string? FileName);

public sealed record UtteranceResult(
    Guid SessionId,
    string AgentReply,
    DiagnosisHypothesis? Hypothesis,
    CallSessionState State,
    IReadOnlyList<ToolInvocation> RecentTools);

public sealed record PhotoAnalysisResult(
    Guid SessionId,
    string Summary,
    IReadOnlyList<string> Observations,
    double Confidence);

public sealed record SessionSnapshot(
    Guid Id,
    CallSessionState State,
    string? CallerLabel,
    string? ApplianceHint,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    IReadOnlyList<UtteranceTurn> Turns,
    IReadOnlyList<DiagnosisHypothesis> Hypotheses,
    IReadOnlyList<ToolInvocation> ToolInvocations,
    Guid? BookedAppointmentId,
    string? PhotoAnalysisSummary);
