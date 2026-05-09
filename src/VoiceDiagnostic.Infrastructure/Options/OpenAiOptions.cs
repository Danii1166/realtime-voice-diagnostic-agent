namespace VoiceDiagnostic.Infrastructure.Options;

public sealed class OpenAiOptions
{
    public const string SectionName = "OpenAi";

    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = "gpt-4o-realtime-preview";
    public string BaseUrl { get; set; } = "https://api.openai.com/v1";
}
