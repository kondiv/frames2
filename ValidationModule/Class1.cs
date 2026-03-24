using Core;
using Microsoft.Extensions.DependencyInjection;

namespace ValidationModule;

public sealed class ValidationModule : IModule
{
    public string Name => "Validation";

    public IReadOnlyCollection<string> Dependencies =>
        ["Logging"];

    public void RegisterServices(IServiceCollection services)
    {
        services.AddTransient<Validator>();
    }

    public void Initialize(IServiceProvider provider)
    {
        provider
            .GetRequiredService<Validator>()
            .Validate();
    }
}

public sealed class Validator
{
    public void Validate()
    {
        Console.WriteLine("Validation complete");
    }
}