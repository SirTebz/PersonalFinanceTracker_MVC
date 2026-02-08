using Microsoft.EntityFrameworkCore;
using PersonalFinanceTracker.Data;
using PersonalFinanceTracker.Models;

namespace PersonalFinanceTracker.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _context;

        public CategoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetCategoriesAsync(string userId, CategoryType? type = null)
        {
            var query = _context.Categories.Where(c => c.UserId == userId);

            if (type.HasValue)
            {
                query = query.Where(c => c.Type == type.Value);
            }

            return await query.OrderBy(c => c.Name).ToListAsync();
        }

        public async Task<Category?> GetCategoryByIdAsync(int id, string userId)
        {
            return await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
        }

        public async Task<bool> CreateCategoryAsync(Category category)
        {
            // Check for duplicate
            var exists = await _context.Categories
                .AnyAsync(c => c.UserId == category.UserId &&
                              c.Name == category.Name &&
                              c.Type == category.Type);

            if (exists)
            {
                return false;
            }

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateCategoryAsync(Category category)
        {
            // Check for duplicate (excluding current category)
            var exists = await _context.Categories
                .AnyAsync(c => c.UserId == category.UserId &&
                              c.Name == category.Name &&
                              c.Type == category.Type &&
                              c.Id != category.Id);

            if (exists)
            {
                return false;
            }

            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteCategoryAsync(int id, string userId)
        {
            var category = await GetCategoryByIdAsync(id, userId);
            if (category == null)
            {
                return false;
            }

            // Check if category is in use
            var inUseIncome = await _context.Incomes.AnyAsync(i => i.CategoryId == id);
            var inUseExpense = await _context.Expenses.AnyAsync(e => e.CategoryId == id);

            if (inUseIncome || inUseExpense)
            {
                return false; // Cannot delete category in use
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
