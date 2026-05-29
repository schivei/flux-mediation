using NetMediate;
using System.Runtime.CompilerServices;

namespace FluxMediation.Tests.Handlers;

[Injectable(Key = "http-flux")]
internal sealed class DirectoryInfoHandler : IStreamHandler<DirectoryInfo, FileInfo>
{
    public async IAsyncEnumerable<FileInfo> Handle(DirectoryInfo message, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        await Task.Yield();

        foreach (var file in message.GetFiles())
            yield return file;
    }
}
