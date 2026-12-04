using Microsoft.ML.Data;

namespace ExpenseTracker.Api.ML
{
    public class ExpenseData
    {
        [LoadColumn(0)]
        public string Description { get; set; }

        [LoadColumn(1)]
        public string Category { get; set; }
    }
}
