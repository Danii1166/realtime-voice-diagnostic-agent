namespace VoiceDiagnostic.Api.Contracts;

public sealed record StartSessionBody(string? CallerLabel, string? ApplianceHint);

public sealed record PostMessageBody(string Text);

public sealed record BookAppointmentBody(Guid SlotId, string? Notes);

public sealed record PhotoInspectionBody(string ImageBase64, string? FileName);
