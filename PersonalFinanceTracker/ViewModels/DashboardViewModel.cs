namespace PersonalFinanceTracker.ViewModels
{
    public class DashboardViewModel
    {
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal Savings { get; set; }
        public string SelectedMonth { get; set; } = DateTime.Today.ToString("yyyy-MM");

        public Dictionary<string, decimal> IncomeByCategory { get; set; } = new();
        public Dictionary<string, decimal> ExpensesByCategory { get; set; } = new();

        // For Chart.js
        public List<string> ChartLabels { get; set; } = new();
        public List<decimal> ChartIncomeData { get; set; } = new();
        public List<decimal> ChartExpenseData { get; set; } = new();
    }
}
