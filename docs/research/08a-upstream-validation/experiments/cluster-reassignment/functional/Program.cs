// Qualification-only public API host; no experimental case dispatcher.
using System.Reflection;
using System.Text.Json;
using Yarp.ReverseProxy.Forwarder;

if (args.Length != 1 || args[0] != "identity")
    throw new InvalidOperationException("Only identity qualification is implemented.");
var product = typeof(IHttpForwarder).Assembly;
var trace = Environment.GetEnvironmentVariable("CR_TRACE") ?? throw new InvalidOperationException("CR_TRACE required");
File.AppendAllText(trace, JsonSerializer.Serialize(new
{
    kind = "identity",
    detail = new
    {
        runtime = Environment.Version.ToString(),
        core = typeof(object).Assembly.Location,
        aspnet = typeof(WebApplication).Assembly.Location,
        product = product.Location,
        informational = product.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
    }
}) + "\n");
return 0;
