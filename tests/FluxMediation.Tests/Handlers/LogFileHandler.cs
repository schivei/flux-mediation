using Microsoft.Extensions.Logging;
using NetMediate;

namespace FluxMediation.Tests.Handlers;

[Injectable(Key = "http-flux")]
internal sealed class LogFileHandler : INotificationHandler<FileInfo>
{
    [Inject] internal required ILogger<LogFileHandler> Logger { get; init; }

    public Task Handle(FileInfo message, CancellationToken cancellationToken = default)
    {
        if (Logger.IsEnabled(LogLevel.Information))
            Logger.LogInformation("The file '{Filename}' was listed.", message.Name);

        return Task.CompletedTask;
    }
}
