namespace AddisEats.Api.Services;

public interface IRequestCounter
{
    int Increment();
    int Value { get; }
}

// Step A (broken under concurrency):
public class UnsafeRequestCounter : IRequestCounter
{
    private int _count;
    public int Increment()
    {
        var current = _count;
        Thread.SpinWait(500); // Widens the race window
        _count = current + 1;
        return _count;
    }
    public int Value => _count;
}

// Step B (thread-safe fix):
public class SafeRequestCounter : IRequestCounter
{
    private int _count;
    public int Increment() => Interlocked.Increment(ref _count);
    public int Value => Volatile.Read(ref _count);
}