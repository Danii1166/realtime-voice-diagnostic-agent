using Microsoft.AspNetCore.SignalR;
using VoiceDiagnostic.Application.Models;
using VoiceDiagnostic.Application.Services;

namespace VoiceDiagnostic.Api.Hubs;

/// <summary>
/// Realtime bridge surface analogous to a Twilio Media Streams ↔ AI agent relay.
/// Hub events mirror a voice media bridge; the console sends text turns locally.
/// </summary>
public sealed class VoiceHub : Hub
{
    private readonly IDiagnosticOrchestrator _orchestrator;

    public VoiceHub(IDiagnosticOrchestrator orchestrator)
    {
        _orchestrator = orchestrator;
    }

    public async Task JoinSession(Guid sessionId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, GroupName(sessionId));
        var snapshot = await _orchestrator.GetSessionAsync(sessionId);
        if (snapshot is not null)
        {
            await Clients.Caller.SendAsync("sessionSnapshot", snapshot);
        }
    }

    public async Task SendUtterance(Guid sessionId, string text)
    {
        var result = await _orchestrator.ProcessUtteranceAsync(sessionId, new ProcessUtteranceRequest(text));
        await Clients.Group(GroupName(sessionId)).SendAsync("utteranceResult", result);

        var snapshot = await _orchestrator.GetSessionAsync(sessionId);
        if (snapshot is not null)
        {
            await Clients.Group(GroupName(sessionId)).SendAsync("sessionSnapshot", snapshot);
        }
    }

    public static string GroupName(Guid sessionId) => $"session:{sessionId:N}";
}
