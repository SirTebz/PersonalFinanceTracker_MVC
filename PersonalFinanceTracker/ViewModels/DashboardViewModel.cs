namespace PersonalFinanceTracker.ViewModels
{
    public class DashboardViewModel
    {
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal Savings { get; set; }
        public decimal SavingsRate => TotalIncome == 0 ? 0 : Math.Round((Savings / TotalIncome) * 100, 1);
        public int TransactionCount { get; set; }
        public string SelectedMonth { get; set; } = DateTime.Today.ToString("yyyy-MM");

        public Dictionary<string, decimal> IncomeByCategory { get; set; } = new();
        public Dictionary<string, decimal> ExpensesByCategory { get; set; } = new();

        // For Chart.js
        public List<string> ChartLabels { get; set; } = new();
        public List<decimal> ChartIncomeData { get; set; } = new();
        public List<decimal> ChartExpenseData { get; set; } = new();
        public List<DashboardTransactionViewModel> RecentTransactions { get; set; } = new();
    }

    public class DashboardTransactionViewModel
    {
        public string Type { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string Category { get; init; } = "Uncategorised";
        public DateTime Date { get; init; }
        public decimal Amount { get; init; }
    }
}
