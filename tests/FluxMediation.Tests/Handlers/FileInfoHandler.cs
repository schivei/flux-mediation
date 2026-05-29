using NetMediate;

namespace FluxMediation.Tests.Handlers;

[Injectable(Key = "http-flux")]
internal sealed class FileInfoHandler : IRequestHandler<IAsyncEnumerable<FileInfo>, string[]>
{
    public async ValueTask<string[]> Handle(IAsyncEnumerable<FileInfo> message, CancellationToken cancellationToken = default)
    {
        List<string> files = [];

        await foreach (var filepath in message.Select(ff => ff.FullName))
            files.Add(filepath);

        return [.. files];
    }
}
