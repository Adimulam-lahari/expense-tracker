using ExpenseTracker.Core.Models;
using ExpenseTracker.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class BudgetsController : ControllerBase
{
    private readonly ExpenseDbContext _context;

    public BudgetsController(ExpenseDbContext context)
    {
        _context = context;
    }

    [HttpGet("{year}")]
    public async Task<IActionResult> GetBudgetByYear(int year)
    {
        var budget = await _context.Budgets.FirstOrDefaultAsync(b => b.Year == year);
        if (budget == null) return NotFound();
        return Ok(budget);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllBudgets()
    {
        var budgets = await _context.Budgets.ToListAsync();
        return Ok(budgets);
    }

    [HttpPost]
    public async Task<IActionResult> SaveBudget([FromBody] Budget budget)
    {
        if (budget == null || string.IsNullOrEmpty(budget.CategoryBudgetsJson))
        {
            return BadRequest("Invalid budget data.");
        }

        var existingBudget = await _context.Budgets.FirstOrDefaultAsync(b => b.Year == budget.Year);
        if (existingBudget != null)
        {
            // Update existing budget
            existingBudget.MonthlyBudget = budget.MonthlyBudget;
            existingBudget.CategoryBudgetsJson = budget.CategoryBudgetsJson;
        }
        else
        {
            // Add new budget
            _context.Budgets.Add(budget);
        }

        await _context.SaveChangesAsync();
        return Ok("Budget saved successfully.");
    }

    [HttpPut("{year}")]
    public async Task<IActionResult> UpdateBudget(int year, [FromBody] Budget budget)
    {
        var existing = await _context.Budgets.FirstOrDefaultAsync(b => b.Year == year);
        if (existing == null) return NotFound();

        existing.MonthlyBudget = budget.MonthlyBudget;
        existing.CategoryBudgetsJson = budget.CategoryBudgetsJson;
        await _context.SaveChangesAsync();
        return NoContent();
    }
}