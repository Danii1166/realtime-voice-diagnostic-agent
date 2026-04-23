using VoiceDiagnostic.Domain.Entities;

namespace VoiceDiagnostic.Application.Abstractions;

public interface ICallSessionStore
{
    Task<CallSession> CreateAsync(CallSession session, CancellationToken cancellationToken = default);
    Task<CallSession?> GetAsync(Guid sessionId, CancellationToken cancellationToken = default);
    Task<CallSession> UpdateAsync(CallSession session, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CallSession>> ListAsync(CancellationToken cancellationToken = default);
}
