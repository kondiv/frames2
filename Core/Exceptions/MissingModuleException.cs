namespace Core.Exceptions;

public sealed class MissingModuleException(string module) : Exception($"Required module {module} was not found.");