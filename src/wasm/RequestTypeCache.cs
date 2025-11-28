using MediatR;
using System.Reflection;

namespace Storia.Api.Wasm;

public class RequestTypeCache
{
    private readonly Dictionary<string, Type> _requestTypes = new();

    public RequestTypeCache()
    {
        // EXTREME ENGINEERING:
        // Scan the Application assembly ONCE at startup and cache all MediatR request types.
        // This avoids costly reflection on every single API call, making the dispatcher highly performant.
        var applicationAssembly = AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(a => a.GetName().Name == "StorIA-Lite.Application");

        if (applicationAssembly != null)
        {
            var types = applicationAssembly.GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && typeof(IRequest).IsAssignableFrom(t));

            foreach (var type in types)
            {
                _requestTypes[type.Name] = type;
            }
        }
    }

    public Type? GetRequestType(string requestName)
    {
        _requestTypes.TryGetValue(requestName, out var type);
        return type;
    }
}
