using System.Runtime.InteropServices.JavaScript;
using MediatR;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.DependencyInjection;

namespace Storia.Api.Wasm;

public partial class WasmApi
{
    private readonly ISender _sender;
    private readonly RequestTypeCache _typeCache;
    private readonly JsonSerializerOptions _jsonOptions;

    private static IServiceProvider? _serviceProvider;

    public WasmApi(ISender sender, RequestTypeCache typeCache)
    {
        _sender = sender;
        _typeCache = typeCache;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReferenceHandler = ReferenceHandler.Preserve
        };
    }

    [JSExport]
    public static async Task<string> DispatchAsync(string requestName, string jsonPayload)
    {
        if (_serviceProvider == null)
        {
            throw new InvalidOperationException("WasmApi is not initialized. Call Program.Main first.");
        }

        using var scope = _serviceProvider.CreateScope();
        var api = scope.ServiceProvider.GetRequiredService<WasmApi>();

        try
        {
            var requestType = api._typeCache.GetRequestType(requestName);

            if (requestType == null)
            {
                throw new InvalidOperationException($"Request type '{requestName}' not found in Application assembly.");
            }

            var request = JsonSerializer.Deserialize(jsonPayload, requestType, api._jsonOptions);

            if (request == null)
            {
                throw new InvalidOperationException("Failed to deserialize JSON payload.");
            }

            // EXTREME ENGINEERING FIX:
            // Use the `Send(object)` overload of MediatR, which is designed for dynamic
            // dispatch. It returns `Task<object>`, which correctly assigns a value to `result`.
            // This resolves the CS0815 compilation error.
            var result = await api._sender.Send(request);

            return JsonSerializer.Serialize(new { success = true, data = result }, api._jsonOptions);
        }
        catch (Exception ex)
        {
            return JsonSerializer.Serialize(new { success = false, error = ex.Message });
        }
    }

    public static void Initialize(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }
}
