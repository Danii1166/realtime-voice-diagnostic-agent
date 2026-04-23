using VoiceDiagnostic.Domain.Entities;

namespace VoiceDiagnostic.Application.Abstractions;

public interface ISchedulingService
{
    Task<IReadOnlyList<AppointmentSlot>> GetAvailableSlotsAsync(
        DateTimeOffset? fromUtc = null,
        CancellationToken cancellationToken = default);

    Task<AppointmentSlot> BookAsync(
        Guid slotId,
        Guid sessionId,
        string? notes,
        CancellationToken cancellationToken = default);
}
