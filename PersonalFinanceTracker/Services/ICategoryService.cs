using PersonalFinanceTracker.Models;

namespace PersonalFinanceTracker.Services
{
    public interface ICategoryService
    {
        Task<List<Category>> GetCategoriesAsync(string userId, CategoryType? type = null);
        Task<Category?> GetCategoryByIdAsync(int id, string userId);
        Task<bool> CreateCategoryAsync(Category category);
        Task<bool> UpdateCategoryAsync(Category category);
        Task<bool> DeleteCategoryAsync(int id, string userId);
    }
}
