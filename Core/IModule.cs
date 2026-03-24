using Microsoft.Extensions.DependencyInjection;

namespace Core;

public interface IModule
{
    string Name { get; }
    
    IReadOnlyCollection<string> Dependencies { get; }

    void RegisterServices(IServiceCollection services);
    
    void Initialize(IServiceProvider serviceProvider);
}