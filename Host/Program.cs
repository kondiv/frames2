using Core;

var modulesPath = Path.Combine(
        Directory.GetCurrentDirectory(),
        "Host/modules");

var loader = new ModuleLoader();

var modules = loader.Load(modulesPath);

var resolver = new ModuleDependencyResolver();

var ordered = resolver.Resolve(modules);

var pipeline = new ModulePipeline();

pipeline.Run(ordered);