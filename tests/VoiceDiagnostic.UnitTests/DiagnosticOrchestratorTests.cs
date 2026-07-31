using Xunit;
using VoiceDiagnostic.Application.Models;
using VoiceDiagnostic.Application.Services;
using VoiceDiagnostic.Domain.Enums;
using VoiceDiagnostic.Infrastructure.Agents;
using VoiceDiagnostic.Infrastructure.Scheduling;
using VoiceDiagnostic.Infrastructure.Stores;
using VoiceDiagnostic.Infrastructure.Vision;

namespace VoiceDiagnostic.UnitTests;

public sealed class DiagnosticOrchestratorTests
{
    [Fact]
    public async Task StartCall_ThenProcessUtterance_UpdatesSessionState()
    {
        var orchestrator = CreateOrchestrator();

        var session = await orchestrator.StartCallAsync(new StartCallRequest("Jordan", "dishwasher"));
        Assert.Equal(CallSessionState.InProgress, session.State);
        Assert.Contains(session.Turns, t => t.Speaker == "agent");

        var turn = await orchestrator.ProcessUtteranceAsync(
            session.Id,
            new ProcessUtteranceRequest("My dishwasher is not draining and has standing water"));

        Assert.Equal(session.Id, turn.SessionId);
        Assert.NotNull(turn.Hypothesis);
        Assert.Equal("dishwasher", turn.Hypothesis!.Appliance);

        var refreshed = await orchestrator.GetSessionAsync(session.Id);
        Assert.NotNull(refreshed);
        Assert.True(refreshed!.Turns.Count >= 3);
        Assert.NotEmpty(refreshed.Hypotheses);
    }

    [Fact]
    public async Task BookTechnician_EscalatesSessionAndReservesSlot()
    {
        var orchestrator = CreateOrchestrator();
        var session = await orchestrator.StartCallAsync(new StartCallRequest("Casey", "washer"));
        var slots = await orchestrator.GetSlotsAsync();
        var slot = Assert.Single(slots.Take(1));

        var booked = await orchestrator.BookTechnicianAsync(
            session.Id,
            new BookTechnicianRequest(slot.Id, "Front-load washer leak"));

        Assert.True(booked.IsBooked);
        Assert.Equal(session.Id, booked.SessionId);

        var refreshed = await orchestrator.GetSessionAsync(session.Id);
        Assert.Equal(CallSessionState.Escalated, refreshed!.State);
        Assert.Equal(booked.Id, refreshed.BookedAppointmentId);
    }

    private static DiagnosticOrchestrator CreateOrchestrator() => new(
        new InMemoryCallSessionStore(),
        new RuleBasedDiagnosticAgent(),
        new InMemorySchedulingService(),
        new StubVisionInspectionService());
}
