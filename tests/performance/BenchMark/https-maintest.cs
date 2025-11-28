// C. Pedro h. / Phkaiser13
// Basic https benchmark test for Storia api.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

class HttpsMainTest
{
    // Configurações
    private static readonly string Endpoint = "{STORIA-API-ENDPOINT}";
    private static readonly int TotalRequests = 1000;
    private static readonly int ConcurrentRequests = 50;

    private static readonly HttpClient Client;

    static HttpsMainTest()
    {
        // HttpClient singleton, habilita Keep-Alive
        Client = new HttpClient(new HttpClientHandler
        {
            MaxConnectionsPerServer = ConcurrentRequests
        });
        Client.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));
    }

    static async Task Main()
    {
        Console.WriteLine($"Starting HTTPS benchmark to {Endpoint}");
        var latencies = new List<long>();
        var swTotal = Stopwatch.StartNew();

        var tasks = new List<Task>();

        for (int i = 0; i < TotalRequests; i++)
        {
            tasks.Add(SendRequest(latencies));
            if (tasks.Count >= ConcurrentRequests)
            {
                await Task.WhenAll(tasks);
                tasks.Clear();
            }
        }

        // Await qualquer sobra
        if (tasks.Count > 0) await Task.WhenAll(tasks);

        swTotal.Stop();

        // Estatísticas
        latencies.Sort();
        double avg = latencies.Count > 0 ? latencies.Average() : 0;
        Console.WriteLine($"Requests: {TotalRequests}");
        Console.WriteLine($"Total time: {swTotal.Elapsed.TotalSeconds:F2}s");
        Console.WriteLine($"Throughput: {TotalRequests / swTotal.Elapsed.TotalSeconds:F2} req/s");
        Console.WriteLine($"Latency (ms) - min: {latencies.FirstOrDefault()}, max: {latencies.LastOrDefault()}, avg: {avg:F2}");
    }

    private static async Task SendRequest(List<long> latencies)
    {
        try
        {
            // Exemplo de payload JSON (comando CQRS)
            var payload = new
            {
                CommandType = "CreateOrder",
                OrderId = Guid.NewGuid(),
                Amount = new Random().Next(100, 1000)
            };
            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var sw = Stopwatch.StartNew();
            var response = await Client.PostAsync(Endpoint, content);
            sw.Stop();

            lock (latencies)
            {
                latencies.Add(sw.ElapsedMilliseconds);
            }

            if (!response.IsSuccessStatusCode)
                Console.WriteLine($"Warning: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
