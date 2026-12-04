using ExpenseTracker.Core.Interfaces;
using ExpenseTracker.Infrastructure.Data;
using ExpenseTracker.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using ExpenseTracker.Api.ML;

var builder = WebApplication.CreateBuilder(args);

// DbContext
builder.Services.AddDbContext<ExpenseDbContext>(options =>
    options.UseSqlite("Data Source=Data/expenses.db", b => b.MigrationsAssembly("ExpenseTracker.Infrastructure")));

// Repositories
builder.Services.AddScoped<IExpenseRepository, ExpenseRepository>();

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
//ML Models
builder.Services.AddSingleton<ExpenseMLService>();


// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();
app.UseDeveloperExceptionPage();


// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();

// Use the CORRECT policy name here
app.UseCors("AllowReactApp");

app.MapControllers();

app.Run();
