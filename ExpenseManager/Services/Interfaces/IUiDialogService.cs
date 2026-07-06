namespace ExpenseManager.Services;

public interface IUiDialogService
{
    Task<string?> ShowActionSheetAsync(string title, string cancel, string? destruction, params string[] buttons);
    Task ShowAlertAsync(string title, string message, string cancel);
    Task<bool> ShowConfirmAsync(string title, string message, string accept, string cancel);
}
