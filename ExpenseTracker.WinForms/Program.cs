//namespace ExpenseTracker.WinForms
//{
//    internal static class Program
//    {
//        /// <summary>
//        ///  The main entry point for the application.
//        /// </summary>
//        [STAThread]
//        static void Main()
//        {
//            // To customize application configuration such as set high DPI settings or default font,
//            // see https://aka.ms/applicationconfiguration.
//            ApplicationConfiguration.Initialize();
//            Application.Run(new Form1());
//        }
//    }
//}
using System;
using System.Windows.Forms;
using ExpenseTracker.Core.Interfaces;

//using ExpenseTracker.Core.Interfaces; // later
using ExpenseTracker.Infrastructure.Data;
using ExpenseTracker.Infrastructure.Repositories;

//using ExpenseTracker.Infrastructure.Repositories; // later
using ExpenseTracker.WinForms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

services.AddDbContext<ExpenseDbContext>(options =>
    options.UseSqlite("Data Source=expenses.db"));

// register forms and other services
services.AddScoped<MainForm>();
services.AddScoped<IExpenseRepository, ExpenseRepository>();


var serviceProvider = services.BuildServiceProvider();

Application.SetHighDpiMode(HighDpiMode.SystemAware);
Application.EnableVisualStyles();
Application.SetCompatibleTextRenderingDefault(false);

// ensure db created (optional)
using (var scope = serviceProvider.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ExpenseDbContext>();
    db.Database.EnsureCreated();
}

Application.Run(serviceProvider.GetRequiredService<MainForm>());
