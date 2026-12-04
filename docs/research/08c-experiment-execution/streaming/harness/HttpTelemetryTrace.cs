using System.Diagnostics.Tracing;

namespace StreamingLab;

// Source evidence: dotnet/runtime v10.0.15 HttpTelemetry.cs events 7-14;
// HttpConnection.SendAsync and Http2Connection header send call RequestHeadersStart
// per actual HTTP transport attempt. Record event identities and connection IDs,
// never URI, headers, exception message or payload. Qualification must verify
// actual event-to-correlation binding; a logical handler send is not wire proof.
public sealed class HttpTelemetryTrace : EventListener
{
    private sealed record Correlation(string Id,string Attempt);
    private static readonly AsyncLocal<Correlation?> Current=new();
    private Journal? _journal;
    private int _missing,_failures;

    public HttpTelemetryTrace(Journal journal)
    {
        _journal=journal;
    }
    public static IDisposable Bind(string correlation,string attempt)
    {
        var prior=Current.Value;Current.Value=new(correlation,attempt);
        return new Restore(prior);
    }
    private sealed class Restore(Correlation? prior):IDisposable
    {
        public void Dispose()=>Current.Value=prior;
    }
    protected override void OnEventSourceCreated(EventSource source)
    {
        if(source.Name=="System.Net.Http")EnableEvents(source,EventLevel.Informational);
    }
    protected override void OnEventWritten(EventWrittenEventArgs e)
    {
        if(_journal is not Journal journal||e.EventSource.Name!="System.Net.Http")return;
        try
        {
            string? phase=e.EventId switch
            {
                4=>"http-connection-established",5=>"http-connection-closed",
                7=>"http-request-headers-start",8=>"http-request-headers-stop",
                9=>"http-request-content-start",10=>"http-request-content-stop",
                11=>"http-response-headers-start",12=>"http-response-headers-stop",
                13=>"http-response-content-start",14=>"http-response-content-stop",
                _=>null
            };
            if(phase is null)return;
            var scope=Current.Value;
            bool connection=e.EventId is 4 or 5;
            if(!connection&&scope is null)
            {
                Interlocked.Increment(ref _missing);
                journal.Event("http-unbound-event",detail:phase);
                return;
            }
            long value=e.EventId switch
            {
                4 or 5=>Convert.ToInt64(e.Payload![2],System.Globalization.CultureInfo.InvariantCulture),
                7 or 10 or 12=>Convert.ToInt64(e.Payload![0],System.Globalization.CultureInfo.InvariantCulture),
                _=>0
            };
            journal.Event(phase,scope?.Id??"",scope?.Attempt??"",value);
        }
        catch{Interlocked.Increment(ref _failures);}
    }
    public void Verify()
    {
        if(Volatile.Read(ref _missing)!=0||Volatile.Read(ref _failures)!=0)
            throw new InvalidDataException("Unbound or failed HTTP transport telemetry");
    }
}
