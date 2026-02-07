//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ExpenseTracker.Core.Interfaces
//{
//    internal class IExpenseRepository
//    {
//    }
//}
using ExpenseTracker.Core.Models;

namespace ExpenseTracker.Core.Interfaces
{
    public interface IExpenseRepository
    {
        Task AddAsync(Expense expense);
        Task<List<Expense>> GetAllAsync();
        Task<Expense?> GetByIdAsync(int id);
        Task<List<Expense>> SearchAsync(string keyword);
        Task SaveChangesAsync();
        Task DeleteAsync(Expense expense);


    }
}

