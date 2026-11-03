using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PersonalFinanceTracker.Models;
using PersonalFinanceTracker.Services;
using System.Security.Claims;

namespace PersonalFinanceTracker.Controllers
{
    [Authorize]
    public class ExpenseController : Controller
    {
        private readonly IFinanceService _financeService;
        private readonly ICategoryService _categoryService;

        public ExpenseController(IFinanceService financeService, ICategoryService categoryService)
        {
            _financeService = financeService;
            _categoryService = categoryService;
        }

        // GET: Expense
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var expenses = await _financeService.GetExpensesAsync(userId);
            return View(expenses);
        }

        // GET: Expense/Create
        public async Task<IActionResult> Create()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await PopulateCategoriesDropDown(userId);
            return View();
        }

        // POST: Expense/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Expense expense)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            if (ModelState.IsValid)
            {
                if (!await IsValidCategoryAsync(expense.CategoryId))
                {
                    ModelState.AddModelError(nameof(expense.CategoryId), "Select one of your expense categories.");
                    await PopulateCategoriesDropDown(userId);
                    return View(expense);
                }
                expense.UserId = userId;
                await _financeService.CreateExpenseAsync(expense);
                TempData["Success"] = "Expense added successfully.";
                return RedirectToAction(nameof(Index));
            }

            await PopulateCategoriesDropDown(userId);
            return View(expense);
        }

        // GET: Expense/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var expense = await _financeService.GetExpenseByIdAsync(id, userId);

            if (expense == null)
            {
                return NotFound();
            }

            await PopulateCategoriesDropDown(userId, expense.CategoryId);
            return View(expense);
        }

        // POST: Expense/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Expense expense)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            if (id != expense.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingExpense = await _financeService.GetExpenseByIdAsync(id, userId);
                if (existingExpense == null)
                {
                    return NotFound();
                }

                if (!await IsValidCategoryAsync(expense.CategoryId))
                {
                    ModelState.AddModelError(nameof(expense.CategoryId), "Select one of your expense categories.");
                    await PopulateCategoriesDropDown(userId, expense.CategoryId);
                    return View(expense);
                }

                existingExpense.Amount = expense.Amount;
                existingExpense.Date = expense.Date;
                existingExpense.Description = expense.Description;
                existingExpense.CategoryId = expense.CategoryId;

                await _financeService.UpdateExpenseAsync(existingExpense);
                TempData["Success"] = "Expense updated successfully.";
                return RedirectToAction(nameof(Index));
            }

            await PopulateCategoriesDropDown(userId, expense.CategoryId);
            return View(expense);
        }

        // GET: Expense/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var expense = await _financeService.GetExpenseByIdAsync(id, userId);

            if (expense == null)
            {
                return NotFound();
            }

            return View(expense);
        }

        // POST: Expense/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await _financeService.DeleteExpenseAsync(id, userId);
            TempData["Success"] = "Expense deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateCategoriesDropDown(string userId, int? selectedCategoryId = null)
        {
            var categories = await _categoryService.GetCategoriesAsync(userId, CategoryType.Expense);
            ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedCategoryId);
        }

        private async Task<bool> IsValidCategoryAsync(int categoryId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var category = await _categoryService.GetCategoryByIdAsync(categoryId, userId);
            return category?.Type == CategoryType.Expense;
        }
    }
}
