// Candidate functional dispatcher; package.py currently permits qualification only.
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
            else throw new InvalidOperationException("Scientific execution disabled during candidate qualification");
            t.Complete();return t.Failures.Count==0?0:1;
        }
        catch(Exception ex){t.Event("infrastructure-or-control-failure",new {exceptionType=ex.GetType().FullName});Console.Error.WriteLine(ex.GetType().FullName);return 2;}
    }
}
