using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalFinanceTracker.Services;
using PersonalFinanceTracker.ViewModels;
using System.Security.Claims;

namespace PersonalFinanceTracker.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IFinanceService _financeService;

        public DashboardController(IFinanceService financeService)
        {
            _financeService = financeService;
        }

        public async Task<IActionResult> Index(string? selectedMonth)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            // Default to current month if not specified
            if (string.IsNullOrEmpty(selectedMonth))
            {
                selectedMonth = DateTime.Today.ToString("yyyy-MM");
            }

            if (!DateTime.TryParseExact(selectedMonth + "-01", "yyyy-MM-dd", null,
                    System.Globalization.DateTimeStyles.None, out var date))
            {
                TempData["Error"] = "Please select a valid month.";
                return RedirectToAction(nameof(Index));
            }
            var startDate = new DateTime(date.Year, date.Month, 1);
            var endDate = startDate.AddMonths(1);

            var incomes = await _financeService.GetIncomesAsync(userId, startDate, endDate.AddTicks(-1));
            var expenses = await _financeService.GetExpensesAsync(userId, startDate, endDate.AddTicks(-1));

            var model = new DashboardViewModel
            {
                SelectedMonth = selectedMonth,
                TotalIncome = incomes.Sum(i => i.Amount),
                TotalExpenses = expenses.Sum(e => e.Amount),
                IncomeByCategory = incomes.GroupBy(i => i.Category?.Name ?? "Uncategorised").ToDictionary(g => g.Key, g => g.Sum(x => x.Amount)),
                ExpensesByCategory = expenses.GroupBy(e => e.Category?.Name ?? "Uncategorised").ToDictionary(g => g.Key, g => g.Sum(x => x.Amount)),
                TransactionCount = incomes.Count + expenses.Count,
                RecentTransactions = incomes.Select(i => new DashboardTransactionViewModel { Type = "Income", Description = i.Description, Category = i.Category?.Name ?? "Uncategorised", Date = i.Date, Amount = i.Amount })
                    .Concat(expenses.Select(e => new DashboardTransactionViewModel { Type = "Expense", Description = e.Description, Category = e.Category?.Name ?? "Uncategorised", Date = e.Date, Amount = -e.Amount }))
                    .OrderByDescending(x => x.Date).Take(6).ToList()
            };

            model.Savings = model.TotalIncome - model.TotalExpenses;

            // Prepare chart data
            var allCategories = model.IncomeByCategory.Keys
                .Union(model.ExpensesByCategory.Keys)
                .Distinct()
                .ToList();

            model.ChartLabels = allCategories;
            model.ChartIncomeData = allCategories.Select(c => model.IncomeByCategory.GetValueOrDefault(c, 0)).ToList();
            model.ChartExpenseData = allCategories.Select(c => model.ExpensesByCategory.GetValueOrDefault(c, 0)).ToList();

            return View(model);
        }
    }
}
