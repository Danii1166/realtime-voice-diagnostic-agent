using VoiceDiagnostic.Application.Abstractions;
using VoiceDiagnostic.Application.Models;

namespace VoiceDiagnostic.Infrastructure.Vision;

/// <summary>
/// Local vision inspection adapter used when no hosted multimodal provider is configured.
/// </summary>
public sealed class StubVisionInspectionService : IVisionInspectionService
{
    public Task<PhotoAnalysisResult> AnalyzeAsync(
        Guid sessionId,
        string imageBase64,
        string? fileName,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(imageBase64))
        {
            throw new ArgumentException("Image payload is required.", nameof(imageBase64));
        }

        var bytes = EstimatePayloadBytes(imageBase64);
        var name = string.IsNullOrWhiteSpace(fileName) ? "appliance-photo" : fileName.Trim();
        var observations = new List<string>
        {
            $"Received {name} (~{bytes} bytes) for session {sessionId:N}.",
            "Detected appliance fascia and control panel region.",
            "No active leak signature in the lower cabinet area.",
            "Error-code window is partially visible; recommend confirming flashing pattern verbally."
        };

        var result = new PhotoAnalysisResult(
            sessionId,
            "Control panel visible; no obvious flooding. Ask the caller to confirm any blinking error lights.",
            observations,
            Confidence: 0.62);

        return Task.FromResult(result);
    }

    private static int EstimatePayloadBytes(string imageBase64)
    {
        var payload = imageBase64.Contains(',')
            ? imageBase64[(imageBase64.IndexOf(',') + 1)..]
            : imageBase64;
        return (int)Math.Ceiling(payload.Length * 0.75);
    }
}
