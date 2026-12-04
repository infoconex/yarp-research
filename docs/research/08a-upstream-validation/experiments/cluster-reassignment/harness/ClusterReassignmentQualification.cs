// Test-only runtime identity probe in the original upstream friend assembly.
#nullable enable
using System;
using System.IO;
using System.Reflection;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Xunit;
using Yarp.ReverseProxy.Forwarder;

namespace Yarp.ReverseProxy.Forwarder.Tests;

public sealed class CommunityClusterReassignmentQualification
{
    [Fact]
    public void QualificationIdentity()
    {
        var product = typeof(IHttpForwarder).Assembly;
        var trace = Environment.GetEnvironmentVariable("CR_TRACE") ?? throw new InvalidOperationException("CR_TRACE required");
        File.AppendAllText(trace, JsonSerializer.Serialize(new
        {
            kind = "identity",
            detail = new
            {
                runtime = Environment.Version.ToString(),
                core = typeof(object).Assembly.Location,
                aspnet = typeof(DefaultHttpContext).Assembly.Location,
                product = product.Location,
                informational = product.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
            }
        }) + "\n");
    }
}
