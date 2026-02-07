////using System;
////using System.Collections.Generic;
////using System.Linq;
////using System.Text;
////using System.Threading.Tasks;

////namespace ExpenseTracker.Console.UI
////{
////    internal class ConsoleApp
////    {
////    }
////}
//using ExpenseTracker.Core.Interfaces;
//using ExpenseTracker.Core.Models;
//using static System.Runtime.InteropServices.JavaScript.JSType;

//namespace ExpenseTracker.ConsoleUI
//{
//    public class ConsoleApp
//    {
//        private readonly IExpenseRepository _repository;

//        public ConsoleApp(IExpenseRepository repository)
//        {
//            _repository = repository;
//        }

//        public async Task RunAsync()
//        {
//            while (true)
//            {
//                Console.WriteLine("==============================");
//                Console.WriteLine("      EXPENSE TRACKER");
//                Console.WriteLine("==============================");
//                Console.WriteLine("1. Add Expense");
//                Console.WriteLine("2. View Expenses");   // <-- New submenu
//                Console.WriteLine("3. Search Expenses");
//                Console.WriteLine("4. Reports");         // <-- New submenu
//                Console.WriteLine("5. Exit");
//                Console.Write("Choose an option: ");

//                string? choice = Console.ReadLine();

//                switch (choice)
//                {
//                    case "1":
//                        await AddExpenseAsync();
//                        break;

//                    case "2":
//                        await ViewExpensesMenuAsync();      // Submenu
//                        break;

//                    case "3":
//                        await SearchAsync();
//                        break;

//                    case "4":
//                        await ReportsMenuAsync();           // Submenu
//                        break;

//                    case "5":
//                        return; // Exit

//                    default:
//                        Console.WriteLine("Invalid option. Try again.\n");
//                        break;
//                }

//            }
//        }

//        private async Task ViewExpensesMenuAsync()
//        {
//            while (true)
//            {
//                Console.WriteLine("\nView Expenses:");
//                Console.WriteLine("1. View All");
//                Console.WriteLine("2. View Sorted");
//                Console.WriteLine("3. Filter by Date Range");
//                Console.WriteLine("4. Back");
//                Console.Write("Choose: ");
//                string? c = Console.ReadLine();
//                switch (c)
//                {
//                    case "1":
//                        var all = await _repository.GetAllAsync();
//                        if (all.Count > 10) PrintWithPagination(all); else PrintTable(all);
//                        break;
//                    case "2":
//                        await ViewAllSortedAsync(); // reuse your sorted implementation but call PrintWithPagination/PrintTable
//                        break;
//                    case "3":
//                        await FilterByDateRangeAsync(); // updated to use pagination where needed
//                        break;
//                    case "4":
//                        return;
//                    default:
//                        Console.WriteLine("Invalid option.");
//                        break;
//                }
//            }
//        }



//        private async Task ReportsMenuAsync()
//        {
//            while (true)
//            {
//                Console.WriteLine("\nReports:");
//                Console.WriteLine("1. Category Totals");
//                Console.WriteLine("2. Monthly Summary");
//                Console.WriteLine("3. Yearly Summary");
//                Console.WriteLine("4. Category Bar Chart");
//                Console.WriteLine("5. Monthly Bar Chart");
//                Console.WriteLine("6. Back");
//                Console.Write("Choose: ");
//                string? c = Console.ReadLine();
//                switch (c)
//                {
//                    case "1": await ShowCategoryTotalsAsync(); break;
//                    case "2": await ShowMonthlySummaryAsync(); break;
//                    case "3": await ShowYearlySummaryAsync(); break;
//                    case "4": await ShowCategoryBarChartAsync(); break;
//                    case "5": await ShowMonthlyBarChartAsync(); break;
//                    case "6": return;
//                    default: Console.WriteLine("Invalid option."); break;
//                }
//            }
//        }




//        private async Task ViewAllAsync()
//        {
//            //var expenses = await _repository.GetAllAsync();

//            //Console.WriteLine("\nAll Expenses:");
//            //foreach (var e in expenses)
//            //{
//            //    Console.WriteLine($"{e.Id} | {e.Title} | {e.Category} | {e.Amount} | {e.Date}");
//            //}
//            //Console.WriteLine();
//            var expenses = await _repository.GetAllAsync();
//            //PrintTable(expenses);
//            if (expenses.Count > 10)
//                PrintWithPagination(expenses);
//            else
//                PrintTable(expenses);


//        }

//        private async Task AddExpenseAsync()
//        {
//            Console.Write("Enter title: ");
//            string title = Console.ReadLine();

//            if (string.IsNullOrWhiteSpace(title))
//            {
//                Console.WriteLine("Title is required.\n");
//                return;
//            }

//            Console.Write("Enter category: ");
//            string category = Console.ReadLine();

//            if (string.IsNullOrWhiteSpace(category))
//            {
//                Console.WriteLine("Category is required.\n");
//                return;
//            }

//            Console.Write("Enter amount: ");
//            string amountInput = Console.ReadLine();

//            if (!decimal.TryParse(amountInput, out decimal amount) || amount <= 0)
//            {
//                Console.WriteLine("Amount must be a valid number greater than 0.\n");
//                return;
//            }

//            Console.Write("Enter date (dd-MM-yyyy) or leave blank for today: ");
//            string dateInput = Console.ReadLine();

//            DateTime date;
//            if (string.IsNullOrWhiteSpace(dateInput))
//                date = DateTime.Now;
//            else if (!DateTime.TryParseExact(dateInput, "dd-MM-yyyy", null,
//                System.Globalization.DateTimeStyles.None, out date))
//            {
//                Console.WriteLine("Invalid date format. Use dd-MM-yyyy.\n");
//                return;
//            }

//            Console.Write("Enter notes (optional): ");
//            string notes = Console.ReadLine();

//            var expense = new Expense
//            {
//                Title = title,
//                Category = category,
//                Amount = amount,
//                Date = date,
//                Notes = string.IsNullOrWhiteSpace(notes) ? null : notes
//            };

//            await _repository.AddAsync(expense);
//            await _repository.SaveChangesAsync();

//            Console.WriteLine("Expense added successfully.\n");
//        }



//        private async Task SearchAsync()
//        {
//            Console.Write("Enter search keyword: ");
//            string keyword = Console.ReadLine() ?? "";

//            var results = await _repository.SearchAsync(keyword);

//            Console.WriteLine("\nSearch Results:");

//            if (results.Count == 0)
//            {
//                Console.WriteLine("No matching expenses found.\n");
//                return;
//            }

//            //PrintTable(results); // ✔ Use your common table method
//            if (results.Count > 10)
//                PrintWithPagination(results);
//            else
//                PrintTable(results);

//        }





//        private async Task EditExpenseAsync()
//        {
//            Console.Write("Enter the ID of the expense to edit: ");
//            if (!int.TryParse(Console.ReadLine(), out int id))
//            {
//                Console.WriteLine("Invalid ID.\n");
//                return;
//            }

//            var expense = await _repository.GetByIdAsync(id);

//            if (expense == null)
//            {
//                Console.WriteLine("Expense not found.\n");
//                return;
//            }

//            Console.WriteLine($"\nEditing Expense:");
//            Console.WriteLine($"Current Title: {expense.Title}");
//            Console.WriteLine($"Current Category: {expense.Category}");
//            Console.WriteLine($"Current Amount: {expense.Amount}");
//            Console.WriteLine($"Current Date: {expense.Date:dd-MM-yyyy}");
//            Console.WriteLine($"Current Notes: {expense.Notes}\n");

//            Console.Write("Enter new title (leave blank to keep unchanged): ");
//            string? newTitle = Console.ReadLine();
//            if (!string.IsNullOrWhiteSpace(newTitle))
//                expense.Title = newTitle;
//            if (!string.IsNullOrWhiteSpace(newTitle))
//            {
//                if (newTitle.Length < 2)
//                {
//                    Console.WriteLine("Title must be at least 2 characters.");
//                }
//                else
//                {
//                    expense.Title = newTitle;
//                }
//            }


//            Console.Write("Enter new category (leave blank to keep unchanged): ");
//            string? newCategory = Console.ReadLine();
//            if (!string.IsNullOrWhiteSpace(newCategory))
//                expense.Category = newCategory;
//            if (!string.IsNullOrWhiteSpace(newCategory))
//            {
//                if (newCategory.Length < 2)
//                {
//                    Console.WriteLine("Category must be at least 2 characters.");
//                }
//                else
//                {
//                    expense.Category = newCategory;
//                }
//            }


//            Console.Write("Enter new amount (leave blank to keep unchanged): ");
//            string? amountInput = Console.ReadLine();
//            if (decimal.TryParse(amountInput, out decimal newAmount))
//                expense.Amount = newAmount;
//            if (decimal.TryParse(amountInput, out decimal parsedAmount))
//            {
//                if (parsedAmount <= 0)
//                {
//                    Console.WriteLine("Amount must be greater than 0.");
//                }
//                else
//                {
//                    expense.Amount = parsedAmount;
//                }
//            }


//            // ⭐ NEW — Edit Date
//            Console.Write("Enter new date (dd-MM-yyyy) or leave blank to keep unchanged: ");
//            string? dateInput = Console.ReadLine();
//            if (!string.IsNullOrWhiteSpace(dateInput))
//            {
//                if (DateTime.TryParseExact(dateInput, "dd-MM-yyyy", null,
//                    System.Globalization.DateTimeStyles.None, out DateTime newDate))
//                {
//                    expense.Date = newDate;
//                }
//                else
//                {
//                    Console.WriteLine("Invalid date format. Date not updated.");
//                }
//            }

//            Console.Write("Enter new notes (leave blank to keep unchanged): ");
//            string? newNotes = Console.ReadLine();
//            if (!string.IsNullOrWhiteSpace(newNotes))
//                expense.Notes = newNotes;

//            await _repository.SaveChangesAsync();

//            Console.WriteLine("\nExpense updated successfully!\n");
//        }





//        private async Task DeleteExpenseAsync()
//        {
//            Console.Write("Enter the ID of the expense to delete: ");
//            if (!int.TryParse(Console.ReadLine(), out int id))
//            {
//                Console.WriteLine("Invalid ID.\n");
//                return;
//            }

//            var expense = await _repository.GetByIdAsync(id);

//            if (expense == null)
//            {
//                Console.WriteLine("Expense not found.\n");
//                return;
//            }

//            Console.WriteLine($"Are you sure you want to delete this expense?");
//            Console.WriteLine($"{expense.Id} | {expense.Title} | {expense.Category} | {expense.Amount}");
//            Console.Write("Type 'yes' to confirm: ");

//            string? confirm = Console.ReadLine();

//            if (confirm?.ToLower() == "yes")
//            {
//                await _repository.DeleteAsync(expense);
//                await _repository.SaveChangesAsync();

//                Console.WriteLine("Expense deleted successfully!\n");
//            }
//            else
//            {
//                Console.WriteLine("Delete cancelled.\n");
//            }
//        }





//        private async Task ShowCategoryTotalsAsync()
//        {
//            var expenses = await _repository.GetAllAsync();

//            if (expenses.Count == 0)
//            {
//                Console.WriteLine("No expenses found.\n");
//                return;
//            }

//            var totals = expenses
//                .GroupBy(e => e.Category)
//                .Select(g => new
//                {
//                    Category = g.Key,
//                    Total = g.Sum(x => x.Amount)
//                })
//                .OrderByDescending(x => x.Total)
//                .ToList();

//            Console.WriteLine("\nCategory Totals:");
//            Console.WriteLine("----------------------------------------");
//            Console.WriteLine($"{"Category",-20} {"Total",-15}");
//            Console.WriteLine("----------------------------------------");

//            foreach (var t in totals)
//            {
//                Console.ForegroundColor = ConsoleColor.Yellow;
//                string amountText = $"₹{t.Total:N0}";
//                Console.ResetColor();

//                Console.WriteLine($"{t.Category,-20} {amountText,-15}");
//            }

//            Console.WriteLine("----------------------------------------\n");
//        }






//        private async Task ShowMonthlySummaryAsync()
//        {
//            var expenses = await _repository.GetAllAsync();

//            if (expenses.Count == 0)
//            {
//                Console.WriteLine("No expenses found.\n");
//                return;
//            }

//            var summary = expenses
//                .GroupBy(e => new { e.Date.Year, e.Date.Month })
//                .Select(g => new
//                {
//                    Month = $"{g.Key.Month:00}-{g.Key.Year}",
//                    Total = g.Sum(x => x.Amount)
//                })
//                .OrderBy(g => g.Month)
//                .ToList();

//            Console.WriteLine("\nMonthly Summary:");
//            Console.WriteLine("----------------------------------------");
//            Console.WriteLine($"{"Month",-15} {"Total",-15}");
//            Console.WriteLine("----------------------------------------");

//            foreach (var m in summary)
//            {
//                Console.ForegroundColor = ConsoleColor.Yellow;
//                string amountText = $"₹{m.Total:N0}";
//                Console.ResetColor();

//                Console.WriteLine($"{m.Month,-15} {amountText,-15}");
//            }

//            Console.WriteLine("----------------------------------------\n");
//        }







//        private async Task ViewAllSortedAsync()
//        {
//            var expenses = await _repository.GetAllAsync();

//            if (expenses.Count == 0)
//            {
//                Console.WriteLine("No expenses found.\n");
//                return;
//            }

//            Console.WriteLine("\nSort By:");
//            Console.WriteLine("1. Date (Newest → Oldest)");
//            Console.WriteLine("2. Date (Oldest → Newest)");
//            Console.WriteLine("3. Amount (High → Low)");
//            Console.WriteLine("4. Amount (Low → High)");
//            Console.Write("Choose an option: ");

//            string? choice = Console.ReadLine();

//            switch (choice)
//            {
//                case "1":
//                    expenses = expenses.OrderByDescending(e => e.Date).ToList();
//                    break;

//                case "2":
//                    expenses = expenses.OrderBy(e => e.Date).ToList();
//                    break;

//                case "3":
//                    expenses = expenses.OrderByDescending(e => e.Amount).ToList();
//                    break;

//                case "4":
//                    expenses = expenses.OrderBy(e => e.Amount).ToList();
//                    break;

//                default:
//                    Console.WriteLine("Invalid option.\n");
//                    return;
//            }

//            Console.WriteLine("\nSorted Expenses:");
//            //PrintTable(expenses);  // ✔ Pretty formatted output
//            if (expenses.Count > 10)
//                PrintWithPagination(expenses);
//            else
//                PrintTable(expenses);

//        }






//        private async Task FilterByDateRangeAsync()
//        {
//            Console.Write("Enter FROM date (dd-MM-yyyy): ");
//            string? fromInput = Console.ReadLine();

//            if (!DateTime.TryParseExact(fromInput, "dd-MM-yyyy", null,
//                System.Globalization.DateTimeStyles.None, out DateTime fromDate))
//            {
//                Console.WriteLine("Invalid FROM date format.\n");
//                return;
//            }

//            Console.Write("Enter TO date (dd-MM-yyyy): ");
//            string? toInput = Console.ReadLine();

//            if (!DateTime.TryParseExact(toInput, "dd-MM-yyyy", null,
//                System.Globalization.DateTimeStyles.None, out DateTime toDate))
//            {
//                Console.WriteLine("Invalid TO date format.\n");
//                return;
//            }

//            if (toDate < fromDate)
//            {
//                Console.WriteLine("TO date cannot be earlier than FROM date.\n");
//                return;
//            }

//            var expenses = await _repository.GetAllAsync();

//            var filtered = expenses
//                .Where(e => e.Date.Date >= fromDate.Date && e.Date.Date <= toDate.Date)
//                .OrderBy(e => e.Date)
//                .ToList();

//            Console.WriteLine("\nFiltered Expenses:");

//            if (filtered.Count == 0)
//            {
//                Console.WriteLine("No expenses found in this date range.\n");
//                return;
//            }
//            if (expenses.Count > 10)
//                PrintWithPagination(expenses);
//            else
//                PrintTable(expenses);

//            //PrintTable(filtered);   // ⭐ Pretty formatted table
//        }

//        private async Task ShowCategoryTotalsAsync(bool allowPagination = false)
//        {
//            var expenses = await _repository.GetAllAsync();
//            if (expenses.Count == 0) { Console.WriteLine("No expenses found.\n"); return; }

//            var totals = expenses
//                .GroupBy(e => e.Category)
//                .Select(g => new { Category = g.Key, Total = g.Sum(x => x.Amount) })
//                .OrderByDescending(x => x.Total)
//                .ToList();

//            Console.WriteLine("\nCategory Totals:");
//            Console.WriteLine("----------------------------------------");
//            Console.WriteLine($"{"Category",-20} {"Total",-15}");
//            Console.WriteLine("----------------------------------------");

//            foreach (var t in totals)
//            {
//                Console.ForegroundColor = ConsoleColor.Yellow;
//                string amountText = $"₹{t.Total:N0}";
//                Console.ResetColor();
//                Console.WriteLine($"{t.Category,-20} {amountText,-15}");
//            }

//            Console.WriteLine("----------------------------------------\n");
//        }
//        private async Task ShowMonthlySummaryAsync()
//        {
//            var expenses = await _repository.GetAllAsync();
//            if (expenses.Count == 0) { Console.WriteLine("No expenses found.\n"); return; }

//            var summary = expenses
//                .GroupBy(e => new { e.Date.Year, e.Date.Month })
//                .Select(g => new {
//                    Year = g.Key.Year,
//                    Month = g.Key.Month,
//                    Total = g.Sum(x => x.Amount)
//                })
//                .OrderBy(g => g.Year).ThenBy(g => g.Month)
//                .ToList();

//            Console.WriteLine("\nMonthly Summary:");
//            Console.WriteLine("----------------------------------------");
//            Console.WriteLine($"{"Month",-15} {"Total",-15}");
//            Console.WriteLine("----------------------------------------");

//            foreach (var m in summary)
//            {
//                Console.ForegroundColor = ConsoleColor.Yellow;
//                string amountText = $"₹{m.Total:N0}";
//                Console.ResetColor();
//                string label = new DateTime(m.Year, m.Month, 1).ToString("MMMM yyyy");
//                Console.WriteLine($"{label,-15} {amountText,-15}");
//            }

//            Console.WriteLine("----------------------------------------\n");
//        }
//        private async Task ShowYearlySummaryAsync()
//        {
//            var expenses = await _repository.GetAllAsync();
//            if (expenses.Count == 0) { Console.WriteLine("No expenses found.\n"); return; }

//            var years = expenses
//                .GroupBy(e => e.Date.Year)
//                .Select(g => new { Year = g.Key, Total = g.Sum(x => x.Amount) })
//                .OrderByDescending(x => x.Year)
//                .ToList();

//            Console.WriteLine("\nYearly Summary:");
//            Console.WriteLine("----------------------------------------");
//            Console.WriteLine($"{"Year",-10} {"Total",-15}");
//            Console.WriteLine("----------------------------------------");

//            foreach (var y in years)
//            {
//                Console.ForegroundColor = ConsoleColor.Yellow;
//                string amountText = $"₹{y.Total:N0}";
//                Console.ResetColor();
//                Console.WriteLine($"{y.Year,-10} {amountText,-15}");
//            }

//            Console.WriteLine("----------------------------------------\n");
//        }


//        private void PrintTable(List<Expense> expenses)
//        {
//            if (expenses == null || expenses.Count == 0)
//            {
//                Console.WriteLine("No data.\n");
//                return;
//            }

//            // Header
//            Console.WriteLine("ID   Title           Category        Amount          Date");
//            Console.WriteLine("---------------------------------------------------------------");

//            foreach (var e in expenses)
//            {
//                // Format currency: ₹ + commas + color
//                Console.ForegroundColor = ConsoleColor.Yellow;
//                string amountText = $"₹{e.Amount:N0}";
//                Console.ResetColor();

//                Console.WriteLine(
//                    $"{e.Id,-4} {e.Title,-15} {e.Category,-15} {amountText,-15} {e.Date:dd-MM-yyyy}"
//                );
//            }

//            Console.WriteLine("---------------------------------------------------------------\n");
//        }




//        private void PrintWithPagination(List<Expense> expenses)
//        {
//            int pageSize = 10;
//            int total = expenses.Count;
//            int totalPages = (int)Math.Ceiling(total / (double)pageSize);
//            int currentPage = 1;

//            while (true)
//            {
//                Console.Clear();
//                Console.WriteLine($"Showing page {currentPage}/{totalPages}");
//                Console.WriteLine("----------------------------------------");

//                var pageData = expenses
//                    .Skip((currentPage - 1) * pageSize)
//                    .Take(pageSize)
//                    .ToList();

//                PrintTable(pageData);   // your clean table

//                // Only show pagination controls if more than 1 page
//                if (totalPages == 1) break;

//                Console.WriteLine("\nNavigation:");
//                Console.WriteLine("N - Next page");
//                Console.WriteLine("P - Previous page");
//                Console.WriteLine("E - Exit pagination");
//                Console.Write("Choose: ");

//                string? input = Console.ReadLine()?.ToLower();

//                if (input == "n" && currentPage < totalPages)
//                {
//                    currentPage++;
//                }
//                else if (input == "p" && currentPage > 1)
//                {
//                    currentPage--;
//                }
//                else if (input == "e")
//                {
//                    break;
//                }
//                else
//                {
//                    Console.WriteLine("Invalid option.");
//                }
//            }
//        }














//    }
//}
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using ExpenseTracker.Core.Interfaces;
using ExpenseTracker.Core.Models;
using ClosedXML.Excel;


namespace ExpenseTracker.ConsoleUI
{
    public class ConsoleApp
    {
        private readonly IExpenseRepository _repository;

        public ConsoleApp(IExpenseRepository repository)
        {
            _repository = repository;
            LoadBudgets();
        }
        private readonly string _budgetFile = "budgets.json";

        private Dictionary<string, decimal> _budgetLimits =
            new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);


        public async Task RunAsync()
        {
            while (true)
            {
                Console.Clear();
                await ShowDashboardAsync();
                Console.WriteLine("==============================");
                Console.WriteLine("      EXPENSE TRACKER");
                Console.WriteLine("==============================");
                Console.WriteLine("1. Add Expense");
                Console.WriteLine("2. View Expenses");
                Console.WriteLine("3. Search Expenses");
                Console.WriteLine("4. Reports");
                Console.WriteLine("5. Exit");
                Console.Write("Choose an option: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        await AddExpenseAsync();
                        break;

                    case "2":
                        await ViewExpensesMenuAsync();
                        break;

                    case "3":
                        await SearchAsync();
                        break;

                    case "4":
                        await ReportsMenuAsync();
                        break;

                    case "5":
                        return; // Exit

                    default:
                        Console.WriteLine("Invalid option. Try again.\n");
                        break;
                }
            }
        }

        // =========================
        // View Expenses Submenu
        // =========================
        private async Task ViewExpensesMenuAsync()
        {
            while (true)
            {
                Console.WriteLine("\nView Expenses:");
                Console.WriteLine("1. View All");
                Console.WriteLine("2. View Sorted");
                Console.WriteLine("3. Filter by Date Range");
                Console.WriteLine("4. Edit Expense");
                Console.WriteLine("5. Delete Expense");
                Console.WriteLine("6. Export All to Excel");
                Console.WriteLine("7. Manage Budgets");
                Console.WriteLine("8. Back");
                Console.Write("Choose: ");

                string? c = Console.ReadLine();

                switch (c)
                {
                    case "1":
                        await ViewAllAsync();
                        break;

                    case "2":
                        await ViewAllSortedAsync();
                        break;

                    case "3":
                        await FilterByDateRangeAsync();
                        break;

                    case "4":
                        await EditExpenseAsync();
                        break;

                    case "5":
                        await DeleteExpenseAsync();
                        break;
                    case "6":
                        var all = await _repository.GetAllAsync();
                        ExportToExcel(all, "AllExpenses.xlsx");
                        break;
                    case "7":
                        await ManageBudgetsAsync();
                        break;
                    case "8":
                        return;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }

        // =========================
        // Reports Submenu
        // =========================
        private async Task ReportsMenuAsync()
        {
            while (true)
            {
                Console.WriteLine("\nReports:");
                Console.WriteLine("1. Category Totals");
                Console.WriteLine("2. Monthly Summary");
                Console.WriteLine("3. Yearly Summary");
                Console.WriteLine("4. Category Bar Chart");
                Console.WriteLine("5. Monthly Bar Chart");
                Console.WriteLine("6. Back");
                Console.Write("Choose: ");

                string? c = Console.ReadLine();

                switch (c)
                {
                    case "1":
                        await ShowCategoryTotalsAsync();
                        break;
                    case "2":
                        await ShowMonthlySummaryAsync();
                        ExportToExcel(await _repository.GetAllAsync(), "MonthlySummary.xlsx");
                        break;
                    case "3":
                        await ShowYearlySummaryAsync();
                        break;
                    case "4":
                        await ShowCategoryBarChartAsync();
                        break;
                    case "5":
                        await ShowMonthlyBarChartAsync();
                        break;
                    case "6":
                        return;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }

        // =========================
        // Core Operations
        // =========================

        private async Task AddExpenseAsync()
        {
            Console.Write("Enter title: ");
            string? title = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Title is required.\n");
                return;
            }

            Console.Write("Enter category: ");
            string? category = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(category))
            {
                Console.WriteLine("Category is required.\n");
                return;
            }

            Console.Write("Enter amount: ");
            string? amountInput = Console.ReadLine();

            if (!decimal.TryParse(amountInput, out decimal amount) || amount <= 0)
            {
                Console.WriteLine("Amount must be a valid number greater than 0.\n");
                return;
            }

            Console.Write("Enter date (dd-MM-yyyy) or leave blank for today: ");
            string? dateInput = Console.ReadLine();

            DateTime date;
            if (string.IsNullOrWhiteSpace(dateInput))
            {
                date = DateTime.Now;
            }
            else if (!DateTime.TryParseExact(dateInput, "dd-MM-yyyy", null,
                         DateTimeStyles.None, out date))
            {
                Console.WriteLine("Invalid date format. Use dd-MM-yyyy.\n");
                return;
            }

            Console.Write("Enter notes (optional): ");
            string? notes = Console.ReadLine();

            var expense = new Expense
            {
                Title = title,
                Category = category,
                Amount = amount,
                Date = date,
                Notes = string.IsNullOrWhiteSpace(notes) ? null : notes
            };

            await _repository.AddAsync(expense);
            await _repository.SaveChangesAsync();

            Console.WriteLine("Expense added successfully.\n");
        }

        private async Task SearchAsync()
        {
            Console.Write("Enter search keyword: ");
            string keyword = Console.ReadLine() ?? "";

            var results = await _repository.SearchAsync(keyword);

            Console.WriteLine("\nSearch Results:");

            if (results.Count == 0)
            {
                Console.WriteLine("No matching expenses found.\n");
                return;
            }

            if (results.Count > 10)
                PrintWithPagination(results);
            else
                PrintTable(results);
        }

        private async Task ViewAllAsync()
        {
            var expenses = await _repository.GetAllAsync();

            if (expenses.Count > 10)
                PrintWithPagination(expenses);
            else
                PrintTable(expenses);
        }

        private async Task ViewAllSortedAsync()
        {
            var expenses = await _repository.GetAllAsync();

            if (expenses.Count == 0)
            {
                Console.WriteLine("No expenses found.\n");
                return;
            }

            Console.WriteLine("\nSort By:");
            Console.WriteLine("1. Date (Newest → Oldest)");
            Console.WriteLine("2. Date (Oldest → Newest)");
            Console.WriteLine("3. Amount (High → Low)");
            Console.WriteLine("4. Amount (Low → High)");
            Console.Write("Choose an option: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    expenses = expenses.OrderByDescending(e => e.Date).ToList();
                    break;
                case "2":
                    expenses = expenses.OrderBy(e => e.Date).ToList();
                    break;
                case "3":
                    expenses = expenses.OrderByDescending(e => e.Amount).ToList();
                    break;
                case "4":
                    expenses = expenses.OrderBy(e => e.Amount).ToList();
                    break;
                default:
                    Console.WriteLine("Invalid option.\n");
                    return;
            }

            Console.WriteLine("\nSorted Expenses:");

            if (expenses.Count > 10)
                PrintWithPagination(expenses);
            else
                PrintTable(expenses);
        }

        private async Task FilterByDateRangeAsync()
        {
            Console.Write("Enter FROM date (dd-MM-yyyy): ");
            string? fromInput = Console.ReadLine();

            if (!DateTime.TryParseExact(fromInput, "dd-MM-yyyy", null,
                    DateTimeStyles.None, out DateTime fromDate))
            {
                Console.WriteLine("Invalid FROM date format.\n");
                return;
            }

            Console.Write("Enter TO date (dd-MM-yyyy): ");
            string? toInput = Console.ReadLine();

            if (!DateTime.TryParseExact(toInput, "dd-MM-yyyy", null,
                    DateTimeStyles.None, out DateTime toDate))
            {
                Console.WriteLine("Invalid TO date format.\n");
                return;
            }

            if (toDate < fromDate)
            {
                Console.WriteLine("TO date cannot be earlier than FROM date.\n");
                return;
            }

            var expenses = await _repository.GetAllAsync();

            var filtered = expenses
                .Where(e => e.Date.Date >= fromDate.Date && e.Date.Date <= toDate.Date)
                .OrderBy(e => e.Date)
                .ToList();

            Console.WriteLine("\nFiltered Expenses:");

            if (filtered.Count == 0)
            {
                Console.WriteLine("No expenses found in this date range.\n");
                return;
            }

            if (filtered.Count > 10)
                PrintWithPagination(filtered);
            else
                PrintTable(filtered);
        }

        private async Task EditExpenseAsync()
        {
            Console.Write("Enter the ID of the expense to edit: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.\n");
                return;
            }

            var expense = await _repository.GetByIdAsync(id);

            if (expense == null)
            {
                Console.WriteLine("Expense not found.\n");
                return;
            }

            Console.WriteLine($"\nEditing Expense:");
            Console.WriteLine($"Current Title   : {expense.Title}");
            Console.WriteLine($"Current Category: {expense.Category}");
            Console.WriteLine($"Current Amount  : {expense.Amount}");
            Console.WriteLine($"Current Date    : {expense.Date:dd-MM-yyyy}");
            Console.WriteLine($"Current Notes   : {expense.Notes}\n");

            // Title
            Console.Write("Enter new title (leave blank to keep unchanged): ");
            string? newTitle = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newTitle))
            {
                if (newTitle.Length < 2)
                {
                    Console.WriteLine("Title must be at least 2 characters.");
                }
                else
                {
                    expense.Title = newTitle;
                }
            }

            // Category
            Console.Write("Enter new category (leave blank to keep unchanged): ");
            string? newCategory = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newCategory))
            {
                if (newCategory.Length < 2)
                {
                    Console.WriteLine("Category must be at least 2 characters.");
                }
                else
                {
                    expense.Category = newCategory;
                }
            }

            // Amount
            Console.Write("Enter new amount (leave blank to keep unchanged): ");
            string? amountInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(amountInput))
            {
                if (decimal.TryParse(amountInput, out decimal parsedAmount))
                {
                    if (parsedAmount > 0)
                        expense.Amount = parsedAmount;
                    else
                        Console.WriteLine("Amount must be greater than 0.");
                }
                else
                {
                    Console.WriteLine("Invalid amount entered.");
                }
            }

            // Date
            Console.Write("Enter new date (dd-MM-yyyy) or leave blank to keep unchanged: ");
            string? dateInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(dateInput))
            {
                if (DateTime.TryParseExact(dateInput, "dd-MM-yyyy", null,
                        DateTimeStyles.None, out DateTime newDate))
                {
                    expense.Date = newDate;
                }
                else
                {
                    Console.WriteLine("Invalid date format. Date not updated.");
                }
            }

            // Notes
            Console.Write("Enter new notes (leave blank to keep unchanged): ");
            string? newNotes = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newNotes))
                expense.Notes = newNotes;

            await _repository.SaveChangesAsync();

            Console.WriteLine("\nExpense updated successfully!\n");
        }

        private async Task DeleteExpenseAsync()
        {
            Console.Write("Enter the ID of the expense to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.\n");
                return;
            }

            var expense = await _repository.GetByIdAsync(id);

            if (expense == null)
            {
                Console.WriteLine("Expense not found.\n");
                return;
            }

            Console.WriteLine($"Are you sure you want to delete this expense?");
            Console.WriteLine($"{expense.Id} | {expense.Title} | {expense.Category} | {expense.Amount}");
            Console.Write("Type 'yes' to confirm: ");

            string? confirm = Console.ReadLine();

            if (confirm?.ToLower() == "yes")
            {
                await _repository.DeleteAsync(expense);
                await _repository.SaveChangesAsync();

                Console.WriteLine("Expense deleted successfully!\n");
            }
            else
            {
                Console.WriteLine("Delete cancelled.\n");
            }
        }
        private async Task ManageBudgetsAsync()
        {
            while (true)
            {
                Console.WriteLine("\nManage Budgets:");
                Console.WriteLine("1. View Budgets");
                Console.WriteLine("2. Set Budget for Category");
                Console.WriteLine("3. Remove Budget");
                Console.WriteLine("4. Back");
                Console.Write("Choose: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("\nCurrent Budgets:");
                        if (_budgetLimits.Count == 0)
                            Console.WriteLine("No budgets set.");

                        foreach (var b in _budgetLimits)
                            Console.WriteLine($"{b.Key} => ₹{b.Value:N0}");

                        Console.WriteLine();
                        break;

                    case "2":
                        Console.Write("Enter category name: ");
                        string category = Console.ReadLine();

                        Console.Write("Enter monthly budget amount: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
                        {
                            _budgetLimits[category] = amount;
                            SaveBudgets();
                            Console.WriteLine("Budget saved!\n");
                        }
                        else
                            Console.WriteLine("Invalid amount.\n");
                        break;

                    case "3":
                        Console.Write("Enter category name to remove: ");
                        string removeCat = Console.ReadLine();

                        if (_budgetLimits.Remove(removeCat))
                        {
                            SaveBudgets();
                            Console.WriteLine("Budget removed.\n");
                        }
                        else
                            Console.WriteLine("Category not found.\n");
                        break;

                    case "4":
                        return;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }
        private string BuildBar(decimal percent)
        {
            int totalBlocks = 15;

            // Clamp between 0 and 1.5 (150%) so it never explodes
            if (percent < 0) percent = 0;
            if (percent > 1.5m) percent = 1.5m;

            int filledBlocks = (int)Math.Round(percent * totalBlocks);
            if (filledBlocks > totalBlocks) filledBlocks = totalBlocks;

            int emptyBlocks = totalBlocks - filledBlocks;
            if (emptyBlocks < 0) emptyBlocks = 0;

            return new string('█', filledBlocks) + new string('░', emptyBlocks);
        }


        // =========================
        // Reports: Totals & Summaries
        // =========================

        private async Task ShowCategoryTotalsAsync()
        {
            var expenses = await _repository.GetAllAsync();

            if (expenses.Count == 0)
            {
                Console.WriteLine("No expenses found.\n");
                return;
            }

            Console.WriteLine("\nCATEGORY TOTALS WITH BUDGET BARS");
            Console.WriteLine("------------------------------------------------------------");

            var totals = expenses
                .GroupBy(e => e.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    Total = g.Sum(x => x.Amount)
                })
                .OrderByDescending(x => x.Total)
                .ToList();

            foreach (var t in totals)
            {
                decimal limit = _budgetLimits.ContainsKey(t.Category) ? _budgetLimits[t.Category] : 0;
                decimal percent = limit > 0 ? t.Total / limit : 0;

                string bar = BuildBar(percent);

                // Choose color
                if (limit > 0 && t.Total >= limit)
                    Console.ForegroundColor = ConsoleColor.Red;     // Over budget
                else if (limit > 0 && percent >= 0.80m)
                    Console.ForegroundColor = ConsoleColor.Yellow;  // Warning
                else
                    Console.ForegroundColor = ConsoleColor.Green;   // Safe

                Console.Write($"{t.Category,-12} | ");
                Console.Write(bar);
                Console.ResetColor();

                if (limit > 0)
                    Console.WriteLine($"  {percent:P0}  (₹{t.Total:N0} / ₹{limit:N0})");
                else
                    Console.WriteLine($"  ₹{t.Total:N0}  (No budget set)");
            }

            Console.WriteLine("------------------------------------------------------------\n");
        }


        private async Task ShowMonthlySummaryAsync()
        {
            var expenses = await _repository.GetAllAsync();
            if (expenses.Count == 0)
            {
                Console.WriteLine("No expenses found.\n");
                return;
            }

            Console.WriteLine("\nMONTHLY SUMMARY WITH BUDGET BARS");
            Console.WriteLine("------------------------------------------------------------");

            var summary = expenses
                .GroupBy(e => new { e.Date.Year, e.Date.Month, e.Category })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Category = g.Key.Category,
                    Total = g.Sum(x => x.Amount)
                })
                .OrderBy(g => g.Year).ThenBy(g => g.Month)
                .ToList();

            foreach (var record in summary)
            {
                string monthLabel = new DateTime(record.Year, record.Month, 1).ToString("MMMM yyyy");

                decimal limit = _budgetLimits.ContainsKey(record.Category) ? _budgetLimits[record.Category] : 0;
                decimal percent = limit > 0 ? record.Total / limit : 0;

                string bar = BuildBar(percent);

                if (limit > 0 && record.Total >= limit)
                    Console.ForegroundColor = ConsoleColor.Red;
                else if (limit > 0 && percent >= 0.80m)
                    Console.ForegroundColor = ConsoleColor.Yellow;
                else
                    Console.ForegroundColor = ConsoleColor.Green;

                Console.WriteLine($"{monthLabel} - {record.Category}");
                Console.WriteLine($"   {bar}  {percent:P0}  (₹{record.Total:N0} / ₹{limit:N0})");

                Console.ResetColor();
            }

            Console.WriteLine("------------------------------------------------------------\n");
        }

        private async Task ShowYearlySummaryAsync()
        {
            var expenses = await _repository.GetAllAsync();
            if (expenses.Count == 0)
            {
                Console.WriteLine("No expenses found.\n");
                return;
            }

            var years = expenses
                .GroupBy(e => e.Date.Year)
                .Select(g => new { Year = g.Key, Total = g.Sum(x => x.Amount) })
                .OrderByDescending(x => x.Year)
                .ToList();

            Console.WriteLine("\nYearly Summary:");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"{"Year",-10} {"Total",-15}");
            Console.WriteLine("----------------------------------------");

            foreach (var y in years)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                string amountText = $"₹{y.Total:N0}";
                Console.ResetColor();
                Console.WriteLine($"{y.Year,-10} {amountText,-15}");
            }

            Console.WriteLine("----------------------------------------\n");
        }

        // =========================
        // Reports: Bar Charts
        // =========================

        private async Task ShowCategoryBarChartAsync()
        {
            var expenses = await _repository.GetAllAsync();
            if (expenses.Count == 0)
            {
                Console.WriteLine("No expenses found.\n");
                return;
            }

            var totals = expenses
                .GroupBy(e => e.Category)
                .Select(g => new { Category = g.Key, Total = g.Sum(x => x.Amount) })
                .OrderByDescending(x => x.Total)
                .ToList();

            decimal max = totals.Max(t => t.Total);
            int barMaxWidth = 40;

            Console.WriteLine("\nCategory Bar Chart:");
            foreach (var t in totals)
            {
                int len = (int)Math.Round((double)(t.Total / max) * barMaxWidth);
                string bar = new string('█', Math.Max(1, len));

                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(bar);
                Console.ResetColor();

                Console.WriteLine($" {t.Category}  ₹{t.Total:N0}");
            }
            Console.WriteLine();
        }

        private async Task ShowMonthlyBarChartAsync()
        {
            var expenses = await _repository.GetAllAsync();
            if (expenses.Count == 0)
            {
                Console.WriteLine("No expenses found.\n");
                return;
            }

            var summary = expenses
                .GroupBy(e => new { e.Date.Year, e.Date.Month })
                .Select(g => new
                {
                    Label = new DateTime(g.Key.Year, g.Key.Month, 1),
                    Total = g.Sum(x => x.Amount)
                })
                .OrderBy(x => x.Label)
                .ToList();

            decimal max = summary.Max(s => s.Total);
            int barMaxWidth = 40;

            Console.WriteLine("\nMonthly Bar Chart:");
            foreach (var s in summary)
            {
                int len = (int)Math.Round((double)(s.Total / max) * barMaxWidth);
                string bar = new string('█', Math.Max(1, len));

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write(bar);
                Console.ResetColor();

                Console.WriteLine($" {s.Label:MMM yyyy}  ₹{s.Total:N0}");
            }
            Console.WriteLine();
        }
        private void ExportToExcel(List<Expense> expenses, string fileName)
        {
            try
            {
                using var workbook = new ClosedXML.Excel.XLWorkbook();
                var sheet = workbook.AddWorksheet("Expenses");

                // Headers
                sheet.Cell(1, 1).Value = "ID";
                sheet.Cell(1, 2).Value = "Title";
                sheet.Cell(1, 3).Value = "Category";
                sheet.Cell(1, 4).Value = "Amount";
                sheet.Cell(1, 5).Value = "Date";
                sheet.Cell(1, 6).Value = "Notes";

                // Style header
                var headerRange = sheet.Range("A1:F1");
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightBlue;

                // Rows
                int row = 2;
                foreach (var e in expenses)
                {
                    sheet.Cell(row, 1).Value = e.Id;
                    sheet.Cell(row, 2).Value = e.Title;
                    sheet.Cell(row, 3).Value = e.Category;
                    sheet.Cell(row, 4).Value = e.Amount;
                    sheet.Cell(row, 5).Value = e.Date.ToString("dd-MM-yyyy");
                    sheet.Cell(row, 6).Value = e.Notes;
                    row++;
                }

                // Auto-size columns
                sheet.Columns().AdjustToContents();

                workbook.SaveAs(fileName);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nExcel exported successfully to: {fileName}\n");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error exporting Excel: " + ex.Message);
                Console.ResetColor();
            }
        }
        private void LoadBudgets()
        {
            if (!File.Exists(_budgetFile))
            {
                _budgetLimits = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
                SaveBudgets();
                return;
            }

            string json = File.ReadAllText(_budgetFile);
            _budgetLimits = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, decimal>>(json)
                           ?? new Dictionary<string, decimal>();
        }

        private void SaveBudgets()
        {
            string json = System.Text.Json.JsonSerializer.Serialize(_budgetLimits, new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_budgetFile, json);
        }
        private void PrintAnimatedBar(string bar, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            foreach (char ch in bar)
            {
                Console.Write(ch);
                Thread.Sleep(8); // small delay for "animation" effect
            }
            Console.ResetColor();
        }
        private async Task ShowDashboardAsync()
        {
            var expenses = await _repository.GetAllAsync();

            Console.WriteLine("============== EXPENSE DASHBOARD ==============");

            if (expenses.Count == 0)
            {
                Console.WriteLine("No expenses yet. Start by adding one! 😊");
                Console.WriteLine("==============================================\n");
                return;
            }

            DateTime today = DateTime.Today;
            DateTime weekStart = today.AddDays(-6);
            DateTime monthStart = new DateTime(today.Year, today.Month, 1);

            decimal todayTotal = expenses
                .Where(e => e.Date.Date == today)
                .Sum(e => e.Amount);

            decimal weekTotal = expenses
                .Where(e => e.Date.Date >= weekStart && e.Date.Date <= today)
                .Sum(e => e.Amount);

            decimal monthTotal = expenses
                .Where(e => e.Date.Date >= monthStart && e.Date.Date <= today)
                .Sum(e => e.Amount);

            Console.WriteLine($"Today      : ₹{todayTotal:N0}");
            Console.WriteLine($"Last 7 days: ₹{weekTotal:N0}");
            Console.WriteLine($"This month : ₹{monthTotal:N0}");
            Console.WriteLine("----------------------------------------------");

            // Top 3 categories this month
            var topCategories = expenses
                .Where(e => e.Date.Date >= monthStart && e.Date.Date <= today)
                .GroupBy(e => e.Category)
                .Select(g => new { Category = g.Key, Total = g.Sum(x => x.Amount) })
                .OrderByDescending(x => x.Total)
                .Take(3)
                .ToList();

            if (topCategories.Count > 0)
            {
                Console.WriteLine("Top Categories This Month:");
                foreach (var c in topCategories)
                {
                    decimal share = monthTotal > 0 ? c.Total / monthTotal : 0;
                    string bar = BuildBar(share);

                    Console.Write($"- {c.Category,-10} ");
                    PrintAnimatedBar(bar, ConsoleColor.Green);
                    Console.WriteLine($"  {share:P0}  (₹{c.Total:N0})");
                }
            }
            else
            {
                Console.WriteLine("No category data for this month yet.");
            }

            Console.WriteLine("----------------------------------------------");

            // Budget usage bars for current month
            var monthlyTotalsByCategory = expenses
                .Where(e => e.Date.Date >= monthStart && e.Date.Date <= today)
                .GroupBy(e => e.Category)
                .Select(g => new { Category = g.Key, Total = g.Sum(x => x.Amount) })
                .OrderByDescending(x => x.Total)
                .ToList();

            if (monthlyTotalsByCategory.Count > 0 && _budgetLimits.Count > 0)
            {
                Console.WriteLine("Budget Usage (This Month):");

                foreach (var cat in monthlyTotalsByCategory)
                {
                    if (_budgetLimits.TryGetValue(cat.Category, out decimal limit) && limit > 0)
                    {
                        decimal percent = cat.Total / limit;
                        string bar = BuildBar(percent);

                        if (cat.Total >= limit)
                            PrintAnimatedBar(bar, ConsoleColor.Red);
                        else if (percent >= 0.80m)
                            PrintAnimatedBar(bar, ConsoleColor.Yellow);
                        else
                            PrintAnimatedBar(bar, ConsoleColor.Green);

                        Console.WriteLine($" {cat.Category,-10}  {percent:P0}  (₹{cat.Total:N0} / ₹{limit:N0})");
                    }
                }
            }

            Console.WriteLine("----------------------------------------------");

            // Simple “AI-style” suggestions
            List<string> suggestions = new();

            if (monthTotal > weekTotal * 4) // rough spike compare
                suggestions.Add("Your monthly spend is much higher than this week's trend. Consider reviewing big one-time expenses.");

            if (topCategories.Count > 0)
            {
                var top = topCategories[0];
                if (top.Total > monthTotal * 0.5m)
                    suggestions.Add($"More than 50% of your spending this month is in '{top.Category}'. Check if all of it is necessary.");
            }

            var overBudget = monthlyTotalsByCategory
                .Where(c => _budgetLimits.TryGetValue(c.Category, out var lim) && lim > 0 && c.Total > lim)
                .ToList();

            if (overBudget.Any())
                suggestions.Add("Some categories are over budget. Try reducing optional spending next week.");

            Console.WriteLine("Insights:");
            if (suggestions.Count == 0)
            {
                Console.WriteLine("- You're doing fine. No major alerts this month. 👍");
            }
            else
            {
                foreach (var s in suggestions)
                    Console.WriteLine($"- {s}");
            }

            Console.WriteLine("==============================================\n");
        }



        // =========================
        // Printing & Pagination
        // =========================

        private void PrintTable(List<Expense> expenses)
        {
            if (expenses == null || expenses.Count == 0)
            {
                Console.WriteLine("No data.\n");
                return;
            }

            // Header
            Console.WriteLine("ID   Title           Category        Amount          Date");
            Console.WriteLine("---------------------------------------------------------------");

            foreach (var e in expenses)
            {
                // Format currency: ₹ + commas + yellow color
                Console.ForegroundColor = ConsoleColor.Yellow;
                string amountText = $"₹{e.Amount:N0}";
                Console.ResetColor();

                Console.WriteLine(
                    $"{e.Id,-4} {e.Title,-15} {e.Category,-15} {amountText,-15} {e.Date:dd-MM-yyyy}"
                );
            }

            Console.WriteLine("---------------------------------------------------------------\n");
        }


        private void PrintWithPagination(List<Expense> expenses)
        {
            if (expenses == null || expenses.Count == 0)
            {
                PrintTable(expenses);
                return;
            }

            int pageSize = 10;
            int total = expenses.Count;
            int totalPages = (int)Math.Ceiling(total / (double)pageSize);
            int currentPage = 1;

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Showing page {currentPage}/{totalPages}");
                Console.WriteLine("----------------------------------------");

                var pageData = expenses
                    .Skip((currentPage - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                PrintTable(pageData);

                if (totalPages == 1)
                {
                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                    break;
                }

                Console.WriteLine("\nNavigation:");
                Console.WriteLine("N - Next page");
                Console.WriteLine("P - Previous page");
                Console.WriteLine("E - Exit pagination");
                Console.Write("Choose: ");

                string? input = Console.ReadLine()?.ToLower();

                if (input == "n" && currentPage < totalPages)
                {
                    currentPage++;
                }
                else if (input == "p" && currentPage > 1)
                {
                    currentPage--;
                }
                else if (input == "e")
                {
                    Console.Clear();
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid option.");
                }
            }
        }

        private string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value))
                return "";

            return value.Length <= maxLength
                ? value
                : value.Substring(0, maxLength - 3) + "...";
        }
    }
}
