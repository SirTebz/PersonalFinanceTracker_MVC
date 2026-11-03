using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PersonalFinanceTracker.Models;
using PersonalFinanceTracker.Services;
using System.Security.Claims;

namespace PersonalFinanceTracker.Controllers
{
    [Authorize]
    public class IncomeController : Controller
    {
        private readonly IFinanceService _financeService;
        private readonly ICategoryService _categoryService;

        public IncomeController(IFinanceService financeService, ICategoryService categoryService)
        {
            _financeService = financeService;
            _categoryService = categoryService;
        }

        // GET: Income
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var incomes = await _financeService.GetIncomesAsync(userId);
            return View(incomes);
        }

        // GET: Income/Create
        public async Task<IActionResult> Create()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await PopulateCategoriesDropDown(userId);
            return View();
        }

        // POST: Income/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Income income)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            if (ModelState.IsValid)
            {
                if (!await IsValidCategoryAsync(expenseCategoryId: income.CategoryId))
                {
                    ModelState.AddModelError(nameof(income.CategoryId), "Select one of your income categories.");
                    await PopulateCategoriesDropDown(userId);
                    return View(income);
                }
                income.UserId = userId;
                await _financeService.CreateIncomeAsync(income);
                TempData["Success"] = "Income added successfully.";
                return RedirectToAction(nameof(Index));
            }

            await PopulateCategoriesDropDown(userId);
            return View(income);
        }

        // GET: Income/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var income = await _financeService.GetIncomeByIdAsync(id, userId);

            if (income == null)
            {
                return NotFound();
            }

            await PopulateCategoriesDropDown(userId, income.CategoryId);
            return View(income);
        }

        // POST: Income/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Income income)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            if (id != income.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingIncome = await _financeService.GetIncomeByIdAsync(id, userId);
                if (existingIncome == null)
                {
                    return NotFound();
                }

                if (!await IsValidCategoryAsync(expenseCategoryId: income.CategoryId))
                {
                    ModelState.AddModelError(nameof(income.CategoryId), "Select one of your income categories.");
                    await PopulateCategoriesDropDown(userId, income.CategoryId);
                    return View(income);
                }

                existingIncome.Amount = income.Amount;
                existingIncome.Date = income.Date;
                existingIncome.Description = income.Description;
                existingIncome.CategoryId = income.CategoryId;

                await _financeService.UpdateIncomeAsync(existingIncome);
                TempData["Success"] = "Income updated successfully.";
                return RedirectToAction(nameof(Index));
            }

            await PopulateCategoriesDropDown(userId, income.CategoryId);
            return View(income);
        }

        // GET: Income/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var income = await _financeService.GetIncomeByIdAsync(id, userId);

            if (income == null)
            {
                return NotFound();
            }

            return View(income);
        }

        // POST: Income/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await _financeService.DeleteIncomeAsync(id, userId);
            TempData["Success"] = "Income deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateCategoriesDropDown(string userId, int? selectedCategoryId = null)
        {
            var categories = await _categoryService.GetCategoriesAsync(userId, CategoryType.Income);
            ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedCategoryId);
        }

        private async Task<bool> IsValidCategoryAsync(int expenseCategoryId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var category = await _categoryService.GetCategoryByIdAsync(expenseCategoryId, userId);
            return category?.Type == CategoryType.Income;
        }
    }
}
