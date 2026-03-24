using Core.Exceptions;

namespace Core;

public sealed class ModuleDependencyResolver
{
    public IReadOnlyList<IModule> Resolve(IEnumerable<IModule> modules)
    {
        var enumerable = modules as IModule[] ?? modules.ToArray();
        
        var dict = enumerable.ToDictionary(x => x.Name);

        var result = new List<IModule>();

        var visited = new HashSet<string>();

        var visiting = new Stack<string>();

        foreach (var module in enumerable)
        {
            Visit(module);
        }

        return result;

        void Visit(IModule module)
        {
            if (visited.Contains(module.Name))
                return;

            if (visiting.Contains(module.Name))
            {
                var chain = string.Join(" -> ", visiting.Reverse());
                throw new CircularDependencyException(chain);
            }

            visiting.Push(module.Name);

            foreach (var dependency in module.Dependencies)
            {
                if (!dict.TryGetValue(dependency, out var value))
                    throw new MissingModuleException(dependency);

                Visit(value);
            }

            visiting.Pop();

            visited.Add(module.Name);

            result.Add(module);
        }
    }
}