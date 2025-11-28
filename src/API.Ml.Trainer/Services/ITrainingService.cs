using System.Threading.Tasks;

namespace API.Ml.Trainer.Services
{
    /// <summary>
    /// Defines the contract for the machine learning model training pipeline.
    /// Responsible for orchestrating the data retrieval, model training, evaluation,
    /// persistence, and logging workflows.
    /// </summary>
    public interface ITrainingService
    {
        /// <summary>
        /// Executes the full training lifecycle for the fraud detection model.
        /// </summary>
        /// <remarks>
        /// The lifecycle includes:
        /// 1. Downloading training data from the data store.
        /// 2. Loading data into the ML context.
        /// 3. Building and training a FastTree binary classification model.
        /// 4. Evaluating model performance.
        /// 5. Saving the model to the local file system.
        /// 6. Logging metrics and artifacts to the experiment tracking system (MLflow).
        /// </remarks>
        /// <param name="modelFileName">
        /// The name of the file where the trained model will be saved locally.
        /// Must include the extension (e.g., "model.zip").
        /// </param>
        /// <returns>
        /// A <see cref="Task"/> representing the asynchronous training operation.
        /// </returns>
        /// <exception cref="System.IO.FileNotFoundException">
        /// Thrown if the training data cannot be downloaded or found.
        /// </exception>
        /// <exception cref="System.Exception">
        /// Thrown if the model training or evaluation fails.
        /// </exception>
        Task TrainModelAsync(string modelFileName);
    }
}
