// -----------------------------------------------------------------------------
// StorIA-Lite API Smoke Test
// Target: GET /api/system/version
//
// Executa um teste leve de disponibilidade e tempo de resposta.
// Dependência: dotnet add package NBomber
// Execução: dotnet run --project SmokeTest.csproj
// -----------------------------------------------------------------------------

using System;
using System.Net.Http;
using System.Threading.Tasks;
using NBomber.CSharp;

class Program
{
    static void Main()
    {
        // URL interna no ambiente Docker
        var baseUrl = "http://storia-api-perf:8080/api/system/version";
        using var httpClient = new HttpClient();

        // Define o cenário principal
        var scenario = Scenario.Create("smoke_test", async context =>
        {
            var response = await httpClient.GetAsync(baseUrl);

            if (!response.IsSuccessStatusCode)
                return Response.Fail(statusCode: (int)response.StatusCode);

            return Response.Ok(statusCode: (int)response.StatusCode);
        })
        .WithLoadSimulations(
            Simulation.InjectPerSec(rate: 5, during: TimeSpan.FromSeconds(20)) // ~5 VUs/segundo
        );

        // Executa o teste
        NBomberRunner
            .RegisterScenarios(scenario)
            .WithTestSuite("StorIA-Lite")
            .WithTestName("API Smoke Test")
            .Run();
    }
}
