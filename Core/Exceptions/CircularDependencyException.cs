namespace Core.Exceptions;

public class CircularDependencyException(string chain) : Exception($"Circular dependency detected: {chain}");