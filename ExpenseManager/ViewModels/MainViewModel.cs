using System.Collections.ObjectModel;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExpenseManager.Helpers;
using ExpenseManager.Models;
using ExpenseManager.Services;
using ExpenseManager.Views;

namespace ExpenseManager.ViewModels;

public partial class MainViewModel(
    ISessionService sessionService,
    ITransactionService transactionService,
    IImportExportService importExportService,
    INavigationService navigationService,
    IUiDialogService dialogService,
    IJsonFileService jsonFileService)
    : ObservableObject
{
    [ObservableProperty]
    private string _welcomeMessage = string.Empty;

    [ObservableProperty]
    private decimal _balance;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _hasNoTransactions;

    [ObservableProperty]
    private bool _isImportExportLoading;

    public ObservableCollection<Transaction> RecentTransactions { get; } = new();

    [RelayCommand]
    private async Task AppearingAsync()
    {
        var user = sessionService.CurrentUser;
        if (user is null)
        {
            await navigationService.GoToAsync("//login");
            return;
        }

        WelcomeMessage = $"Hello, {user.Username}!";
        await LoadDataAsync();
    }

    private async Task<int?> GetUserIdAsync()
    {
        var user = sessionService.CurrentUser;
        if (user is not null) return user.Id;
        await navigationService.GoToAsync("//login");
        return null;
    }

    private async Task LoadDataAsync()
    {
        var userId = await GetUserIdAsync();
        if (userId is null)
        {
            return;
        }

        using var _ = new BusyScope(b => IsLoading = b);
        Balance = await transactionService.GetBalanceAsync(userId.Value);
        var recent = await transactionService.GetRecentAsync(userId.Value, 10);
        RecentTransactions.ReplaceAll(recent);
        HasNoTransactions = RecentTransactions.Count == 0;
    }

    [RelayCommand]
    private Task GoToProfileAsync() =>
        navigationService.GoToAsync(nameof(ProfilePage));

    [RelayCommand]
    private Task GoToTransactionsAsync() =>
        navigationService.GoToAsync(nameof(TransactionsPage));

    [RelayCommand]
    private Task GoToCategoriesAsync() =>
        navigationService.GoToAsync(nameof(CategoriesPage));

    [RelayCommand]
    private Task GoToChartsAsync() =>
        navigationService.GoToAsync(nameof(ChartsPage));

    [RelayCommand]
    private Task AddTransactionAsync() =>
        navigationService.GoToAsync(nameof(TransactionDetailPage));

    [RelayCommand]
    private Task SelectTransactionAsync(Transaction transaction) =>
        navigationService.GoToAsync(nameof(TransactionDetailPage),
            new Dictionary<string, object> { { "transactionId", transaction.Id } });

    [RelayCommand]
    private async Task ExportAsync()
    {
        var choice = await dialogService.ShowActionSheetAsync("Export transactions", "Cancel", null, "All", "Income", "Expense");
        if (choice is null or "Cancel")
        {
            return;
        }

        using var _ = new BusyScope(b => IsImportExportLoading = b);
        try
        {
            TransactionType? typeFilter = choice switch
            {
                "Income" => TransactionType.Income,
                "Expense" => TransactionType.Expense,
                _ => null
            };
            var userId = await GetUserIdAsync();
            if (userId is null)
            {
                return;
            }

            var json = await importExportService.ExportToJsonAsync(userId.Value, typeFilter);

            var saved = await jsonFileService.SaveJsonAsync("transactions.json", json, CancellationToken.None);
            if (saved)
            {
                await dialogService.ShowAlertAsync("Export", "Transactions exported successfully.", "OK");
            }
        }
        catch (Exception ex)
        {
            await dialogService.ShowAlertAsync("Export failed", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task ImportAsync()
    {
        using var _ = new BusyScope(b => IsImportExportLoading = b);
        try
        {
            var json = await jsonFileService.PickJsonAsync();
            if (json is null)
            {
                return;
            }

            var userId = await GetUserIdAsync();
            if (userId is null)
            {
                return;
            }

            var result = await importExportService.ImportAsync(json, userId.Value);

            var parts = new List<string> { $"Imported {result.Imported} transaction(s)." };
            if (result.Duplicates > 0)
            {
                parts.Add($"Skipped {result.Duplicates} duplicate(s).");
            }
            if (result.Invalid > 0)
            {
                parts.Add($"Skipped {result.Invalid} invalid row(s).");
            }
            var message = string.Join(" ", parts);

            await dialogService.ShowAlertAsync("Import", message, "OK");
            await LoadDataAsync();
        }
        catch (JsonException)
        {
            await dialogService.ShowAlertAsync("Import", "Imported 0 transaction(s). The file is not valid JSON.", "OK");
        }
        catch (Exception ex)
        {
            await dialogService.ShowAlertAsync("Import failed", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        sessionService.ClearCurrentUser();
        await navigationService.GoToAsync("//login");
    }
}
