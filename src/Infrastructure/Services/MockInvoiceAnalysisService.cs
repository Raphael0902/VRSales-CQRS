using System.Threading.Tasks;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces.Services;

namespace StorIA.Infrastructure.Services;

/// <summary>
/// A deterministic mock implementation of the <see cref="ISupplierInvoiceAnalysisService"/>.
/// Simulates an anomaly detection model by applying simple threshold-based logic.
/// </summary>
/// <remarks>
/// <para>
/// <b>Intended Use:</b>
/// This service is used in development and testing environments where the real ML Inference API
/// is unavailable or cost-prohibitive.
/// </para>
/// <para>
/// <b>Logic:</b>
/// Flags any invoice with a total amount greater than 10,000 as an anomaly.
/// </para>
/// </remarks>
public class MockInvoiceAnalysisService : ISupplierInvoiceAnalysisService
{
    private const decimal AnomalyThreshold = 10000m;

    /// <summary>
    /// Analyzes the provided invoice data for potential anomalies.
    /// </summary>
    /// <param name="invoiceData">The data transfer object containing invoice details.</param>
    /// <returns>A result indicating whether the invoice is anomalous, including a confidence score.</returns>
    public Task<InvoiceAnalysisResult> AnalyzeForAnomaliesAsync(SupplierInvoiceDto invoiceData)
    {
        // Simulate ML model inference
        if (invoiceData.TotalAmount > AnomalyThreshold)
        {
            return Task.FromResult(new InvoiceAnalysisResult
            {
                IsAnomaly = true,
                ConfidenceScore = 0.95f,
                Details = $"Invoice amount {invoiceData.TotalAmount:C} exceeds the anomaly threshold of {AnomalyThreshold:C}."
            });
        }

        return Task.FromResult(new InvoiceAnalysisResult
        {
            IsAnomaly = false,
            ConfidenceScore = 0.99f,
            Details = "Invoice amount is within normal parameters."
        });
    }
}
