using Microsoft.AspNetCore.Http;
using NetMediate;

namespace FluxMediation.Tests.Handlers;

[Injectable(Key = "http-flux")]
internal sealed class HttpRequestHandler : IRequestHandler<HttpRequest, DirectoryInfo>
{
    public async ValueTask<DirectoryInfo> Handle(HttpRequest message, CancellationToken cancellationToken = default)
    {
        return message.Query.TryGetValue("directory", out var values) && !string.IsNullOrWhiteSpace(values) ?
            new DirectoryInfo(values.ToString()) :
            throw new ArgumentException("The directory query parameter was invalid!", nameof(message));
    }
}
