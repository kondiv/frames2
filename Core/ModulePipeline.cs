using Microsoft.Extensions.DependencyInjection;

namespace Core;
public sealed class ModulePipeline
{
    public IServiceProvider Run(
        IReadOnlyList<IModule> modules)
    {
        Console.WriteLine("Startup modules:");

        foreach (var module in modules)
            Console.WriteLine($" -> {module.Name}");

        var services =
            new ServiceCollection();

        foreach (var module in modules)
        {
            Console.WriteLine(
                $"Registering {module.Name}");
            module.RegisterServices(services);
        }

        var provider =
            services.BuildServiceProvider();

        foreach (var module in modules)
        {
            Console.WriteLine(
                $"Initializing {module.Name}");
            module.Initialize(provider);
        }

        Console.WriteLine(
            "Application started successfully");

        return provider;
    }
}