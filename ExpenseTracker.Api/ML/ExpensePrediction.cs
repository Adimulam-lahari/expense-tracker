using Microsoft.ML.Data;

namespace ExpenseTracker.Api.ML
{
    public class ExpensePrediction
    {
        [ColumnName("PredictedLabel")]
        public string PredictedCategory { get; set; }
    }
}
