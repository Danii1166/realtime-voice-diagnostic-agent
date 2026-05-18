using System.Collections.Concurrent;
using VoiceDiagnostic.Application.Abstractions;
using VoiceDiagnostic.Domain.Entities;

namespace VoiceDiagnostic.Infrastructure.Stores;

public sealed class InMemoryCallSessionStore : ICallSessionStore
{
    private readonly ConcurrentDictionary<Guid, CallSession> _sessions = new();

    public Task<CallSession> CreateAsync(CallSession session, CancellationToken cancellationToken = default)
    {
        if (!_sessions.TryAdd(session.Id, session))
        {
            throw new InvalidOperationException($"Session {session.Id} already exists.");
        }

        return Task.FromResult(session);
    }

    public Task<CallSession?> GetAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        _sessions.TryGetValue(sessionId, out var session);
        return Task.FromResult(session);
    }

    public Task<CallSession> UpdateAsync(CallSession session, CancellationToken cancellationToken = default)
    {
        _sessions[session.Id] = session;
        return Task.FromResult(session);
    }

    public Task<IReadOnlyList<CallSession>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CallSession> list = _sessions.Values
            .OrderByDescending(s => s.CreatedAt)
            .ToList();
        return Task.FromResult(list);
    }
}
