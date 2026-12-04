using Microsoft.Extensions.Logging;

namespace StreamingLab;

// Only pinned structured Kestrel event identities and generated connection IDs.
// Do not format or retain messages, exception text, headers, addresses or payload.
public sealed class KestrelEvidence(Journal journal):ILoggerProvider
{
    public static string SafeConnectionId(string id)
    {
        if(id.Length is <1 or >80||id.Any(c=>!char.IsAsciiLetterOrDigit(c)&&c is not ('-' or '_')))
            throw new InvalidDataException("Unexpected synthetic connection identifier");
        return id;
    }
    public static void Configure(ILoggingBuilder logging,Journal journal)
    {
        logging.ClearProviders();
        logging.SetMinimumLevel(LogLevel.Debug);
        logging.AddProvider(new KestrelEvidence(journal));
    }
    public ILogger CreateLogger(string category)=>new Trace(category,journal);
    public void Dispose(){}
    private sealed class Trace(string category,Journal journal):ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState:notnull=>null;
        public bool IsEnabled(LogLevel level)=>level>=LogLevel.Debug&&
            category.StartsWith("Microsoft.AspNetCore.Server.Kestrel",StringComparison.Ordinal);
        public void Log<TState>(LogLevel level,EventId id,TState state,Exception? exception,Func<TState,Exception?,string> formatter)
        {
            if(!IsEnabled(level))return;
            string? kind=(id.Id,id.Name) switch
            {
                (17,"ConnectionBadRequest")=>"kestrel-bad-request",
                (29,"Http2ConnectionError")=>"kestrel-h2-connection-error",
                (30,"Http2StreamError")=>"kestrel-h2-stream-error",
                (31,"HPackDecodingError")=>"kestrel-hpack-error",
                (27,"RequestBodyMinimumDataRateNotSatisfied")=>"kestrel-request-rate",
                (28,"ResponseMinimumDataRateNotSatisfied")=>"kestrel-response-rate",
                _=>null
            };
            if(kind is null)return;
            if(state is not IEnumerable<KeyValuePair<string,object?>> fields)
                throw new InvalidDataException("Missing Kestrel structured fields");
            string? connection=fields.FirstOrDefault(x=>x.Key=="ConnectionId").Value as string;
            if(connection is null)throw new InvalidDataException("Missing structured connection identity");
            journal.Event(kind,bytes:id.Id,detail:SafeConnectionId(connection));
        }
    }
}
