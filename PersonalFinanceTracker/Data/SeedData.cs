using Microsoft.EntityFrameworkCore;
using PersonalFinanceTracker.Models;

namespace PersonalFinanceTracker.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

            // Ensure database is created
            await context.Database.EnsureCreatedAsync();
        }

        public static async Task SeedUserCategoriesAsync(ApplicationDbContext context, string userId)
        {
            // Check if user already has categories
            if (await context.Categories.AnyAsync(c => c.UserId == userId))
            {
                return;
            }

            var defaultCategories = new List<Category>
        {
            // Income Categories
            new Category { Name = "Salary", Type = CategoryType.Income, UserId = userId },
            new Category { Name = "Freelance", Type = CategoryType.Income, UserId = userId },
            new Category { Name = "Business", Type = CategoryType.Income, UserId = userId },
            new Category { Name = "Investments", Type = CategoryType.Income, UserId = userId },
            new Category { Name = "Rental Income", Type = CategoryType.Income, UserId = userId },
            new Category { Name = "Other Income", Type = CategoryType.Income, UserId = userId },

            // Expense Categories
            new Category { Name = "Rent/Mortgage", Type = CategoryType.Expense, UserId = userId },
            new Category { Name = "Groceries", Type = CategoryType.Expense, UserId = userId },
            new Category { Name = "Transport", Type = CategoryType.Expense, UserId = userId },
            new Category { Name = "Utilities", Type = CategoryType.Expense, UserId = userId },
            new Category { Name = "Entertainment", Type = CategoryType.Expense, UserId = userId },
            new Category { Name = "Healthcare", Type = CategoryType.Expense, UserId = userId },
            new Category { Name = "Education", Type = CategoryType.Expense, UserId = userId },
            new Category { Name = "Insurance", Type = CategoryType.Expense, UserId = userId },
            new Category { Name = "Clothing", Type = CategoryType.Expense, UserId = userId },
            new Category { Name = "Dining Out", Type = CategoryType.Expense, UserId = userId },
            new Category { Name = "Other Expenses", Type = CategoryType.Expense, UserId = userId }
        };

            context.Categories.AddRange(defaultCategories);
            await context.SaveChangesAsync();
        }
    }
}
