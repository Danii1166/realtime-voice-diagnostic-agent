using VoiceDiagnostic.Domain.Entities;

namespace VoiceDiagnostic.Application.Abstractions;

public interface IDiagnosticAgent
{
    Task<AgentTurnResult> ProcessAsync(
        CallSession session,
        string utterance,
        CancellationToken cancellationToken = default);
}

public sealed record AgentTurnResult(
    string Reply,
    DiagnosisHypothesis? Hypothesis,
    IReadOnlyList<ToolInvocation> Tools,
    bool Escalate,
    bool Resolved);
