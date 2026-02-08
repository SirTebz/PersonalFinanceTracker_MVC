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

            var date = DateTime.Parse(selectedMonth + "-01");
            var startDate = new DateTime(date.Year, date.Month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var model = new DashboardViewModel
            {
                SelectedMonth = selectedMonth,
                TotalIncome = await _financeService.GetTotalIncomeAsync(userId, startDate, endDate),
                TotalExpenses = await _financeService.GetTotalExpensesAsync(userId, startDate, endDate),
                IncomeByCategory = await _financeService.GetIncomeByCategory(userId, startDate, endDate),
                ExpensesByCategory = await _financeService.GetExpensesByCategory(userId, startDate, endDate)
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
