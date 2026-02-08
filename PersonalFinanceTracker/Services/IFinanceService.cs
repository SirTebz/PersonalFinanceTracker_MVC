using PersonalFinanceTracker.Models;

namespace PersonalFinanceTracker.Services
{
    public interface IFinanceService
    {
        // Income Methods
        Task<List<Income>> GetIncomesAsync(string userId, DateTime? startDate = null, DateTime? endDate = null);
        Task<Income?> GetIncomeByIdAsync(int id, string userId);
        Task CreateIncomeAsync(Income income);
        Task UpdateIncomeAsync(Income income);
        Task DeleteIncomeAsync(int id, string userId);

        // Expense Methods
        Task<List<Expense>> GetExpensesAsync(string userId, DateTime? startDate = null, DateTime? endDate = null);
        Task<Expense?> GetExpenseByIdAsync(int id, string userId);
        Task CreateExpenseAsync(Expense expense);
        Task UpdateExpenseAsync(Expense expense);
        Task DeleteExpenseAsync(int id, string userId);

        // Dashboard Calculations
        Task<decimal> GetTotalIncomeAsync(string userId, DateTime? startDate = null, DateTime? endDate = null);
        Task<decimal> GetTotalExpensesAsync(string userId, DateTime? startDate = null, DateTime? endDate = null);
        Task<decimal> GetSavingsAsync(string userId, DateTime? startDate = null, DateTime? endDate = null);

        // Chart Data
        Task<Dictionary<string, decimal>> GetIncomeByCategory(string userId, DateTime? startDate = null, DateTime? endDate = null);
        Task<Dictionary<string, decimal>> GetExpensesByCategory(string userId, DateTime? startDate = null, DateTime? endDate = null);
    }
}
