namespace VoiceDiagnostic.Domain.Entities;

public sealed class AppointmentSlot
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required DateTimeOffset StartUtc { get; init; }
    public required DateTimeOffset EndUtc { get; init; }
    public required string TechnicianName { get; init; }
    public string? Region { get; init; }
    public bool IsBooked { get; set; }
    public Guid? SessionId { get; set; }
}
