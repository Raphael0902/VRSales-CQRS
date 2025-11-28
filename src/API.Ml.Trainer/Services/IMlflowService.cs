using System.Threading.Tasks;
using Microsoft.ML.Data;

namespace API.Ml.Trainer.Services
{
    /// <summary>
    /// Defines the contract for interacting with the MLflow tracking server.
    /// Responsible for logging training metrics, parameters, and model artifacts
    /// to a centralized experiment tracking system.
    /// </summary>
    public interface IMlflowService
    {
        /// <summary>
        /// Logs the results of a binary classification model training session to MLflow.
        /// </summary>
        /// <remarks>
        /// This method encapsulates the entire MLflow logging workflow:
        /// creating an experiment, starting a run, logging metrics (Accuracy, AUC),
        /// logging parameters, uploading the model artifact, and registering the model version.
        /// </remarks>
        /// <param name="metrics">
        /// The calibration metrics resulting from the model evaluation.
        /// Must not be null. Contains properties like <see cref="CalibratedBinaryClassificationMetrics.Accuracy"/>
        /// and <see cref="CalibratedBinaryClassificationMetrics.AreaUnderRocCurve"/>.
        /// </param>
        /// <returns>
        /// A <see cref="Task"/> representing the asynchronous logging operation.
        /// </returns>
        /// <exception cref="System.ArgumentNullException">
        /// Thrown if <paramref name="metrics"/> is null.
        /// </exception>
        /// <exception cref="System.Net.Http.HttpRequestException">
        /// Thrown if communication with the MLflow server fails.
        /// </exception>
        Task LogToMlflowAsync(CalibratedBinaryClassificationMetrics metrics);
    }
}
