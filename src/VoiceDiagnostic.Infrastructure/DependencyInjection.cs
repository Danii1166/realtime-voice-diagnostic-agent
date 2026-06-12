using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VoiceDiagnostic.Application.Abstractions;
using VoiceDiagnostic.Infrastructure.Agents;
using VoiceDiagnostic.Infrastructure.Options;
using VoiceDiagnostic.Infrastructure.Scheduling;
using VoiceDiagnostic.Infrastructure.Stores;
using VoiceDiagnostic.Infrastructure.Vision;

namespace VoiceDiagnostic.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<OpenAiOptions>(configuration.GetSection(OpenAiOptions.SectionName));
        services.Configure<TwilioOptions>(configuration.GetSection(TwilioOptions.SectionName));

        services.AddSingleton<ICallSessionStore, InMemoryCallSessionStore>();
        services.AddSingleton<ISchedulingService, InMemorySchedulingService>();
        services.AddSingleton<IVisionInspectionService, StubVisionInspectionService>();
        services.AddSingleton<IDiagnosticAgent, RuleBasedDiagnosticAgent>();

        return services;
    }
}
