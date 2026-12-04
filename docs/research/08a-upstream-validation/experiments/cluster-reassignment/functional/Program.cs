// Explicit runner-selected baseline or scientific scenario.
using System.Reflection;
using Yarp.ReverseProxy.Forwarder;
using Yarp.Research.ClusterReassignment;

internal static class Program
{
    public static async Task<int> Main(string[] args)
    {
        var t=new CrTrace();
        try
        {
            if(args.Length!=1)throw new InvalidOperationException("One case required");
            var product=typeof(IHttpForwarder).Assembly;
            t.Event("identity",new {runtime=Environment.Version.ToString(),core=typeof(object).Assembly.Location,
                aspnet=typeof(WebApplication).Assembly.Location,product=product.Location,
                informational=product.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion});
            if(args[0]=="identity")return 0;
            if(args[0]=="control")await FunctionalCases.Control(t);
            else
            {
                bool baseline=args[0].StartsWith("control-",StringComparison.Ordinal);
                if(baseline!=CrTrace.ControlOnly)throw new InvalidOperationException("Scenario mode mismatch");
                string scenario=baseline?args[0][8..]:args[0];
                switch(scenario)
                {
                    case "CR03": await FunctionalCases.CR03(t); break;
                    case "CR05": await FunctionalCases.CR05(t); break;
                    case "CR06": await FunctionalCases.CR06(t); break;
                    case "CR07": await FunctionalCases.CR07(t); break;
                    case "CR10": await FunctionalCases.CR10(t); break;
                    case "CR11": await FunctionalCases.CR11(t); break;
                    case "CR13": await FunctionalCases.CR13(t); break;
                    case "CR14": await FunctionalCases.CR14(t); break;
                    case "CR15": await FunctionalCases.CR15(t); break;
                    case "CR16": await FunctionalCases.CR16(t); break;
                    case "CR17": await FunctionalCases.CR17(t); break;
                    default: throw new InvalidOperationException("Unknown or unauthorized scenario");
                }
            }
            t.Complete();return t.Failures.Count==0?0:1;
        }
        catch(Exception ex){t.Event("infrastructure-or-control-failure",new {exceptionType=ex.GetType().FullName});Console.Error.WriteLine(ex.GetType().FullName);return 2;}
    }
}
