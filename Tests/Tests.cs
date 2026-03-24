using Core;
using Core.Exceptions;
using Microsoft.Extensions.DependencyInjection;

namespace Tests;

public class Tests
{
    class TestModule(
        string name,
        params string[] deps
    ) : IModule
    {
        public string Name => name;

        public IReadOnlyCollection<string> Dependencies => deps;

        public void RegisterServices(
            IServiceCollection services
        ) { }

        public void Initialize(
            IServiceProvider provider
        ) { }
    }

    [Fact]
    public void CorrectOrder()
    {
        var modules = new IModule[]
        {
            new TestModule("A"),
            new TestModule("B","A"),
            new TestModule("C","B")
        };

        var resolver =
            new ModuleDependencyResolver();

        var result =
            resolver.Resolve(modules);

        Assert.Equal("A", result[0].Name);
    }
    
    [Fact]
    public void MissingDependencyThrows()
    {
        var modules = new IModule[]
        {
            new TestModule("A","X")
        };

        var resolver =
            new ModuleDependencyResolver();

        Assert.Throws<MissingModuleException>(
            () => resolver.Resolve(modules)
        );
    }
    
    [Fact]
    public void CycleThrows()
    {
        var modules = new IModule[]
        {
            new TestModule("A","B"),
            new TestModule("B","A")
        };

        var resolver =
            new ModuleDependencyResolver();

        Assert.Throws<CircularDependencyException>(
            () => resolver.Resolve(modules)
        );
    }
    
    [Fact]
    public void SingletonLifetimeWorks()
    {
        var services =
            new ServiceCollection();

        services.AddSingleton<object>();

        var provider =
            services.BuildServiceProvider();

        var a =
            provider.GetRequiredService<object>();

        var b =
            provider.GetRequiredService<object>();

        Assert.Equal(a, b);
    }
}