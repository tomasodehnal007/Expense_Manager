using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExpenseManager.Database;
using ExpenseManager.Helpers;
using ExpenseManager.Services;

namespace ExpenseManager.ViewModels;

public partial class LoginViewModel(
    IDatabaseInitializer databaseInitializer,
    IAuthService authService,
    ISessionService sessionService,
    INavigationService navigationService)
    : ObservableObject
{
    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private string _username = string.Empty;

    [ObservableProperty]
    private string? _phoneNumber;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _hasError;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _focusTarget = string.Empty;

    [ObservableProperty]
    private bool _isLoginMode = true;

    public bool IsRegisterMode => !IsLoginMode;

    public string FormSubtitle => IsLoginMode ? "Sign in to your account" : "Create a new account";

    partial void OnErrorMessageChanged(string value)
    {
        HasError = !string.IsNullOrEmpty(value);
    }

    partial void OnIsLoadingChanged(bool value)
    {
        LoginCommand.NotifyCanExecuteChanged();
        RegisterCommand.NotifyCanExecuteChanged();
    }

    partial void OnIsLoginModeChanged(bool value)
    {
        OnPropertyChanged(nameof(IsRegisterMode));
        OnPropertyChanged(nameof(FormSubtitle));
    }

    [RelayCommand]
    private async Task InitializeAsync() => await databaseInitializer.InitializeAsync();

    [RelayCommand(CanExecute = nameof(CanSubmit))]
    private async Task LoginAsync()
    {
        ErrorMessage = string.Empty;
        using var _ = new BusyScope(b => IsLoading = b);
        try
        {
            var user = await authService.LoginAsync(Email, Password);
            if (user == null)
            {
                FocusTarget = "email";
                ErrorMessage = "Invalid email or password.";
                return;
            }
            sessionService.SetCurrentUser(user);
            await navigationService.GoToAsync("//main");
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand(CanExecute = nameof(CanSubmit))]
    private async Task RegisterAsync()
    {
        ErrorMessage = string.Empty;
        using var _ = new BusyScope(b => IsLoading = b);
        try
        {
            var phone = string.IsNullOrWhiteSpace(PhoneNumber) ? null : PhoneNumber;
            var user = await authService.RegisterAsync(Username, Email, Password, phone);
            sessionService.SetCurrentUser(user);
            await navigationService.GoToAsync("//main");
        }
        catch (DomainException ex)
        {
            FocusTarget = ex.FieldName ?? "email";
            ErrorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    private void ToggleMode()
    {
        IsLoginMode = !IsLoginMode;
        ErrorMessage = string.Empty;
        FocusTarget = IsRegisterMode ? "username" : "email";
    }

    private bool CanSubmit() => !IsLoading;
}
