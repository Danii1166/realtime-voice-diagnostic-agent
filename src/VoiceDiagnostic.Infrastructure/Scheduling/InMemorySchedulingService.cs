using System.Collections.Concurrent;
using VoiceDiagnostic.Application.Abstractions;
using VoiceDiagnostic.Domain.Entities;

namespace VoiceDiagnostic.Infrastructure.Scheduling;

public sealed class InMemorySchedulingService : ISchedulingService
{
    private readonly ConcurrentDictionary<Guid, AppointmentSlot> _slots;

    public InMemorySchedulingService()
    {
        var start = DateTimeOffset.UtcNow.Date.AddDays(1).AddHours(14);
        var seed = new[]
        {
            CreateSlot(start, "Alex Rivera", "Metro North"),
            CreateSlot(start.AddHours(3), "Jordan Lee", "Metro South"),
            CreateSlot(start.AddDays(1).AddHours(2), "Sam Okonkwo", "Metro East"),
            CreateSlot(start.AddDays(2), "Casey Nguyen", "Metro West")
        };

        _slots = new ConcurrentDictionary<Guid, AppointmentSlot>(seed.Select(s => new KeyValuePair<Guid, AppointmentSlot>(s.Id, s)));
    }

    public Task<IReadOnlyList<AppointmentSlot>> GetAvailableSlotsAsync(
        DateTimeOffset? fromUtc = null,
        CancellationToken cancellationToken = default)
    {
        var threshold = fromUtc ?? DateTimeOffset.UtcNow;
        IReadOnlyList<AppointmentSlot> available = _slots.Values
            .Where(s => !s.IsBooked && s.StartUtc >= threshold)
            .OrderBy(s => s.StartUtc)
            .ToList();
        return Task.FromResult(available);
    }

    public Task<AppointmentSlot> BookAsync(
        Guid slotId,
        Guid sessionId,
        string? notes,
        CancellationToken cancellationToken = default)
    {
        if (!_slots.TryGetValue(slotId, out var slot))
        {
            throw new KeyNotFoundException($"Appointment slot {slotId} was not found.");
        }

        if (slot.IsBooked)
        {
            throw new InvalidOperationException($"Appointment slot {slotId} is already booked.");
        }

        slot.IsBooked = true;
        slot.SessionId = sessionId;
        return Task.FromResult(slot);
    }

    private static AppointmentSlot CreateSlot(DateTimeOffset startUtc, string technician, string region) => new()
    {
        StartUtc = startUtc,
        EndUtc = startUtc.AddHours(2),
        TechnicianName = technician,
        Region = region
    };
}
