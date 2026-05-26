using VoiceDiagnostic.Application.Abstractions;
using VoiceDiagnostic.Domain.Entities;

namespace VoiceDiagnostic.Infrastructure.Agents;

/// <summary>
/// Rule-based diagnostic agent that implements the tool-calling loop used by the voice bridge.
/// </summary>
public sealed class RuleBasedDiagnosticAgent : IDiagnosticAgent
{
    private static readonly string[] ResolvePhrases =
    [
        "that fixed it", "it's working", "problem solved", "all good", "resolved"
    ];

    private static readonly string[] EscalatePhrases =
    [
        "send a tech", "book a technician", "need a technician", "escalate", "still broken"
    ];

    public Task<AgentTurnResult> ProcessAsync(
        CallSession session,
        string utterance,
        CancellationToken cancellationToken = default)
    {
        var text = utterance.Trim().ToLowerInvariant();
        var tools = new List<ToolInvocation>();

        if (ResolvePhrases.Any(p => text.Contains(p, StringComparison.Ordinal)))
        {
            tools.Add(Tool("mark_resolved", utterance, "Caller confirmed issue resolved."));
            return Task.FromResult(new AgentTurnResult(
                "Glad that worked. I'm closing this session as resolved. Call back anytime if the symptom returns.",
                Hypothesis: null,
                tools,
                Escalate: false,
                Resolved: true));
        }

        if (EscalatePhrases.Any(p => text.Contains(p, StringComparison.Ordinal)))
        {
            tools.Add(Tool("prepare_escalation", utterance, "Escalation path selected."));
            var hypothesis = new DiagnosisHypothesis
            {
                Appliance = InferAppliance(session, text),
                Intent = "technician_dispatch",
                Summary = "Caller requested on-site technician support.",
                Confidence = 0.9,
                RecommendedSteps = ["Confirm address and access window", "Book the next available technician slot"],
                RequiresTechnician = true
            };
            return Task.FromResult(new AgentTurnResult(
                "Understood. I can book a technician from the available windows in the scheduling panel.",
                hypothesis,
                tools,
                Escalate: true,
                Resolved: false));
        }

        var intent = MatchIntent(text, session.ApplianceHint);
        tools.Add(Tool("intent_classifier", utterance, $"{intent.Appliance}:{intent.Name}"));
        tools.Add(Tool("knowledge_lookup", intent.Name, intent.Summary));

        var hypothesisResult = new DiagnosisHypothesis
        {
            Appliance = intent.Appliance,
            Intent = intent.Name,
            Summary = intent.Summary,
            Confidence = intent.Confidence,
            RecommendedSteps = intent.Steps,
            RequiresTechnician = intent.RequiresTechnician
        };

        var reply = intent.RequiresTechnician
            ? $"{intent.Reply} If self-checks fail, we should escalate to a technician."
            : intent.Reply;

        return Task.FromResult(new AgentTurnResult(
            reply,
            hypothesisResult,
            tools,
            Escalate: false,
            Resolved: false));
    }

    private static IntentMatch MatchIntent(string text, string? applianceHint)
    {
        // Dishwasher before washer: "dishwasher" contains the substring "washer".
        if (IsDishwasher(text, applianceHint))
        {
            if (ContainsAny(text, "not draining", "standing water", "won't drain"))
            {
                return Dishwasher(
                    "dishwasher_not_draining",
                    0.89,
                    "Dishwasher is retaining standing water.",
                    "Clear the filter basket and check the air gap or garbage disposal knockout plug if recently installed.",
                    ["Remove and rinse the tub filter", "Run disposal briefly", "Inspect drain hose high loop"],
                    requiresTechnician: false);
            }

            if (ContainsAny(text, "not cleaning", "dirty", "residue", "spots"))
            {
                return Dishwasher(
                    "dishwasher_poor_clean",
                    0.81,
                    "Dishwasher is leaving residue on dishes.",
                    "Confirm spray arms spin freely and detergent is fresh. Avoid overloading the lower rack.",
                    ["Spin both spray arms by hand", "Clean the filter", "Use a rinse-aid and hot water cycle"],
                    requiresTechnician: false);
            }

            if (ContainsAny(text, "leaking", "leak", "puddle"))
            {
                return Dishwasher(
                    "dishwasher_leak",
                    0.85,
                    "Dishwasher leak at the door or base.",
                    "Inspect the door gasket for food debris and confirm the unit is level front-to-back.",
                    ["Wipe and reseat the door gasket", "Check leveling legs", "Run a short rinse while watching the toe-kick"],
                    requiresTechnician: true);
            }

            return Dishwasher(
                "dishwasher_general",
                0.7,
                "General dishwasher troubleshooting.",
                "Is the machine failing to drain, clean, or seal? That choice drives the next checks.",
                ["Describe the cycle stage that fails", "Note any error lights", "Confirm water supply valve is open"],
                requiresTechnician: false);
        }

        if (IsWasher(text, applianceHint))
        {
            if (ContainsAny(text, "won't spin", "not spinning", "no spin"))
            {
                return Washer(
                    "washer_no_spin",
                    0.86,
                    "Washer drum is not spinning under load.",
                    "Let's check the lid switch and redistribution. Pause the cycle, redistribute the load, then restart spin.",
                    ["Confirm lid closes firmly", "Redistribute clothes evenly", "Run a spin-only cycle"],
                    requiresTechnician: false);
            }

            if (ContainsAny(text, "leaking", "leak", "water on floor"))
            {
                return Washer(
                    "washer_leak",
                    0.88,
                    "Washer is leaking water onto the floor.",
                    "Inspect the inlet hose connections and detergent drawer for oversudsing. Tighten fittings and wipe standing water.",
                    ["Check cold/hot inlet hose clamps", "Inspect drain hose for kinks", "Run a rinse with less detergent"],
                    requiresTechnician: true);
            }

            if (ContainsAny(text, "error code", "beeping", " ue ", " oe ", "flashing"))
            {
                return Washer(
                    "washer_error_code",
                    0.8,
                    "Washer is reporting an error or alert tone.",
                    "Note the flashing code, then power-cycle for 60 seconds. Share the code so we can map the next step.",
                    ["Photograph the display", "Unplug for 60 seconds", "Retry a drain/spin cycle"],
                    requiresTechnician: false);
            }

            return Washer(
                "washer_general",
                0.7,
                "General washing machine troubleshooting.",
                "Describe whether the washer fills, drains, or spins. That tells us which subsystem to inspect first.",
                ["Confirm power and water supply", "Describe the last successful cycle", "Share any display indicators"],
                requiresTechnician: false);
        }

        if (ContainsAny(text, "fridge", "refrigerator", "freezer") || HintIs(applianceHint, "fridge"))
        {
            if (ContainsAny(text, "not cooling", "warm", "not cold", "temperature"))
            {
                return Fridge(
                    "fridge_not_cooling",
                    0.87,
                    "Refrigerator is not maintaining cold temperature.",
                    "Verify the setpoint is at or below 37°F, clear vents of food blockage, and listen for compressor run.",
                    ["Check temperature setpoint", "Clear blocked air vents", "Confirm condenser coils are not heavily dusted"],
                    requiresTechnician: true);
            }

            if (ContainsAny(text, "ice maker", "no ice", "ice"))
            {
                return Fridge(
                    "fridge_ice_maker",
                    0.82,
                    "Ice maker is underperforming.",
                    "Confirm the ice maker switch is on and the fill tube is not frozen. Empty the bin and force a harvest cycle if available.",
                    ["Toggle ice maker arm/switch", "Check water filter age", "Inspect fill tube for ice blockage"],
                    requiresTechnician: false);
            }

            if (ContainsAny(text, "noise", "loud", "buzz", "hum"))
            {
                return Fridge(
                    "fridge_noise",
                    0.78,
                    "Unusual refrigerator noise reported.",
                    "Level the unit and ensure it has rear clearance. A rhythmic buzz often points to a failing evaporator fan.",
                    ["Confirm the fridge is level", "Pull unit forward 2 inches for airflow", "Note whether noise stops when door opens"],
                    requiresTechnician: true);
            }

            return Fridge(
                "fridge_general",
                0.68,
                "General refrigerator troubleshooting.",
                "Tell me if the issue is cooling, ice production, or unusual noise so I can narrow the diagnostic path.",
                ["Share model family if known", "Describe when the symptom started", "Note any recent power outages"],
                requiresTechnician: false);
        }

        return new IntentMatch(
            "unknown",
            "clarify_appliance",
            0.45,
            "Need appliance context before diagnosing.",
            "I can help with washers, refrigerators, and dishwashers. Which appliance is acting up, and what is the main symptom?",
            ["Name the appliance", "Describe the primary symptom", "Share any error indicators"],
            RequiresTechnician: false);
    }

    private static bool IsDishwasher(string text, string? applianceHint) =>
        ContainsAny(text, "dishwasher", "dishes") || HintIs(applianceHint, "dishwasher");

    private static bool IsWasher(string text, string? applianceHint) =>
        ContainsAny(text, "washing machine", "laundry") ||
        (text.Contains("washer", StringComparison.Ordinal) && !text.Contains("dishwasher", StringComparison.Ordinal)) ||
        (HintIs(applianceHint, "washer") && !HintIs(applianceHint, "dishwasher"));

    private static string InferAppliance(CallSession session, string text)
    {
        if (ContainsAny(text, "washer", "washing")) return "washer";
        if (ContainsAny(text, "fridge", "refrigerator", "freezer")) return "fridge";
        if (ContainsAny(text, "dishwasher")) return "dishwasher";
        if (!string.IsNullOrWhiteSpace(session.ApplianceHint)) return session.ApplianceHint!.Trim().ToLowerInvariant();
        return "unknown";
    }

    private static bool HintIs(string? hint, string value) =>
        !string.IsNullOrWhiteSpace(hint) &&
        hint.Contains(value, StringComparison.OrdinalIgnoreCase);

    private static bool ContainsAny(string text, params string[] needles) =>
        needles.Any(n => text.Contains(n, StringComparison.Ordinal));

    private static ToolInvocation Tool(string name, string input, string output) => new()
    {
        ToolName = name,
        InputSummary = Truncate(input),
        OutputSummary = Truncate(output),
        Succeeded = true
    };

    private static string Truncate(string value) =>
        value.Length <= 160 ? value : value[..157] + "...";

    private static IntentMatch Washer(string name, double confidence, string summary, string reply, string[] steps, bool requiresTechnician) =>
        new("washer", name, confidence, summary, reply, steps, requiresTechnician);

    private static IntentMatch Fridge(string name, double confidence, string summary, string reply, string[] steps, bool requiresTechnician) =>
        new("fridge", name, confidence, summary, reply, steps, requiresTechnician);

    private static IntentMatch Dishwasher(string name, double confidence, string summary, string reply, string[] steps, bool requiresTechnician) =>
        new("dishwasher", name, confidence, summary, reply, steps, requiresTechnician);

    private sealed record IntentMatch(
        string Appliance,
        string Name,
        double Confidence,
        string Summary,
        string Reply,
        IReadOnlyList<string> Steps,
        bool RequiresTechnician);
}
