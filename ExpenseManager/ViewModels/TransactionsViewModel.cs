using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExpenseManager.Helpers;
using ExpenseManager.Models;
using ExpenseManager.Services;
using ExpenseManager.Views;

namespace ExpenseManager.ViewModels;

public partial class TransactionsViewModel : ObservableObject
{
    private readonly ITransactionService _transactionService;
    private readonly ICategoryService _categoryService;
    private readonly ITransactionFilterService _filterService;
    private readonly ISessionService _sessionService;
    private readonly INavigationService _navigationService;

    private List<Transaction> _allTransactions = [];

    private static readonly Category AllCategories = new() { Id = 0, Name = "All categories" };

    public TransactionsViewModel(
        ITransactionService transactionService,
        ICategoryService categoryService,
        ITransactionFilterService filterService,
        ISessionService sessionService,
        INavigationService navigationService)
    {
        _transactionService = transactionService;
        _categoryService = categoryService;
        _filterService = filterService;
        _sessionService = sessionService;
        _navigationService = navigationService;

        YearOptions = new List<FilterOption<int>> { new("All", null) }
            .Concat(Enumerable.Range(DateTime.Today.Year - 4, 5).Reverse()
                .Select(y => new FilterOption<int>(y.ToString(), y)))
            .ToList();

        _selectedTypeOption = TypeOptions[0];
        _selectedYearOption = YearOptions[0];
        _selectedMonthOption = MonthOptions[0];
    }

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _hasNoTransactions;

    [ObservableProperty]
    private Category _selectedCategory = AllCategories;

    [ObservableProperty]
    private FilterOption<TransactionType> _selectedTypeOption;

    [ObservableProperty]
    private FilterOption<int> _selectedYearOption;

    [ObservableProperty]
    private FilterOption<int> _selectedMonthOption;

    [ObservableProperty]
    private IReadOnlyList<Transaction> _transactions = [];

    public ObservableCollection<Category> FilterCategories { get; } = new();

    public List<FilterOption<TransactionType>> TypeOptions { get; } =
    [
        new("All", null),
        new("Income", TransactionType.Income),
        new("Expense", TransactionType.Expense),
    ];

    public List<FilterOption<int>> YearOptions { get; }

    public List<FilterOption<int>> MonthOptions { get; } =
        new[] { new FilterOption<int>("All", null) }
            .Concat(Enumerable.Range(1, 12).Select(m =>
                new FilterOption<int>(CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(m), m)))
            .ToList();

    public bool IsMonthEnabled => SelectedYearOption?.Value != null;

    partial void OnSelectedCategoryChanged(Category value) => ApplyFilter();
    partial void OnSelectedTypeOptionChanged(FilterOption<TransactionType> value) => ApplyFilter();

    partial void OnSelectedYearOptionChanged(FilterOption<int> value)
    {
        if (value?.Value == null)
        {
            SelectedMonthOption = MonthOptions[0];
        }
        OnPropertyChanged(nameof(IsMonthEnabled));
        ApplyFilter();
    }

    partial void OnSelectedMonthOptionChanged(FilterOption<int> value) => ApplyFilter();

    [RelayCommand]
    private Task GoBackAsync() => _navigationService.GoBackAsync();

    [RelayCommand]
    private async Task AppearingAsync()
    {
        using var _ = new BusyScope(b => IsLoading = b);
        var cats = await _categoryService.GetForUserAsync(_sessionService.CurrentUser!.Id);
        FilterCategories.ReplaceAll(new[] { AllCategories }.Concat(cats));

        if (!FilterCategories.Contains(SelectedCategory))
        {
            SelectedCategory = AllCategories;
        }

        _allTransactions = (await _transactionService.GetForUserAsync(_sessionService.CurrentUser!.Id))
            .OrderByDescending(t => t.Date)
            .ToList();

        ApplyFilter();
    }

    private void ApplyFilter()
    {
        var filter = new FilterParams
        {
            CategoryId = SelectedCategory?.Id > 0 ? SelectedCategory.Id : null,
            Type = SelectedTypeOption?.Value,
            Year = SelectedYearOption?.Value,
            Month = SelectedMonthOption?.Value
        };

        Transactions = _filterService.Filter(_allTransactions, filter).ToList();
        HasNoTransactions = Transactions.Count == 0;
    }

    [RelayCommand]
    private Task AddTransactionAsync() =>
        _navigationService.GoToAsync(nameof(TransactionDetailPage));

    [RelayCommand]
    private Task SelectTransactionAsync(Transaction transaction) =>
        _navigationService.GoToAsync(nameof(TransactionDetailPage),
            new Dictionary<string, object> { { "transactionId", transaction.Id } });
}
