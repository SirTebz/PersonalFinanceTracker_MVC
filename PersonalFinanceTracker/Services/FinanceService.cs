using Microsoft.EntityFrameworkCore;
using PersonalFinanceTracker.Data;
using PersonalFinanceTracker.Models;

namespace PersonalFinanceTracker.Services
{
    public class FinanceService : IFinanceService
    {
        private readonly ApplicationDbContext _context;

        public FinanceService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Income Methods
        public async Task<List<Income>> GetIncomesAsync(string userId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.Incomes.AsNoTracking()
                .Include(i => i.Category)
                .Where(i => i.UserId == userId);

            if (startDate.HasValue)
            {
                query = query.Where(i => i.Date >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(i => i.Date <= endDate.Value);
            }

            return await query.OrderByDescending(i => i.Date).ToListAsync();
        }

        public async Task<Income?> GetIncomeByIdAsync(int id, string userId)
        {
            return await _context.Incomes.AsNoTracking()
                .Include(i => i.Category)
                .FirstOrDefaultAsync(i => i.Id == id && i.UserId == userId);
        }

        public async Task CreateIncomeAsync(Income income)
        {
            _context.Incomes.Add(income);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateIncomeAsync(Income income)
        {
            _context.Incomes.Update(income);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteIncomeAsync(int id, string userId)
        {
            var income = await GetIncomeByIdAsync(id, userId);
            if (income != null)
            {
                _context.Incomes.Remove(income);
                await _context.SaveChangesAsync();
            }
        }

        // Expense Methods
        public async Task<List<Expense>> GetExpensesAsync(string userId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.Expenses.AsNoTracking()
                .Include(e => e.Category)
                .Where(e => e.UserId == userId);

            if (startDate.HasValue)
            {
                query = query.Where(e => e.Date >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(e => e.Date <= endDate.Value);
            }

            return await query.OrderByDescending(e => e.Date).ToListAsync();
        }

        public async Task<Expense?> GetExpenseByIdAsync(int id, string userId)
        {
            return await _context.Expenses.AsNoTracking()
                .Include(e => e.Category)
                .FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
        }

        public async Task CreateExpenseAsync(Expense expense)
        {
            _context.Expenses.Add(expense);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateExpenseAsync(Expense expense)
        {
            _context.Expenses.Update(expense);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteExpenseAsync(int id, string userId)
        {
            var expense = await GetExpenseByIdAsync(id, userId);
            if (expense != null)
            {
                _context.Expenses.Remove(expense);
                await _context.SaveChangesAsync();
            }
        }

        // Dashboard Calculations
        public async Task<decimal> GetTotalIncomeAsync(string userId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.Incomes.AsNoTracking().Where(i => i.UserId == userId);

            if (startDate.HasValue)
            {
                query = query.Where(i => i.Date >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(i => i.Date <= endDate.Value);
            }

            return await query.SumAsync(i => (decimal?)i.Amount) ?? 0;
        }

        public async Task<decimal> GetTotalExpensesAsync(string userId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.Expenses.AsNoTracking().Where(e => e.UserId == userId);

            if (startDate.HasValue)
            {
                query = query.Where(e => e.Date >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(e => e.Date <= endDate.Value);
            }

            return await query.SumAsync(e => (decimal?)e.Amount) ?? 0;
        }

        public async Task<decimal> GetSavingsAsync(string userId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var totalIncome = await GetTotalIncomeAsync(userId, startDate, endDate);
            var totalExpenses = await GetTotalExpensesAsync(userId, startDate, endDate);
            return totalIncome - totalExpenses;
        }

        // Chart Data
        public async Task<Dictionary<string, decimal>> GetIncomeByCategory(string userId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.Incomes.AsNoTracking()
                .Include(i => i.Category)
                .Where(i => i.UserId == userId);

            if (startDate.HasValue)
            {
                query = query.Where(i => i.Date >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(i => i.Date <= endDate.Value);
            }

            return await query
                .GroupBy(i => i.Category!.Name)
                .Select(g => new { Category = g.Key, Total = g.Sum(i => i.Amount) })
                .ToDictionaryAsync(x => x.Category, x => x.Total);
        }

        public async Task<Dictionary<string, decimal>> GetExpensesByCategory(string userId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.Expenses.AsNoTracking()
                .Include(e => e.Category)
                .Where(e => e.UserId == userId);

            if (startDate.HasValue)
            {
                query = query.Where(e => e.Date >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(e => e.Date <= endDate.Value);
            }

            return await query
                .GroupBy(e => e.Category!.Name)
                .Select(g => new { Category = g.Key, Total = g.Sum(e => e.Amount) })
                .ToDictionaryAsync(x => x.Category, x => x.Total);
        }
    }
}
