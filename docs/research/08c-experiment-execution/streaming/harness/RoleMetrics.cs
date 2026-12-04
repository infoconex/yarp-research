using System.Diagnostics;
using System.Globalization;
using System.Net.NetworkInformation;

namespace StreamingLab;

public sealed record RoleLimit(string CpuMax, long MemoryBytes, int Pids);

// One sampler per role, using the role's own cgroup namespace (v2). Host pressure,
// aggregate limits, evidence limits and container inspection need host/controller.
public static class RoleMetrics
{
    private const string Cgroup = "/sys/fs/cgroup";
    private static string Read(string name) => File.ReadAllText(Path.Combine(Cgroup, name)).Trim();
    private static long Number(string name) => long.Parse(Read(name), CultureInfo.InvariantCulture);
    private static Dictionary<string, long> Counters(string name) =>
        Read(name).Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .ToDictionary(x => x[0], x => long.Parse(x[1], CultureInfo.InvariantCulture), StringComparer.Ordinal);

    public static void Verify(RoleLimit expected)
    {
        if (Read("cpu.max") != expected.CpuMax || Number("memory.max") != expected.MemoryBytes ||
            Number("memory.swap.max") != 0 || Number("pids.max") != expected.Pids)
            throw new InvalidDataException("Effective cgroup limits differ from approved role");
    }

    public static async Task SampleAsync(string path, RoleLimit expected,
        Func<int> activeStreams, Func<long> generatorLagTicks,
        Func<int> queueHighWater, CancellationToken token)
    {
        Verify(expected);
        using var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.Read);
        using var output = new StreamWriter(file);
        await output.WriteLineAsync("utc,ticks,frequency,rss_bytes,gc_heap_bytes,gc_allocated_bytes,gc0,gc1,gc2,memory_current,memory_peak,memory_max_events,oom,oom_kill,swap_current,cpu_usage_usec,cpu_throttled_usec,cpu_throttled_periods,pids_current,tcp_connections,active_streams,queue_high_water,generator_lag_ticks");
        using var process = Process.GetCurrentProcess();
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));
        do
        {
            token.ThrowIfCancellationRequested();
            process.Refresh();
            var memory = Counters("memory.events");
            var cpu = Counters("cpu.stat");
            long swap = Number("memory.swap.current");
            int active = activeStreams();
            var values = new object[]
            {
                DateTimeOffset.UtcNow.ToString("o"), Stopwatch.GetTimestamp(), Stopwatch.Frequency,
                process.WorkingSet64, GC.GetGCMemoryInfo().HeapSizeBytes, GC.GetTotalAllocatedBytes(false),
                GC.CollectionCount(0), GC.CollectionCount(1), GC.CollectionCount(2),
                Number("memory.current"), Number("memory.peak"), memory["max"], memory["oom"],
                memory["oom_kill"], swap, cpu["usage_usec"], cpu["throttled_usec"], cpu["nr_throttled"],
                Number("pids.current"), IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpConnections().Length,
                active, queueHighWater(), generatorLagTicks()
            };
            await output.WriteLineAsync(string.Join(",", values.Select(v =>
                Convert.ToString(v, CultureInfo.InvariantCulture))));
            await output.FlushAsync(token);
            if (memory["oom"] != 0 || memory["oom_kill"] != 0 ||
                memory.GetValueOrDefault("oom_group_kill") != 0 || swap != 0 || active is < 0 or > 4)
                throw new InvalidOperationException("Resource safety invariant violated");
        }
        while (await timer.WaitForNextTickAsync(token));
    }
}
