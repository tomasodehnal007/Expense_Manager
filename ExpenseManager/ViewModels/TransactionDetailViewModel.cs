using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExpenseManager.Helpers;
using ExpenseManager.Models;
using ExpenseManager.Services;

namespace ExpenseManager.ViewModels;

public partial class TransactionDetailViewModel(
    ITransactionService transactionService,
    ICategoryService categoryService,
    ISessionService sessionService,
    INavigationService navigationService,
    IUiDialogService dialogService)
    : ObservableObject, IQueryAttributable
{
    private int _transactionId;

    [ObservableProperty]
    private string _amountText = string.Empty;

    [ObservableProperty]
    private DateTime _date = DateTime.Today;

    [ObservableProperty]
    private TimeSpan _time = DateTime.Now.TimeOfDay;

    [ObservableProperty]
    private string _description = string.Empty;

    [ObservableProperty]
    private string _notes = string.Empty;

    [ObservableProperty]
    private TransactionType _selectedType = TransactionType.Expense;

    [ObservableProperty]
    private Category? _selectedCategory;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _hasError;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _isEditMode;

    [ObservableProperty]
    private string _focusTarget = string.Empty;

    public ObservableCollection<Category> Categories { get; } = [];

    public List<TransactionType> TransactionTypes { get; } =
        Enum.GetValues<TransactionType>().ToList();

    public string PageTitle => IsEditMode ? "Edit Transaction" : "New Transaction";

    partial void OnIsEditModeChanged(bool value) =>
        OnPropertyChanged(nameof(PageTitle));

    partial void OnErrorMessageChanged(string value) =>
        HasError = !string.IsNullOrEmpty(value);

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("transactionId", out var value) && value is int id)
        {
            _transactionId = id;
            IsEditMode = id > 0;
        }
    }

    [RelayCommand]
    private Task GoBackAsync() => navigationService.GoBackAsync();

    [RelayCommand]
    private async Task AppearingAsync()
    {
        ErrorMessage = string.Empty;
        using var _ = new BusyScope(b => IsLoading = b);
        var userId = sessionService.CurrentUser!.Id;
        var cats = await categoryService.GetForUserAsync(userId);
        Categories.ReplaceAll(cats);

        if (IsEditMode)
        {
            var t = await transactionService.GetByIdAsync(_transactionId);
            if (t != null)
            {
                AmountText = t.Amount.ToString(CultureInfo.InvariantCulture);
                Date = t.Date.Date;
                Time = t.Date.TimeOfDay;
                Description = t.Description;
                Notes = t.Notes;
                SelectedType = t.Type;
                SelectedCategory = Categories.FirstOrDefault(c => c.Id == t.CategoryId);
            }
        }
        else
        {
            SelectedCategory = Categories.FirstOrDefault();
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        ErrorMessage = string.Empty;

        var normalized = AmountText.Replace(',', '.');
        if (!decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount) || amount <= 0)
        {
            FocusTarget = "amount";
            ErrorMessage = "Enter a valid positive amount.";
            return;
        }

        if (string.IsNullOrWhiteSpace(Description))
        {
            FocusTarget = "description";
            ErrorMessage = "Description cannot be empty.";
            return;
        }

        if (SelectedCategory == null)
        {
            ErrorMessage = "Please select a category.";
            return;
        }

        using var _ = new BusyScope(b => IsLoading = b);
        try
        {
            if (IsEditMode)
            {
                var t = await transactionService.GetByIdAsync(_transactionId);
                if (t == null)
                {
                    ErrorMessage = "Transaction no longer exists.";
                    return;
                }
                t.Amount = amount;
                t.Date = Date.Date + Time;
                t.Description = Description;
                t.Notes = Notes;
                t.Type = SelectedType;
                t.CategoryId = SelectedCategory.Id;
                await transactionService.UpdateAsync(t);
            }
            else
            {
                var t = new Transaction
                {
                    UserId = sessionService.CurrentUser!.Id,
                    Amount = amount,
                    Date = Date.Date + Time,
                    Description = Description,
                    Notes = Notes,
                    Type = SelectedType,
                    CategoryId = SelectedCategory.Id
                };
                await transactionService.CreateAsync(t);
            }

            await navigationService.GoBackAsync();
        }
        catch (Exception)
        {
            ErrorMessage = "Something went wrong. Please try again.";
        }
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        var confirmed = await dialogService.ShowConfirmAsync(
            "Delete Transaction",
            "Are you sure you want to delete this transaction?",
            "Delete",
            "Cancel");

        if (!confirmed)
        {
            return;
        }

        using var _ = new BusyScope(b => IsLoading = b);
        try
        {
            await transactionService.DeleteAsync(_transactionId);
            await navigationService.GoBackAsync();
        }
        catch (Exception)
        {
            ErrorMessage = "Something went wrong. Please try again.";
        }
    }
}