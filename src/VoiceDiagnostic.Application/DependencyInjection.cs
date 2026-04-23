using Microsoft.Extensions.DependencyInjection;
using VoiceDiagnostic.Application.Services;

namespace VoiceDiagnostic.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IDiagnosticOrchestrator, DiagnosticOrchestrator>();
        return services;
    }
}
