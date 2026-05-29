namespace FluxMediation;

/// <summary>
/// Stream mode define when automate a stream, how to handle the result
/// </summary>
public enum StreamMode : byte
{
    /// <summary>
    /// Iterate on IAsyncEnumerable<>
    /// </summary>
    EachItem = 0,
    /// <summary>
    /// Dispatch the IAsyncEnumerable<>
    /// </summary>
    BatchItems = 1,
    /// <summary>
    /// Iteration and Batch
    /// </summary>
    Both = 2,
}
