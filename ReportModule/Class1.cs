using Core;
using Microsoft.Extensions.DependencyInjection;

namespace ReportModule;

public sealed class ReportModule : IModule
{
    public string Name => "Report";

    public IReadOnlyCollection<string> Dependencies =>
        ["Validation"];

    public void RegisterServices(IServiceCollection services)
    {
        services.AddScoped<ReportService>();
    }

    public void Initialize(IServiceProvider provider)
    {
        provider
            .GetRequiredService<ReportService>()
            .Generate();
    }
}

public sealed class ReportService
{
    public void Generate()
    {
        Console.WriteLine("Report generated");
    }
}