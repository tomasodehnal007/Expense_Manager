namespace ExpenseManager.Services;

public sealed class UiDialogService : IUiDialogService
{
    public Task<string?> ShowActionSheetAsync(string title, string cancel, string? destruction, params string[] buttons) =>
        Shell.Current.DisplayActionSheetAsync(title, cancel, destruction, buttons);

    public Task ShowAlertAsync(string title, string message, string cancel) =>
        Shell.Current.DisplayAlertAsync(title, message, cancel);

    public Task<bool> ShowConfirmAsync(string title, string message, string accept, string cancel) =>
        Shell.Current.DisplayAlertAsync(title, message, accept, cancel);
}
