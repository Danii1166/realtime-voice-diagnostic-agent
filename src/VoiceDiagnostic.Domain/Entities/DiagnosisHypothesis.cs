namespace VoiceDiagnostic.Domain.Entities;

public sealed class DiagnosisHypothesis
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Appliance { get; init; }
    public required string Intent { get; init; }
    public required string Summary { get; set; }
    public double Confidence { get; set; }
    public IReadOnlyList<string> RecommendedSteps { get; set; } = Array.Empty<string>();
    public bool RequiresTechnician { get; set; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
}
