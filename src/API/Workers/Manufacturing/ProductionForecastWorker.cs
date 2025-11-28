/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System.Text.Json;
using MassTransit;
using Zeebe.Client;
using Zeebe.Client.Api.Responses;

namespace StorIA.Api.Workers.Manufacturing
{
    /// <summary>
    /// Worker responsible for predicting production completion dates using an external inference API.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This worker processes manufacturing jobs and queries an AI/ML service to forecast the production time
    /// based on the product type and quantity.
    /// </para>
    /// <para>
    /// It updates the workflow with the estimated completion date (<c>forecastCompletionDate</c>).
    /// </para>
    /// </remarks>
    public class ProductionForecastWorker : IConsumer<IJob>
    {
        private readonly IZeebeClient _zeebeClient;
        private readonly IHttpClientFactory _httpClientFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductionForecastWorker"/> class.
        /// </summary>
        /// <param name="zeebeClient">The Zeebe client.</param>
        /// <param name="httpClientFactory">Factory for creating HTTP clients to call the inference API.</param>
        public ProductionForecastWorker(IZeebeClient zeebeClient, IHttpClientFactory httpClientFactory)
        {
            _zeebeClient = zeebeClient;
            _httpClientFactory = httpClientFactory;
        }

        /// <summary>
        /// Consumes the job, calls the inference API, and updates the workflow variables.
        /// </summary>
        /// <param name="context">The consumer context.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task Consume(ConsumeContext<IJob> context)
        {
            var job = context.Message;
            var jobVariables = JsonSerializer.Deserialize<JobVariables>(job.Variables);

            if (jobVariables == null)
            {
                // TODO: Fail job
                return;
            }

            // DTO:
            var inferenceRequest = new
            {
                FinishedGoodId = jobVariables.FinishedGoodId,
                Quantity = jobVariables.QuantityToProduce
            };

            // EXTERNAL CALL:
            // Invoke the Python/Flask inference service.
            // Requires "InferenceApi" to be configured in the HttpClient factory.
            var httpClient = _httpClientFactory.CreateClient("InferenceApi");
            var response = await httpClient.PostAsJsonAsync("/predict/production_time", inferenceRequest, context.CancellationToken);
            response.EnsureSuccessStatusCode();

            // PARSING:
            var prediction = await response.Content.ReadFromJsonAsync<InferenceResponse>(context.CancellationToken);

            // LOGIC:
            // Calculate the forecast date based on the predicted hours.
            // Fallback to 72 hours if prediction fails or is null (safety default).
            var forecastDate = DateTime.UtcNow.AddHours(prediction?.PredictedHours ?? 72);

            var resultVariables = new { forecastCompletionDate = forecastDate };

            // COMPLETION:
            await _zeebeClient.NewCompleteJobCommand(job.Key)
                .Variables(JsonSerializer.Serialize(resultVariables))
                .Send(context.CancellationToken);
        }

        private class JobVariables
        {
            public Guid FinishedGoodId { get; set; }
            public decimal QuantityToProduce { get; set; }
        }

        private class InferenceResponse
        {
            public double PredictedHours { get; set; }
        }
    }
}
