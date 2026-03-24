using Core;
using Microsoft.Extensions.DependencyInjection;

namespace LoggingModule;

public sealed class LoggingModule : IModule
{
    public string Name => "Logging";

    public IReadOnlyCollection<string> Dependencies => [];

    public void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton<Logger>();
    }

    public void Initialize(IServiceProvider provider)
    {
        provider
            .GetRequiredService<Logger>()
            .Log("Logging initialized");
    }
}

public sealed class Logger
{
    public void Log(string message)
    {
        Console.WriteLine(message);
    }
}