// Test-only cases, compiled in the original upstream friend test assembly.
#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;
using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.Forwarder;
using Yarp.ReverseProxy.Health;
using Yarp.ReverseProxy.Model;
using Yarp.Research.PassiveHealth;

namespace Yarp.ReverseProxy.Health.Tests;

public sealed class CommunityPassiveHealthCases
{
    private static readonly TimeSpan Gate = TimeSpan.FromSeconds(5);
    private static readonly DestinationHealth U = DestinationHealth.Unhealthy;
    private static readonly DestinationHealth H = DestinationHealth.Healthy;
    private static readonly DestinationHealth N = DestinationHealth.Unknown;
    private sealed class Fixture : IDisposable
    {
        public readonly Trace Trace = new();
        public readonly RecordedClock Clock;
        public readonly DestinationHealthUpdater Updater;
        public readonly DestinationState A = new("a");
        public readonly DestinationState B = new("b");
        public readonly ClusterState C;
        private readonly Recorder _recorder;
        private readonly HttpMessageInvoker _invoker = new(new HttpClientHandler());
        private readonly Logger _logger;
        public Fixture()
        {
            Clock = new RecordedClock(Trace);
            _logger = new Logger(Trace);
            _recorder = new Recorder(Trace);
            Updater = new DestinationHealthUpdater(Clock, _recorder, _logger);
            A.Health.Passive = H;
            C = Cluster("C", 10, A, B);
        }
        public ClusterState Cluster(string id, double period, params DestinationState[] destinations)
        {
            var c = new ClusterState(id, new ClusterModel(new ClusterConfig
            {
                ClusterId = id, HealthCheck = new HealthCheckConfig
                {
                    AvailableDestinationsPolicy = HealthCheckConstants.AvailableDestinations.HealthyAndUnknown,
                    Passive = new PassiveHealthCheckConfig { Enabled = true, ReactivationPeriod = TimeSpan.FromSeconds(period) },
                    Active = new ActiveHealthCheckConfig { Enabled = false }
                }
            }, _invoker));
            foreach (var d in destinations) c.Destinations.TryAdd(d.DestinationId, d);
            c.DestinationsState = new ClusterDestinationsState(destinations, destinations);
            return c;
        }
        public int Resets => _logger.Resets;
        public int Updates => _recorder.Updates;
        public async Task Set(double time, DestinationHealth health, double period = 10, ClusterState? c = null, DestinationState? d = null)
        {
            Clock.Advance(time);
            c ??= C; d ??= B;
            Trace.Event("transition-request", new { time, cluster = c.ClusterId, destination = d.DestinationId, health = health.ToString(), period });
            await Updater.SetPassiveAsync(c, d, health, TimeSpan.FromSeconds(period)).WaitAsync(Gate);
            Trace.Event("transition-committed", new { time, cluster = c.ClusterId, destination = d.DestinationId,
                health = d.Health.Passive.ToString(), available = c.DestinationsState.AvailableDestinations.Select(x => x.DestinationId).ToArray() });
            Trace.Check("transition committed " + c.ClusterId + "." + d.DestinationId + " " + health, d.Health.Passive == health, control: true);
        }
        public void At(double t, bool fire = false) { Clock.Advance(t); if (fire) Clock.FireDue(); }
        public void State(string label, DestinationHealth expected, bool control = false, DestinationState? d = null, ClusterState? c = null)
        {
            d ??= B; c ??= C;
            var eligible = c.DestinationsState.AvailableDestinations.Contains(d);
            Trace.Check(label, d.Health.Passive == expected && eligible == (expected != U),
                new { time = Clock.Now, state = d.Health.Passive.ToString(), eligible, expected = expected.ToString(), resets = Resets }, control);
        }
        public void Armed(string label, double deadline, bool control = false)
            => Trace.Check(label, Clock.ArmedAt(deadline).Length == 1, new { deadline, timers = Clock.ArmedAt(deadline) }, control);
        public void Count(string label, int count) => Trace.Check(label, Resets == count, new { expected = count, observed = Resets });
        public void Finish() { Trace.Event("scenario-completed", new { failures = Trace.Failures.ToArray() }); Assert.True(Trace.Failures.Count == 0, string.Join("; ", Trace.Failures)); }
        public void Dispose() { Updater.Dispose(); _invoker.Dispose(); }
    }
    private sealed class Recorder : IClusterDestinationsUpdater
    {
        private readonly Trace _trace;
        private readonly ClusterDestinationsUpdater _actual = new(new IAvailableDestinationsPolicy[]
        { new HealthyAndUnknownDestinationsPolicy(), new HealthyOrPanicDestinationsPolicy() });
        private int _updates;
        public int Updates => Volatile.Read(ref _updates);
        public Recorder(Trace trace) => _trace = trace;
        public void UpdateAllDestinations(ClusterState cluster) => _actual.UpdateAllDestinations(cluster);
        public void UpdateAvailableDestinations(ClusterState cluster)
        {
            _actual.UpdateAvailableDestinations(cluster);
            Interlocked.Increment(ref _updates);
            _trace.Event("availability", new { cluster = cluster.ClusterId,
                all = cluster.DestinationsState.AllDestinations.Select(d => d.DestinationId).ToArray(),
                available = cluster.DestinationsState.AvailableDestinations.Select(d => d.DestinationId).ToArray() });
        }
    }
    private sealed class Logger : ILogger<DestinationHealthUpdater>
    {
        private readonly Trace _trace;
        private int _resets;
        public Logger(Trace trace) => _trace = trace;
        public int Resets => Volatile.Read(ref _resets);
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel level) => true;
        public void Log<TState>(LogLevel level, EventId id, TState state, Exception? error, Func<TState, Exception?, string> formatter)
        {
            string message = formatter(state, error);
            if (message.Contains("is reset to 'Unknown", StringComparison.Ordinal)) Interlocked.Increment(ref _resets);
            _trace.Event("product-log", new { id = id.Id, name = id.Name, message });
        }
    }

    [Fact]
    public void QualificationIdentity()
    {
        var trace = new Trace();
        var product = typeof(IDestinationHealthUpdater).Assembly;
        trace.Event("identity", new { runtime = Environment.Version.ToString(), core = typeof(object).Assembly.Location,
            aspnet = typeof(DefaultHttpContext).Assembly.Location, product = product.Location,
            informational = product.GetCustomAttributes(typeof(System.Reflection.AssemblyInformationalVersionAttribute), false)
                .Cast<System.Reflection.AssemblyInformationalVersionAttribute>().Single().InformationalVersion });
    }

    [Fact]
    public async Task PH01()
    {
        using var f = new Fixture();
        await f.Set(0, U); f.Armed("initial deadline", 10, true);
        f.At(9.999); f.State("before first deadline", U, true);
        f.At(10); Action queued = f.Clock.Queue(0);
        int updates = f.Updates;
        queued(); f.State("first reset", N, true); f.Count("one reset", 1);
        f.Trace.Check("one availability recompute", f.Updates == updates + 1);
        f.At(11); queued(); f.State("duplicate callback inert", N); f.Count("no extra reset", 1);
        f.Trace.Check("no duplicate recompute", f.Updates == updates + 1);
        f.Finish();
    }

    [Fact]
    public async Task PH02()
    {
        using var f = new Fixture();
        await f.Set(0, U); f.Armed("first due", 10, true);
        await f.Set(4, H); await f.Set(6, U);
        f.Armed("replacement due", 16);
        f.At(10, true); f.State("old deadline cannot reset latest U", U);
        f.At(15.999); f.State("latest deadline minus 1 ms", U);
        f.At(16, true); f.State("latest deadline reset", N);
        f.Count("one reset in timeline", 1); f.Finish();
    }

    [Fact]
    public async Task PH03()
    {
        using var f = new Fixture();
        await f.Set(0, U); f.Armed("first due", 10, true);
        await f.Set(4, H); await f.Set(6, U); await f.Set(8, H); await f.Set(9, U);
        f.Armed("latest due", 19);
        f.At(10, true); f.State("first retired deadline", U);
        f.At(16, true); f.State("second retired deadline", U);
        f.At(18.999); f.State("before latest deadline", U);
        f.At(19, true); f.State("latest reset", N); f.Count("one reset", 1);
        f.Finish();
    }

    [Fact]
    public async Task PH04()
    {
        using var f = new Fixture();
        await f.Set(0, U); f.Armed("initial deadline", 10, true);
        await f.Set(4, U, 30);
        f.Trace.Check("same state creates no new timer", f.Clock.Count == 1);
        f.Armed("deadline not extended", 10);
        f.At(10, true); f.State("original deadline", N); f.Count("single reset", 1);
        using var h = new Fixture();
        await h.Set(0, H); await h.Set(4, H);
        h.Trace.Check("healthy repeat no timer", h.Clock.Count == 0);
        f.Finish(); h.Finish();
    }

    [Fact]
    public void PH05()
    {
        var trace = new Trace(); var clock = new RecordedClock(trace); var actions = new List<string>();
        using var scheduler = new EntityActionScheduler<string>(k => { actions.Add(k); trace.Event("action", new { k, time = clock.Now }); return Task.CompletedTask; }, true, true, clock);
        scheduler.ScheduleEntity("K", TimeSpan.FromSeconds(10));
        trace.Check("original deadline", clock.ArmedAt(10).Length == 1, control: true);
        clock.Advance(10); Action queued = clock.Queue(0);
        scheduler.UnscheduleEntity("K"); scheduler.ScheduleEntity("K", TimeSpan.FromSeconds(10));
        trace.Check("replacement armed", clock.ArmedAt(20).Length == 1, control: true);
        queued();
        trace.Check("old action inert", actions.Count == 0, actions.Count);
        trace.Check("replacement still registered", scheduler.IsScheduled("K"));
        queued(); trace.Check("duplicate old action inert", actions.Count == 0, actions.Count);
        int prior = actions.Count;
        clock.Advance(20); clock.FireDue();
        trace.Check("new action exactly once", actions.Count == prior + 1 && !scheduler.IsScheduled("K"));
        trace.Event("scenario-completed", new { failures = trace.Failures.ToArray() });
        Assert.True(trace.Failures.Count == 0, string.Join("; ", trace.Failures));
    }

    [Fact]
    public async Task PH06()
    {
        using var f = new Fixture();
        await f.Set(0, U); f.Armed("initial deadline", 10, true);
        await f.Set(4, H); await f.Set(6, U);
        f.At(10); Action old = f.Clock.DueAt(10).Contains(0) ? f.Clock.Queue(0) : () => f.Trace.Event("no ordinary old delivery", "old registration absent/disposed");
        var ready = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var delivery = Task.Run(async () => { ready.SetResult(true); await release.Task.WaitAsync(Gate); old(); });
        await ready.Task.WaitAsync(Gate);
        f.Trace.Event("gate", "latest transition committed before releasing captured old callback");
        release.SetResult(true); await delivery.WaitAsync(Gate);
        f.State("old callback after latest committed transition", U);
        f.At(16, true); f.State("latest due reset", N); f.Count("one reset", 1);
        using var gated = new Fixture();
        await gated.Set(0, U); await gated.Set(4, H);
        gated.At(10); var held = gated.Clock.Queue(0);
        var armed = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var go = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var gatedDelivery = Task.Run(async () => { armed.SetResult(true); await go.Task.WaitAsync(Gate); held(); });
        await armed.Task.WaitAsync(Gate);
        await gated.Set(10, U);
        gated.Trace.Event("gate", "new U committed while old callback held");
        go.SetResult(true); await gatedDelivery.WaitAsync(Gate);
        gated.State("held old callback cannot reset newly committed U", U);
        gated.At(20, true); gated.State("gated latest deadline", N);
        using var reverse = new Fixture();
        await reverse.Set(0, U); reverse.Armed("reverse first deadline", 10, true); await reverse.Set(4, H);
        reverse.At(10); var old2 = reverse.Clock.Queue(0); old2();
        reverse.Trace.Event("gate", "old callback completed before new U");
        await reverse.Set(10, U); reverse.Armed("reverse new deadline", 20);
        reverse.At(19.999); reverse.State("reverse new U retained", U);
        reverse.At(20, true); reverse.State("reverse new deadline reset", N);
        f.Finish(); gated.Finish(); reverse.Finish();
    }

    // PH07 is assigned to the functional lanes: requires actual applied config revisions.

    [Fact]
    public async Task PH08()
    {
        using var f = new Fixture();
        await f.Set(0, U); f.Armed("initial deadline", 10, true);
        f.At(4);
        var retired = f.Clock.CaptureForDisposalSimulation(0);
        f.Updater.Dispose();
        f.Trace.Check("disposed updater removed ordinary delivery", f.Clock.DueAt(10).Length == 0);
        f.At(10, true); f.State("ordinary delivery cannot mutate disposed updater", U);
        retired();
        f.Trace.Event("detached-updater-characterization", new { passive = f.B.Health.Passive.ToString(), resets = f.Resets,
            available = f.C.DestinationsState.AvailableDestinations.Select(x => x.DestinationId).ToArray() });
        f.Trace.Check("retired updater did not rearm", f.Clock.DueAt(100).Length == 0);
        var t = new Trace(); var c = new RecordedClock(t); int calls = 0;
        var s = new EntityActionScheduler<string>(_ => { calls++; return Task.CompletedTask; }, true, false, c);
        s.ScheduleEntity("K", TimeSpan.FromSeconds(10)); c.Advance(10);
        Action queued = c.Queue(0); s.Dispose(); queued();
        t.Event("characterization", new { queuedAfterDisposalCalls = calls, ordinaryArmed = c.DueAt(100) });
        t.Check("disposed scheduler no live rearm", c.DueAt(100).Length == 0);
        try { s.ScheduleEntity("after", TimeSpan.FromSeconds(10)); t.Event("schedule-after-dispose", new { scheduled = s.IsScheduled("after") }); }
        catch (Exception ex) { t.Event("schedule-after-dispose", new { exception = ex.GetType().FullName }); }
        t.Check("schedule after dispose has no live due timer", c.DueAt(100).Length == 0);
        s.Dispose(); s.Dispose(); f.Finish();
        t.Event("scenario-completed", new { failures = t.Failures.ToArray() });
        Assert.True(t.Failures.Count == 0, string.Join("; ", t.Failures));
    }

    [Fact]
    public async Task PH09()
    {
        using var f = new Fixture(); var d = new DestinationState("d"); var other = f.Cluster("D", 10, d);
        await f.Set(0, U); await f.Set(2, U, c: other, d: d); await f.Set(4, U, d: f.A);
        f.Armed("b deadline", 10, true); f.Armed("d deadline", 12, true); f.Armed("a deadline", 14, true);
        f.At(10, true); f.State("b reset", N); f.State("d unchanged", U, d: d, c: other); f.State("a unchanged", U, d: f.A);
        f.At(12, true); f.State("d reset", N, d: d, c: other); f.State("a still U", U, d: f.A);
        f.At(14, true); f.State("a reset", N, d: f.A); f.Count("three independent resets", 3); f.Finish();
    }

    [Fact]
    public void PH10()
    {
        var t = new Trace(); var c = new RecordedClock(t); var calls = new List<string>();
        using var s = new EntityActionScheduler<string>(k => { calls.Add(k); t.Event("action", new { k, time = c.Now }); return Task.CompletedTask; }, true, false, c);
        s.ScheduleEntity("K", TimeSpan.FromSeconds(10)); s.ScheduleEntity("L", TimeSpan.FromSeconds(10));
        t.Check("two initial timers", c.ArmedAt(10).Length == 2, control: true);
        c.Advance(10); c.FireDue();
        t.Check("both first actions and rearm", calls.SequenceEqual(new[] {"K","L"}) && c.ArmedAt(20).Length == 2, control: true);
        c.Advance(12); s.ChangePeriod("K", TimeSpan.FromSeconds(5));
        t.Check("changed due, other key unaffected", c.ArmedAt(17).SequenceEqual(new[] {0}) && c.ArmedAt(20).SequenceEqual(new[] {1}));
        c.Advance(17); c.FireDue(); t.Check("only K acted", calls.SequenceEqual(new[] {"K","L","K"}));
        c.Advance(18); s.UnscheduleEntity("K"); t.Check("K unscheduled, L still armed", !s.IsScheduled("K") && c.ArmedAt(20).SequenceEqual(new[] {1}));
        s.Dispose(); c.Advance(22); c.FireDue(); t.Check("no ordinary actions after disposal", calls.Count == 3);
        t.Event("scenario-completed", new { failures = t.Failures.ToArray() });
        Assert.True(t.Failures.Count == 0, string.Join("; ", t.Failures));
    }

    private sealed class Error : IForwarderErrorFeature
    {
        public ForwarderError ErrorCode { get; init; } = ForwarderError.Request;
        ForwarderError IForwarderErrorFeature.Error => ErrorCode;
        public Exception? Exception => null;
    }

    [Fact]
    public void PH11()
    {
        using var f = new Fixture();
        foreach (var spec in new[] { (P:3, W:10, Delay:10), (P:12, W:3, Delay:12) })
        {
            var d = new DestinationState("b");
            var cluster = f.Cluster("policy", spec.P, d);
            var mock = new Mock<IDestinationHealthUpdater>();
            DestinationHealth? health = null; TimeSpan? delay = null;
            mock.Setup(x => x.SetPassive(cluster, It.IsAny<DestinationState>(), It.IsAny<DestinationHealth>(), It.IsAny<TimeSpan>()))
                .Callback<ClusterState,DestinationState,DestinationHealth,TimeSpan>((_, _, h, p) => { health = h; delay = p; });
            var policy = new TransportFailureRateHealthPolicy(Options.Create(new TransportFailureRateHealthPolicyOptions
            { DetectionWindowSize = TimeSpan.FromSeconds(spec.W), MinimalTotalCountThreshold = 1, DefaultFailureRateLimit = .3 }), f.Clock, mock.Object);
            var failed = new DefaultHttpContext(); failed.Features.Set<IForwarderErrorFeature>(new Error());
            policy.RequestProxied(failed, cluster, d);
            f.Trace.Check("max(P,W) " + spec.P + "/" + spec.W, health == U && delay == TimeSpan.FromSeconds(spec.Delay), new { health, delay });
            foreach (var type in new[] {"success", "cancel", "500"})
            {
                var ctx = new DefaultHttpContext();
                using var cts = new CancellationTokenSource();
                if (type == "cancel") { cts.Cancel(); ctx.RequestAborted = cts.Token; ctx.Features.Set<IForwarderErrorFeature>(new Error()); }
                if (type == "500") ctx.Response.StatusCode = 500;
                policy.RequestProxied(ctx, cluster, new DestinationState(type));
                f.Trace.Check(type + " not destination failure", health == H);
            }
        }
        f.Finish();
    }
}
