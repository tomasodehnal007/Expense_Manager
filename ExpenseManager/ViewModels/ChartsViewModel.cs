using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExpenseManager.Helpers;
using ExpenseManager.Models;
using ExpenseManager.Services;

namespace ExpenseManager.ViewModels;

public partial class ChartsViewModel(
    ITransactionService transactionService,
    ICategoryService categoryService,
    ISessionService sessionService,
    INavigationService navigationService)
    : ObservableObject
{
    private static readonly Color[] ChartColors =
    [
        Color.FromArgb("#FF5722"), Color.FromArgb("#2196F3"), Color.FromArgb("#4CAF50"),
        Color.FromArgb("#FF9800"), Color.FromArgb("#9C27B0"), Color.FromArgb("#00BCD4"),
        Color.FromArgb("#F44336"), Color.FromArgb("#8BC34A"), Color.FromArgb("#FF4081"),
        Color.FromArgb("#795548")
    ];

    [ObservableProperty]
    private ObservableCollection<CategoryBarItem> _expensesByCategory = [];

    [ObservableProperty]
    private ObservableCollection<MonthNetItem> _monthlyNetItems = [];

    [ObservableProperty]
    private string _currentBalanceText = "—";

    [ObservableProperty]
    private string _balanceChangeText = "";

    [ObservableProperty]
    private Color _balanceChangeColor = Colors.White;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _hasExpenseData;

    [ObservableProperty]
    private bool _hasBalanceData;

    [RelayCommand]
    private Task GoBackAsync() => navigationService.GoBackAsync();

    [RelayCommand]
    private async Task AppearingAsync()
    {
        using var _ = new BusyScope(b => IsLoading = b);
        var userId = sessionService.CurrentUser!.Id;
        var transactions = (await transactionService.GetForUserAsync(userId)).ToList();
        var categories = (await categoryService.GetForUserAsync(userId))
            .ToDictionary(c => c.Id, c => c.Name);

        BuildExpensesByCategory(transactions, categories);
        BuildMonthlyNet(transactions);
        BuildBalanceStats(transactions);
    }

    private void BuildExpensesByCategory(List<Transaction> transactions, Dictionary<int, string> categories)
    {
        var byCategory = transactions
            .Where(t => t.Type == TransactionType.Expense)
            .GroupBy(t => t.CategoryId)
            .Select(g => (CategoryId: g.Key, Total: g.Sum(t => t.Amount)))
            .OrderByDescending(x => x.Total)
            .ToList();

        HasExpenseData = byCategory.Count > 0;
        if (!HasExpenseData)
        {
            ExpensesByCategory = [];
            return;
        }

        var max = byCategory.First().Total;
        ExpensesByCategory = new ObservableCollection<CategoryBarItem>(
            byCategory.Select((x, i) => new CategoryBarItem
            {
                Name = categories.GetValueOrDefault(x.CategoryId, "Unknown"),
                AmountText = $"{x.Total:N0}",
                Fraction = max > 0 ? (double)(x.Total / max) : 0,
                BarColor = ChartColors[i % ChartColors.Length]
            })
        );
    }

    private void BuildMonthlyNet(List<Transaction> transactions)
    {
        var today = DateTime.Today;
        var firstMonth = new DateTime(today.Year, today.Month, 1).AddMonths(-5);
        var netByMonth = transactions
            .Where(t => t.Date >= firstMonth)
            .GroupBy(t => (t.Date.Year, t.Date.Month))
            .ToDictionary(g => g.Key, g => g.Sum(t => t.SignedAmount));

        MonthlyNetItems = new ObservableCollection<MonthNetItem>(
            Enumerable.Range(0, 6).Select(i =>
            {
                var month = firstMonth.AddMonths(i);
                netByMonth.TryGetValue((month.Year, month.Month), out var net);
                var positive = net >= 0;
                return new MonthNetItem
                {
                    Month = month.ToString("MMM"),
                    NetText = $"{(positive ? "+" : "")}{net:N0}",
                    CardBackground = positive ? Color.FromArgb("#1A3728") : Color.FromArgb("#3A1E1E"),
                    AmountColor = positive ? Color.FromArgb("#4CAF50") : Color.FromArgb("#F44336")
                };
            })
        );
    }

    private void BuildBalanceStats(List<Transaction> transactions)
    {
        HasBalanceData = transactions.Count > 0;
        if (!HasBalanceData)
        {
            CurrentBalanceText = "—";
            BalanceChangeText = "";
            BalanceChangeColor = Colors.White;
            return;
        }

        var current = transactions.Sum(t => t.SignedAmount);
        var cutoff = DateTime.Today.AddDays(-30);
        var balanceBefore = transactions
            .Where(t => t.Date.Date < cutoff)
            .Sum(t => t.SignedAmount);
        var change = current - balanceBefore;

        CurrentBalanceText = $"{current:N2}";
        BalanceChangeText = $"{(change >= 0 ? "+" : "")}{change:N2} vs. last 30 days";
        BalanceChangeColor = change >= 0 ? Color.FromArgb("#4CAF50") : Color.FromArgb("#F44336");
    }
}
