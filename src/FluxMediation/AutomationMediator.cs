using NetMediate;

namespace FluxMediation;

[DecoratorFor<IMediator>]
internal sealed class AutomationMediator : IMediator
{
    [Inject] internal required IMediator Mediator { get; init; }

    public void Notifies<TMessage>(IEnumerable<TMessage> messages) where TMessage : notnull
    {
        throw new NotImplementedException();
    }

    public void Notifies<TMessage>(object? key, IEnumerable<TMessage> messages) where TMessage : notnull
    {
        throw new NotImplementedException();
    }

    public void Notify<TMessage>(TMessage message) where TMessage : notnull
    {
        throw new NotImplementedException();
    }

    public void Notify<TMessage>(object? key, TMessage message) where TMessage : notnull
    {
        throw new NotImplementedException();
    }

    public ValueTask ParallelSends<TMessage>(IEnumerable<TMessage> messages, CancellationToken cancellationToken = default) where TMessage : notnull
    {
        throw new NotImplementedException();
    }

    public ValueTask ParallelSends<TMessage>(object? key, IEnumerable<TMessage> messages, CancellationToken cancellationToken = default) where TMessage : notnull
    {
        throw new NotImplementedException();
    }

    public ValueTask<TResponse> Request<TMessage, TResponse>(TMessage message, CancellationToken cancellationToken = default) where TMessage : notnull
    {
        throw new NotImplementedException();
    }

    public ValueTask<TResponse> Request<TMessage, TResponse>(object? key, TMessage message, CancellationToken cancellationToken = default) where TMessage : notnull
    {
        throw new NotImplementedException();
    }

    public IAsyncEnumerable<TResponse> RequestStream<TMessage, TResponse>(TMessage message, CancellationToken cancellationToken = default) where TMessage : notnull
    {
        throw new NotImplementedException();
    }

    public IAsyncEnumerable<TResponse> RequestStream<TMessage, TResponse>(object? key, TMessage message, CancellationToken cancellationToken = default) where TMessage : notnull
    {
        throw new NotImplementedException();
    }

    public ValueTask Send<TMessage>(TMessage message, CancellationToken cancellationToken = default) where TMessage : notnull
    {
        throw new NotImplementedException();
    }

    public ValueTask Send<TMessage>(object? key, TMessage message, CancellationToken cancellationToken = default) where TMessage : notnull
    {
        throw new NotImplementedException();
    }

    public ValueTask Sends<TMessage>(IEnumerable<TMessage> messages, CancellationToken cancellationToken = default) where TMessage : notnull
    {
        throw new NotImplementedException();
    }

    public ValueTask Sends<TMessage>(object? key, IEnumerable<TMessage> messages, CancellationToken cancellationToken = default) where TMessage : notnull
    {
        throw new NotImplementedException();
    }
}
