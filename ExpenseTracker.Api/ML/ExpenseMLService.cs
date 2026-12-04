using Microsoft.ML;
using Microsoft.ML.Data;
using System.IO;
namespace ExpenseTracker.Api.ML
{
    public class ExpenseMLService
    {
        private readonly PredictionEngine<ExpenseData, ExpensePrediction> _predictionEngine;

        public ExpenseMLService()
        {
            var mlContext = new MLContext();

            var data = mlContext.Data.LoadFromTextFile<ExpenseData>(
    Path.Combine(AppContext.BaseDirectory, "ML", "expenses-data.csv"),
                hasHeader: true,
                separatorChar: ',');

            var pipeline = mlContext.Transforms.Conversion
                .MapValueToKey("Label", nameof(ExpenseData.Category))
                .Append(mlContext.Transforms.Text.FeaturizeText(
                    "Features", nameof(ExpenseData.Description)))
                .Append(mlContext.MulticlassClassification
                    .Trainers.SdcaMaximumEntropy())
                .Append(mlContext.Transforms.Conversion
                    .MapKeyToValue("PredictedLabel"));

            var model = pipeline.Fit(data);

            _predictionEngine = mlContext.Model.CreatePredictionEngine<ExpenseData, ExpensePrediction>(model);
        }

        public string PredictCategory(string description)
        {
            var result = _predictionEngine.Predict(
                new ExpenseData { Description = description });

            return result.PredictedCategory;
        }
    }
}
