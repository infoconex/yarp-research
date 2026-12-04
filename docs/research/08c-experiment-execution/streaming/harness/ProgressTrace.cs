using System.Diagnostics;

namespace StreamingLab;

// Sample actual cumulative bytes at most once per second and include terminal
// count. A missing progress interval is not inferred from the configured rate.
public sealed class ProgressTrace(Journal journal,string phase,string correlation,string attempt)
{
    private long _lastTicks=-1,_lastBytes=-1;
    public void Observe(long count,bool final=false)
    {
        if(count<_lastBytes)throw new InvalidDataException("Nonmonotonic progress");
        long now=Stopwatch.GetTimestamp();
        if(_lastTicks<0||final||now-_lastTicks>=Stopwatch.Frequency)
        {
            if(count!=_lastBytes)
                journal.Event(phase,correlation,attempt,count);
            _lastTicks=now;_lastBytes=count;
        }
    }
}
