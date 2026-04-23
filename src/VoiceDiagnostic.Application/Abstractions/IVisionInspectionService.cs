using VoiceDiagnostic.Application.Models;

namespace VoiceDiagnostic.Application.Abstractions;

public interface IVisionInspectionService
{
    Task<PhotoAnalysisResult> AnalyzeAsync(
        Guid sessionId,
        string imageBase64,
        string? fileName,
        CancellationToken cancellationToken = default);
}
