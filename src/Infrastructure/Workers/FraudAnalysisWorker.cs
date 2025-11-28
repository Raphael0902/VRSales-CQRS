using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace StorIA.Infrastructure.Workers
{
    public class FraudAnalysisWorker : BackgroundService
    {
        private const string JobType = "analyze-fraud";
        private readonly ILogger<FraudAnalysisWorker> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string? _zeebeRestApiUrl;
        private readonly string? _inferenceApiUrl;

        public FraudAnalysisWorker(ILogger<FraudAnalysisWorker> logger, IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _zeebeRestApiUrl = configuration.GetValue<string>("Zeebe:RestApiUrl");
            _inferenceApiUrl = configuration.GetValue<string>("InferenceApi:Url");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (string.IsNullOrEmpty(_zeebeRestApiUrl) || string.IsNullOrEmpty(_inferenceApiUrl))
            {
                _logger.LogWarning("Zeebe:RestApiUrl or InferenceApi:Url is not configured. FraudAnalysisWorker will not run.");
                return;
            }

            _logger.LogInformation("FraudAnalysisWorker is starting, polling for jobs of type '{JobType}'.", JobType);

            while (!stoppingToken.IsCancellationRequested)
            {
                await ActivateAndProcessJobs(stoppingToken);
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken); // Poll more frequently for fraud checks
            }
        }

        private async Task ActivateAndProcessJobs(CancellationToken cancellationToken)
        {
            var zeebeClient = _httpClientFactory.CreateClient("Zeebe");
            var activationRequest = new
            {
                type = JobType,
                worker = nameof(FraudAnalysisWorker),
                timeout = 10000,
                maxJobsToActivate = 1
            };

            try
            {
                var content = new StringContent(JsonSerializer.Serialize(activationRequest), Encoding.UTF8, "application/json");
                var response = await zeebeClient.PostAsync("v2/jobs/activation", content, cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to activate Zeebe jobs. Status: {StatusCode}", response.StatusCode);
                    return;
                }

                var activatedJobs = await response.Content.ReadFromJsonAsync<ActivatedJobsResponse>(cancellationToken: cancellationToken);

                if (activatedJobs?.jobs == null || activatedJobs.jobs.Length == 0)
                {
                    return;
                }

                foreach (var job in activatedJobs.jobs)
                {
                    _logger.LogInformation("Activated job {JobKey} for fraud analysis.", job.key);
                    try
                    {
                        var fraudScore = await GetFraudScore(job.variables, cancellationToken);

                        var completionVariables = new Dictionary<string, object>
                        {
                            { "fraudScore", fraudScore },
                            { "orderTotal", job.variables.TryGetProperty("orderTotal", out var orderTotal) ? orderTotal.GetDouble() : 0.0 }
                        };

                        await CompleteJob(zeebeClient, job.key, completionVariables, cancellationToken);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to process job {JobKey}.", job.key);
                        await FailJob(zeebeClient, job.key, $"Unhandled exception: {ex.Message}", cancellationToken);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred in FraudAnalysisWorker.");
            }
        }

        private async Task<double> GetFraudScore(JsonElement variables, CancellationToken cancellationToken)
        {
            var inferenceClient = _httpClientFactory.CreateClient();

            // Extract data from Zeebe variables (JsonElement) to build the payload
            var payload = new
            {
                order_id = variables.TryGetProperty("orderId", out var orderId) ? orderId.GetString() : "unknown",
                customer_id = variables.TryGetProperty("customerId", out var customerId) ? customerId.GetString() : "unknown",
                order_amount = variables.TryGetProperty("orderAmount", out var amount) && amount.TryGetDouble(out var parsedAmount) ? parsedAmount : 0.0
            };

            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await inferenceClient.PostAsync($"{_inferenceApiUrl}/v1/predict/fraud", content, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Failed to get fraud score from Inference API. Status: {StatusCode}", response.StatusCode);
                throw new HttpRequestException("Inference API call failed.");
            }

            var prediction = await JsonSerializer.DeserializeAsync<FraudPredictionResponse>(await response.Content.ReadAsStreamAsync(cancellationToken));
            _logger.LogInformation("Fraud score for order {OrderId} is {FraudScore}", payload.order_id, prediction!.fraud_score);

            return prediction.fraud_score;
        }


        private async Task CompleteJob(HttpClient client, long jobKey, Dictionary<string, object> variables, CancellationToken cancellationToken)
        {
            var completeRequest = new { variables };
            var content = new StringContent(JsonSerializer.Serialize(completeRequest), Encoding.UTF8, "application/json");
            var response = await client.PostAsync($"v2/jobs/{jobKey}/completion", content, cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Successfully completed fraud analysis job {JobKey}", jobKey);
            }
            else
            {
                _logger.LogError("Failed to complete job {JobKey}. Status: {StatusCode}", jobKey, response.StatusCode);
            }
        }

        private async Task FailJob(HttpClient client, long jobKey, string errorMessage, CancellationToken cancellationToken)
        {
            var failRequest = new { errorMessage };
            var content = new StringContent(JsonSerializer.Serialize(failRequest), Encoding.UTF8, "application/json");
            var response = await client.PostAsync($"v2/jobs/{jobKey}/failure", content, cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Successfully failed job {JobKey}", jobKey);
            }
            else
            {
                _logger.LogError("Failed to report failure for job {JobKey}. Status: {StatusCode}", jobKey, response.StatusCode);
            }
        }

        // Helper class for deserialization from Inference API
        private class FraudPredictionResponse
        {
            public double fraud_score { get; set; }
        }
    }
}
