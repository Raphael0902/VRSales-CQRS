using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace API.Ml.Trainer.Services
{
    /// <summary>
    /// Provides a concrete implementation of <see cref="ITrainingService"/> using ML.NET.
    /// Orchestrates the end-to-end training process including data loading, pipeline construction,
    /// model training, evaluation, and experiment tracking via MLflow.
    /// </summary>
    /// <threadsafety>
    /// This class is not thread-safe due to the use of <see cref="MLContext"/> which is not guaranteed to be thread-safe for all operations,
    /// and the stateful nature of the training pipeline. It is intended to be used as a Scoped or Transient service.
    /// </threadsafety>
    public class TrainingService : ITrainingService
    {
        private readonly IMinioService _minioService;
        private readonly IMlflowService _mlflowService;
        private readonly MLContext _mlContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="TrainingService"/> class.
        /// </summary>
        /// <param name="minioService">Service for data retrieval.</param>
        /// <param name="mlflowService">Service for experiment tracking.</param>
        /// <exception cref="ArgumentNullException">Thrown if any dependency is null.</exception>
        public TrainingService(IMinioService minioService, IMlflowService mlflowService)
        {
            _minioService = minioService ?? throw new ArgumentNullException(nameof(minioService));
            _mlflowService = mlflowService ?? throw new ArgumentNullException(nameof(mlflowService));

            // CONTEXT:
            // Initialize MLContext with a fixed seed for deterministic results during training.
            _mlContext = new MLContext(seed: 0);
        }

        /// <inheritdoc />
        public async Task TrainModelAsync(string modelFileName)
        {
            Console.WriteLine("Training the fraud detection model with ML.NET...");

            // STEP 1: DATA ACQUISITION
            // Download the training dataset from the object store to a local temporary file.
            var tempFilePath = await _minioService.DownloadTrainingDataAsync();
            try
            {
                // STEP 2: DATA LOADING
                // Load the data into an IDataView. ML.NET uses lazy loading, so this doesn't read the file yet.
                var dataView = _mlContext.Data.LoadFromTextFile<OrderData>(tempFilePath, hasHeader: true, separatorChar: ',');

                // STEP 3: PIPELINE DEFINITION
                // Concatenate features into a single vector and append the FastTree learner.
                // FastTree is an efficient gradient boosting algorithm for binary classification.
                var pipeline = _mlContext.Transforms.Concatenate("Features", nameof(OrderData.OrderAmount))
                    .Append(_mlContext.BinaryClassification.Trainers.FastTree(numberOfLeaves: 20, numberOfTrees: 100, minimumExampleCountPerLeaf: 10));

                // STEP 4: TRAINING
                // Fit the pipeline to the training data. This triggers the execution of the data pipeline.
                var model = pipeline.Fit(dataView);

                // STEP 5: EVALUATION
                // Transform the training data to get predictions and compare with actual labels.
                // Note: In a real scenario, a separate test split should be used for evaluation.
                var predictions = model.Transform(dataView);
                var metrics = _mlContext.BinaryClassification.Evaluate(predictions, "Label");

                Console.WriteLine($"Model Accuracy: {metrics.Accuracy:P2}");

                // STEP 6: PERSISTENCE
                // Save the trained model and its schema to a .zip file.
                _mlContext.Model.Save(model, dataView.Schema, modelFileName);
                Console.WriteLine($"Model saved locally to {modelFileName}");

                // STEP 7: TRACKING
                // Log the evaluation metrics and the model artifact to MLflow.
                await _mlflowService.LogToMlflowAsync(metrics);
            }
            finally
            {
                // CLEANUP:
                // Ensure the temporary data file is deleted to save disk space and maintain hygiene.
                if (File.Exists(tempFilePath))
                {
                    File.Delete(tempFilePath);
                }
            }
        }
    }

    /// <summary>
    /// Represents the schema for input data used in model training.
    /// Maps directly to the CSV columns.
    /// </summary>
    public class OrderData
    {
        /// <summary>
        /// The total amount of the order. This is the primary feature used for fraud detection.
        /// </summary>
        [LoadColumn(0)]
        public float OrderAmount { get; set; }

        /// <summary>
        /// The label indicating if the order was fraudulent (true) or legitimate (false).
        /// </summary>
        [LoadColumn(1), ColumnName("Label")]
        public bool IsFraud { get; set; }
    }

    /// <summary>
    /// Represents the output of the model prediction.
    /// Extends <see cref="OrderData"/> to include the prediction results.
    /// </summary>
    public class FraudPrediction : OrderData
    {
        /// <summary>
        /// The predicted category (Fraud vs Not Fraud).
        /// </summary>
        [ColumnName("PredictedLabel")]
        public bool Prediction { get; set; }

        /// <summary>
        /// The calibrated probability of the prediction being true (Fraud).
        /// </summary>
        public float Probability { get; set; }

        /// <summary>
        /// The raw score generated by the model before calibration.
        /// </summary>
        public float Score { get; set; }
    }
}
