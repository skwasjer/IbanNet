namespace TestHelpers;

/// <summary>
/// Marker to disable parallel tests because they set the current registry.
/// </summary>
[CollectionDefinition(nameof(SetsCurrentRegistry), DisableParallelization = true)]
public class SetsCurrentRegistry
{
}