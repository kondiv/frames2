using System.Reflection;

namespace Core;

public sealed class ModuleLoader
{
    public IReadOnlyCollection<IModule> Load(string folder)
    {
        if (!Directory.Exists(folder))
            return [];

        var modules = new List<IModule>();

        foreach (var file in Directory.GetFiles(folder, "*.dll"))
        {
            var assembly = Assembly.LoadFrom(file);

            var types = assembly
                .GetTypes()
                .Where(x =>
                    typeof(IModule).IsAssignableFrom(x)
                    && x is { IsAbstract: false, IsInterface: false });

            modules.AddRange(types.Select(type => (IModule)Activator.CreateInstance(type)!));
        }

        return modules;
    }
}