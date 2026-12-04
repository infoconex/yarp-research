namespace StreamingLab;

// No application queue is introduced on the data plane. Generator barrier
// waiters are counted explicitly; role occupancy is observed, not inferred
// from the configured number of slots.
public sealed class RoleCounters
{
    private int _active, _peak, _queued, _queuePeak;
    private long _lag;
    public int Active => Volatile.Read(ref _active);
    public int Peak => Volatile.Read(ref _peak);
    public int QueuePeak => Volatile.Read(ref _queuePeak);
    public long MaxLagTicks => Interlocked.Read(ref _lag);

    private static void Max(ref int cell,int value)
    {
        int old;
        do { old=Volatile.Read(ref cell); if(old>=value)return; }
        while(Interlocked.CompareExchange(ref cell,value,old)!=old);
    }

    public IDisposable Enter()
    {
        int n=Interlocked.Increment(ref _active);
        Max(ref _peak,n);
        if(n>4)
        {
            Interlocked.Decrement(ref _active);
            throw new InvalidOperationException("More than four live role requests");
        }
        return new Lease(()=>Interlocked.Decrement(ref _active));
    }

    public IDisposable Queue()
    {
        int n=Interlocked.Increment(ref _queued);
        Max(ref _queuePeak,n);
        if(n>4)
        {
            Interlocked.Decrement(ref _queued);
            throw new InvalidOperationException("Generator barrier overflow");
        }
        return new Lease(()=>Interlocked.Decrement(ref _queued));
    }

    public void Lag(long ticks)
    {
        if(ticks<0)throw new InvalidDataException("Negative generator lag");
        long old;
        do {old=Interlocked.Read(ref _lag);if(old>=ticks)return;}
        while(Interlocked.CompareExchange(ref _lag,ticks,old)!=old);
    }

    private sealed class Lease(Action release) : IDisposable
    {
        private Action? _release=release;
        public void Dispose()=>Interlocked.Exchange(ref _release,null)?.Invoke();
    }
}
