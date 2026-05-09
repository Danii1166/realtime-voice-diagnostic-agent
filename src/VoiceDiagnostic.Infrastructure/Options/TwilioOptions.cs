namespace VoiceDiagnostic.Infrastructure.Options;

public sealed class TwilioOptions
{
    public const string SectionName = "Twilio";

    public string AccountSid { get; set; } = string.Empty;
    public string AuthToken { get; set; } = string.Empty;
    public string VoiceWebhookUrl { get; set; } = string.Empty;
    public string FromNumber { get; set; } = string.Empty;
}
