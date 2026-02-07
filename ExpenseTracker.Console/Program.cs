// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
using ExpenseTracker.ConsoleUI;
using ExpenseTracker.Core.Interfaces;             // later
using ExpenseTracker.Infrastructure.Data;
using ExpenseTracker.Infrastructure.Repositories; // later when you add repository
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

services.AddDbContext<ExpenseDbContext>(options =>
    options.UseSqlite("Data Source=expenses.db"));

// register repository & services later like:
 services.AddScoped<IExpenseRepository, ExpenseRepository>();
// services.AddScoped<IExpenseService, ExpenseService>();
services.AddScoped<IExpenseRepository, ExpenseRepository>();
services.AddScoped<ConsoleApp>();


var serviceProvider = services.BuildServiceProvider();

// Example: ensure DB is created at startup (optional)
using (var scope = serviceProvider.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ExpenseDbContext>();
    db.Database.EnsureCreated(); // creates DB if not exists (useful during development)
}

//var serviceProvider = services.BuildServiceProvider();

var app = serviceProvider.GetRequiredService<ConsoleApp>();
await app.RunAsync();

// Continue with your console UI logic using the serviceProvider
//await YourConsoleApp.RunAsync(serviceProvider); // your own entry point

