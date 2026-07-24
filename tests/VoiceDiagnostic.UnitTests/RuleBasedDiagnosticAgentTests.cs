using Xunit;
using VoiceDiagnostic.Domain.Entities;
using VoiceDiagnostic.Infrastructure.Agents;

namespace VoiceDiagnostic.UnitTests;

public sealed class RuleBasedDiagnosticAgentTests
{
    private readonly RuleBasedDiagnosticAgent _agent = new();

    [Fact]
    public async Task ProcessAsync_WasherNoSpin_ReturnsWasherHypothesis()
    {
        var session = new CallSession { ApplianceHint = "washer" };

        var result = await _agent.ProcessAsync(session, "My washer won't spin on the final cycle");

        Assert.False(result.Escalate);
        Assert.False(result.Resolved);
        Assert.NotNull(result.Hypothesis);
        Assert.Equal("washer", result.Hypothesis!.Appliance);
        Assert.Equal("washer_no_spin", result.Hypothesis.Intent);
        Assert.Contains("spin", result.Reply, StringComparison.OrdinalIgnoreCase);
        Assert.NotEmpty(result.Tools);
    }

    [Fact]
    public async Task ProcessAsync_FridgeNotCooling_FlagsTechnicianPath()
    {
        var session = new CallSession { ApplianceHint = "fridge" };

        var result = await _agent.ProcessAsync(session, "The refrigerator is warm and not cooling");

        Assert.NotNull(result.Hypothesis);
        Assert.Equal("fridge", result.Hypothesis!.Appliance);
        Assert.True(result.Hypothesis.RequiresTechnician);
        Assert.True(result.Hypothesis.Confidence > 0.8);
    }

    [Fact]
    public async Task ProcessAsync_CallerConfirmsResolved_MarksResolved()
    {
        var session = new CallSession();

        var result = await _agent.ProcessAsync(session, "That fixed it, all good now");

        Assert.True(result.Resolved);
        Assert.False(result.Escalate);
        Assert.Null(result.Hypothesis);
        Assert.Contains(result.Tools, t => t.ToolName == "mark_resolved");
    }
}
