namespace VoiceDiagnostic.Domain.Entities;

public sealed class ToolInvocation
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string ToolName { get; init; }
    public required string InputSummary { get; init; }
    public string? OutputSummary { get; set; }
    public bool Succeeded { get; set; }
    public DateTimeOffset InvokedAt { get; init; } = DateTimeOffset.UtcNow;
}
