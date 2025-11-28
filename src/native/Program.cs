
using System.Text.Json.Serialization;
using StorIA.Api.NativeAOT;
using System.IO;
using Tomlyn.Extensions.Configuration; // Add required using for .AddTomlFile()

var builder = WebApplication.CreateBuilder(args);

// --- START: Custom Configuration Loading ---
// Clear default configuration sources to take full control.
builder.Configuration.Sources.Clear();

// Intelligently locate the appsettings.toml from the main API project directory.
var isRunningInContainer = Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true";
var basePath = isRunningInContainer
    ? AppContext.BaseDirectory
    : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../src/API"));

builder.Configuration
    .SetBasePath(basePath)
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddTomlFile("appsettings.toml", optional: false, reloadOnChange: true)
    .AddTomlFile($"appsettings.{builder.Environment.EnvironmentName}.toml", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();
// --- END: Custom Configuration Loading ---


// Configure services for NativeAOT.
// The Source Generator creates the 'AddGeneratedServices' method.
builder.Services.AddGeneratedServices(builder.Configuration);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.AddContext<JsonContext>();
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
