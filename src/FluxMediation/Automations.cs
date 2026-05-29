namespace FluxMediation;

/// <summary>
/// Kinds of automations
/// </summary>
[Flags]
public enum Automations : byte
{
    /// <summary>
    /// No automation
    /// </summary>
    None = 0,
    /// <summary>
    /// Notification
    /// </summary>
    Notifications = 1,
    /// <summary>
    /// Command
    /// </summary>
    Commands = 2,
    /// <summary>
    /// Request
    /// </summary>
    Requests = 4,
    /// <summary>
    /// Streams
    /// </summary>
    Streams = 8,
    /// <summary>
    /// All Kinds
    /// </summary>
    All = Notifications | Commands | Requests | Streams,
}
