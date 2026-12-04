using System.Text.Json;
using System.Text.RegularExpressions;

namespace StreamingLab;

public sealed record RoleSignal(string Run,string Trial,string Role,string Boot,
    string Action,string? Correlation);

// Control files are published only after controller observes matching role boot
// and required phase events. Per-run read-only mounts to data roles. No sleep-only
// assertions and no acceptance of a stale boot's start/stop/abort.
public static class RoleSignals
{
    private static string Label(string value)
    {
        if(!Regex.IsMatch(value,@"\A[A-Za-z0-9._-]{1,96}\z")||value is "." or "..")
            throw new InvalidDataException("Invalid control identity");
        return value;
    }
    public static string FileName(RoleSignal expected)
    {
        if(expected.Action is not ("start" or "stop" or "abort" or "batch" or "clock") ||
            (expected.Action is "abort" or "batch")!=(expected.Correlation is not null))
            throw new InvalidDataException("Invalid control action");
        return string.Join(".",new[]{Label(expected.Run),Label(expected.Trial),
            Label(expected.Role),Label(expected.Boot),Label(expected.Action),
            expected.Correlation is null?"global":Label(expected.Correlation)})+".json";
    }

    public static async Task WaitAsync(string directory,RoleSignal expected,CancellationToken token)
    {
        string path=Path.Combine(directory,FileName(expected));
        while(true)
        {
            token.ThrowIfCancellationRequested();
            if(File.Exists(path))
            {
                var info=new FileInfo(path);
                if(info.LinkTarget is not null||info.Length is <2 or >2048)
                    throw new InvalidDataException("Invalid role signal");
                using var stream=File.OpenRead(path);
                var actual=await JsonSerializer.DeserializeAsync<RoleSignal>(stream,cancellationToken:token);
                if(actual!=expected)throw new InvalidDataException("Stale or unmatched role signal");
                return;
            }
            await Task.Delay(10,token);
        }
    }

    public static void Publish(string directory,RoleSignal signal)
    {
        string path=Path.Combine(directory,FileName(signal));
        string tmp=path+".partial";
        using(var file=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None))
        {
            JsonSerializer.Serialize(file,signal);
            file.Flush(true);
        }
        File.Move(tmp,path,overwrite:false);
    }
}
