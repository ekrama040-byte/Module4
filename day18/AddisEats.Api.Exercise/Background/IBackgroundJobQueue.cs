using System.Threading.Channels;

namespace AddisEats.Api.Background;

public interface IBackgroundJobQueue
{
    ValueTask EnqueueAsync(object job, CancellationToken ct = default);
    IAsyncEnumerable<object> DequeueAllAsync(CancellationToken ct = default);
}

public class BoundedBackgroundJobQueue : IBackgroundJobQueue
{
    private readonly Channel<object> _channel;

    public BoundedBackgroundJobQueue(int capacity = 100)
    {
        var options = new BoundedChannelOptions(capacity)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = true,
            SingleWriter = false
        };
        _channel = Channel.CreateBounded<object>(options);
    }

    public ValueTask EnqueueAsync(object job, CancellationToken ct = default) =>
        _channel.Writer.WriteAsync(job, ct);

    public IAsyncEnumerable<object> DequeueAllAsync(CancellationToken ct = default) =>
        _channel.Reader.ReadAllAsync(ct);
}