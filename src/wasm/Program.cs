using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Tomlyn.Extensions.Configuration;
using Storia.Api.Wasm;

public partial class Program
{
    public static async Task Main()
    {
        var services = new ServiceCollection();

        // Build configuration from appsettings.toml
        var configuration = new ConfigurationBuilder()
            .AddTomlFile("appsettings.toml")
            .Build();
        services.AddSingleton<IConfiguration>(configuration);

        // Our source generator creates this method, registering all services from the Application layer.
        services.AddGeneratedServices(configuration);

        // Register the key components of our headless API
        services.AddSingleton<RequestTypeCache>();
        services.AddScoped<WasmApi>();

        var serviceProvider = services.BuildServiceProvider();

        // Initialize the static WasmApi with the service provider, making it ready for JS calls.
        WasmApi.Initialize(serviceProvider);

        Console.WriteLine("Storia WASM API Initialized and ready for JavaScript calls.");

        // This keeps the .NET runtime alive in the browser.
        await Task.Delay(-1);
    }
}
