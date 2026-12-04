using ExpenseTracker.Api.Models;
using ExpenseTracker.Api.ML;
using ExpenseTracker.Core.Interfaces;
using ExpenseTracker.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExpensesController : ControllerBase
    {
        private readonly IExpenseRepository _repo;
        private readonly ExpenseMLService _mlService;

        public ExpensesController(IExpenseRepository repo, ExpenseMLService mlService)
        {
            _repo = repo;
            _mlService = mlService;
        }

        // GET: api/expenses
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ExpenseDto>>> GetAll()
        {
            var expenses = await _repo.GetAllAsync();

            return expenses
                .Select(e => new ExpenseDto
                {
                    Id = e.Id,
                    Title = e.Title,
                    Category = e.Category,
                    Amount = e.Amount,
                    Date = e.Date,
                    Notes = e.Notes
                })
                .ToList();
        }

        // POST: api/expenses
        [HttpPost]
        public async Task<ActionResult<ExpenseDto>> Create(ExpenseDto dto)
        {
            // 🔥 Auto-predict category if not provided
            if (string.IsNullOrWhiteSpace(dto.Category))
            {
                dto.Category = _mlService.PredictCategory(dto.Title);
            }

            var exp = new Expense
            {
                Title = dto.Title,
                Category = dto.Category,
                Amount = dto.Amount,
                Date = dto.Date == default ? DateTime.Now : dto.Date,
                Notes = dto.Notes
            };

            await _repo.AddAsync(exp);
            await _repo.SaveChangesAsync();

            dto.Id = exp.Id;

            return CreatedAtAction(nameof(GetById), new { id = exp.Id }, dto);
        }

        // GET api/expenses/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ExpenseDto>> GetById(int id)
        {
            var e = await _repo.GetByIdAsync(id);
            if (e == null) return NotFound();

            return new ExpenseDto
            {
                Id = e.Id,
                Title = e.Title,
                Category = e.Category,
                Amount = e.Amount,
                Date = e.Date,
                Notes = e.Notes
            };
        }

        // PUT api/expenses/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, ExpenseDto dto)
        {
            var e = await _repo.GetByIdAsync(id);
            if (e == null) return NotFound();

            e.Title = dto.Title;

            // 🔥 Auto-predict if category is empty
            if (string.IsNullOrWhiteSpace(dto.Category))
            {
                e.Category = _mlService.PredictCategory(dto.Title);
            }
            else
            {
                e.Category = dto.Category;
            }

            e.Amount = dto.Amount;
            e.Date = dto.Date;
            e.Notes = dto.Notes;

            await _repo.SaveChangesAsync();

            return NoContent();
        }

        // DELETE api/expenses/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var e = await _repo.GetByIdAsync(id);
            if (e == null) return NotFound();

            await _repo.DeleteAsync(e);
            await _repo.SaveChangesAsync();

            return NoContent();
        }
    }
}
