using System.Threading.Tasks;
using StorIA.Core.Application.DTOs;

namespace StorIA.Core.Application.Interfaces.Services;

/// <summary>
/// Defines the contract for a service that analyzes supplier invoices for anomalies.
/// </summary>
public interface ISupplierInvoiceAnalysisService
{
    /// <summary>
    /// Analyzes a supplier invoice and returns an anomaly detection result.
    /// </summary>
    /// <param name="invoiceData">The DTO containing the invoice data to be analyzed.</param>
    /// <returns>An <see cref="InvoiceAnalysisResult"/> indicating if an anomaly was detected.</returns>
    Task<InvoiceAnalysisResult> AnalyzeForAnomaliesAsync(SupplierInvoiceDto invoiceData);
}

/// <summary>
/// Represents the result of a supplier invoice analysis.
/// </summary>
public class InvoiceAnalysisResult
{
    public bool IsAnomaly { get; set; }
    public float ConfidenceScore { get; set; }
    public string Details { get; set; } = string.Empty;
}
