namespace StreamingLab;

// Application-level filesystem observation; host independently verifies
// read-only root/state/control, no writable IPC and bounded writable mounts.
// Unexpected file activity or notification overflow invalidates observation.
public sealed class NoSpoolGuard:IDisposable
{
    private readonly string _evidence,_role;
    private readonly FileSystemWatcher _tempWatcher,_evidenceWatcher;
    private int _invalid;
    public NoSpoolGuard(string evidence,string role)
    {
        _evidence=evidence;_role=role;
        if(Environment.GetEnvironmentVariable("DOTNET_EnableDiagnostics")!="0")
            throw new InvalidDataException("Diagnostics socket profile mismatch");
        _tempWatcher=Watch("/tmp",false);
        _evidenceWatcher=Watch(evidence,true);
        Scan();
    }
    private bool Allowed(string name)=>name is "events.jsonl" or "metrics.csv"||
        _role=="generator"&&(name=="oracles.json"||
            System.Text.RegularExpressions.Regex.IsMatch(name,@"\Abatch-[1-9][0-9]*\.json\z"));
    private void Scan()
    {
        if(Directory.EnumerateFileSystemEntries("/tmp").Any())Interlocked.Exchange(ref _invalid,1);
        foreach(var file in Directory.EnumerateFileSystemEntries(_evidence))
            if(!Allowed(Path.GetFileName(file))||Directory.Exists(file)||new FileInfo(file).LinkTarget is not null)
                Interlocked.Exchange(ref _invalid,1);
    }
    private FileSystemWatcher Watch(string path,bool allowEvidence)
    {
        var w=new FileSystemWatcher(path){IncludeSubdirectories=true,
            NotifyFilter=NotifyFilters.FileName|NotifyFilters.DirectoryName|NotifyFilters.Size|NotifyFilters.LastWrite,
            InternalBufferSize=16384};
        void Check(string? name)
        {
            if(!allowEvidence||name is null||!Allowed(name))Interlocked.Exchange(ref _invalid,1);
        }
        w.Created+=(_,e)=>Check(e.Name);w.Changed+=(_,e)=>Check(e.Name);
        w.Deleted+=(_,e)=>Interlocked.Exchange(ref _invalid,1);
        w.Renamed+=(_,e)=>Interlocked.Exchange(ref _invalid,1);
        w.Error+=(_,e)=>Interlocked.Exchange(ref _invalid,1);
        w.EnableRaisingEvents=true;return w;
    }
    public void Verify(Journal journal)
    {
        Scan();
        if(Volatile.Read(ref _invalid)!=0)
            throw new InvalidDataException("Unexpected writable filesystem activity");
        journal.Event("no-spool-observed",detail:"bounded-writable-mount-monitor");
    }
    public void Dispose(){_tempWatcher.Dispose();_evidenceWatcher.Dispose();}
}
