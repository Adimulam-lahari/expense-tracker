using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker.Core.Models
{
    public class Expense
    {
        public int Id { get; set; }               // PK
        public string Title { get; set; }         // e.g.,
                                                  // Lunch, Groceries
        public string Category { get; set; }      // e.g., Food, Transport
        public decimal Amount { get; set; }       // Money
        public DateTime Date { get; set; }        // When the expense happened
        public string? Notes { get; set; }         // Optional description
    }
}
