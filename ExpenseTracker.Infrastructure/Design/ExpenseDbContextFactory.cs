using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using ExpenseTracker.Infrastructure.Data;

namespace ExpenseTracker.Infrastructure.Design
{
    public class ExpenseDbContextFactory : IDesignTimeDbContextFactory<ExpenseDbContext>
    {
        public ExpenseDbContext CreateDbContext(string[] args)
        {
            var builder = new DbContextOptionsBuilder<ExpenseDbContext>();

            // Use the same connection string you will use in the apps.
            // This will create a file named expenses.db in the startup project's folder.
            builder.UseSqlite("Data Source=Data/expenses.db");

            return new ExpenseDbContext(builder.Options);
        }
    }
}
    