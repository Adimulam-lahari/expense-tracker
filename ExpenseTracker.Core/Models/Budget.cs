namespace ExpenseTracker.Core.Models
{
    public class Budget
    {
        public int Id { get; set; }
        public int Year { get; set; }
        public decimal MonthlyBudget { get; set; }
        public string CategoryBudgetsJson { get; set; } // Store as JSON string
    }
}