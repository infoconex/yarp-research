namespace StreamingLab;

// No buffering or ownership transfer; count successful writes to existing stream.
public sealed class ObservedWriteBody(Stream inner,Journal journal,string correlation,string attempt):Stream
{
    private long _written;
    private readonly ProgressTrace _progress=new(journal,"proxy-response-progress",correlation,attempt);
    public override bool CanRead=>false;
    public override bool CanSeek=>false;
    public override bool CanWrite=>inner.CanWrite;
    public override long Length=>throw new NotSupportedException();
    public override long Position{get=>throw new NotSupportedException();set=>throw new NotSupportedException();}
    public override int Read(byte[] b,int o,int c)=>throw new NotSupportedException();
    public override long Seek(long o,SeekOrigin s)=>throw new NotSupportedException();
    public override void SetLength(long v)=>throw new NotSupportedException();
    public override void Flush()=>inner.Flush();
    public override Task FlushAsync(CancellationToken token)=>inner.FlushAsync(token);
    public override void Write(byte[] b,int o,int c){inner.Write(b,o,c);Observe(c);}
    public override Task WriteAsync(byte[] b,int o,int c,CancellationToken token)
        =>WriteAsync(b.AsMemory(o,c),token).AsTask();
    public override async ValueTask WriteAsync(ReadOnlyMemory<byte> bytes,CancellationToken token=default)
    {
        await inner.WriteAsync(bytes,token);Observe(bytes.Length);
    }
    private void Observe(int count)
    {
        if(count<=0)return;
        _written=checked(_written+count);
        if(_written>Bounds.BodyBytes)throw new InvalidDataException("Response exceeds bounded body");
        _progress.Observe(_written);
    }
    public void Complete()
    {
        _progress.Observe(_written,final:true);
        journal.Event("proxy-response-written",correlation,attempt,_written);
    }
}
