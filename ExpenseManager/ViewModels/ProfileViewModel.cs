using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExpenseManager.Helpers;
using ExpenseManager.Services;

namespace ExpenseManager.ViewModels;

public partial class ProfileViewModel(
    ISessionService sessionService,
    IUserService userService,
    INavigationService navigationService,
    IUiDialogService dialogService)
    : ObservableObject
{
    public enum ProfileSection { None, Account, Password, Phone }

    [ObservableProperty]
    private string _currentUsername = string.Empty;

    [ObservableProperty]
    private string _currentEmail = string.Empty;

    [ObservableProperty]
    private string _currentPhone = string.Empty;

    [ObservableProperty]
    private string _newUsername = string.Empty;

    [ObservableProperty]
    private string _newEmail = string.Empty;

    [ObservableProperty]
    private string _newPhone = string.Empty;

    [ObservableProperty]
    private string _currentPassword = string.Empty;

    [ObservableProperty]
    private string _newPassword = string.Empty;

    [ObservableProperty]
    private string _confirmPassword = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasAccountError), nameof(HasPasswordError), nameof(HasPhoneError))]
    private bool _hasError;

    [ObservableProperty]
    private string _successMessage = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasAccountSuccess), nameof(HasPasswordSuccess), nameof(HasPhoneSuccess))]
    private bool _hasSuccess;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _focusTarget = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasAccountError), nameof(HasPasswordError), nameof(HasPhoneError))]
    [NotifyPropertyChangedFor(nameof(HasAccountSuccess), nameof(HasPasswordSuccess), nameof(HasPhoneSuccess))]
    private ProfileSection _activeSection = ProfileSection.None;

    public bool HasAccountError => HasError && ActiveSection == ProfileSection.Account;
    public bool HasPasswordError => HasError && ActiveSection == ProfileSection.Password;
    public bool HasPhoneError => HasError && ActiveSection == ProfileSection.Phone;

    public bool HasAccountSuccess => HasSuccess && ActiveSection == ProfileSection.Account;
    public bool HasPasswordSuccess => HasSuccess && ActiveSection == ProfileSection.Password;
    public bool HasPhoneSuccess => HasSuccess && ActiveSection == ProfileSection.Phone;

    partial void OnErrorMessageChanged(string value)
    {
        HasError = !string.IsNullOrEmpty(value);
        if (HasError)
        {
            HasSuccess = false;
        }
    }

    partial void OnSuccessMessageChanged(string value)
    {
        HasSuccess = !string.IsNullOrEmpty(value);
        if (HasSuccess)
        {
            HasError = false;
        }
    }

    [RelayCommand]
    private Task GoBackAsync() => navigationService.GoBackAsync();

    [RelayCommand]
    private async Task AppearingAsync()
    {
        var user = sessionService.CurrentUser;
        if (user is null)
        {
            await navigationService.GoToAsync("//login");
            return;
        }

        CurrentUsername = user.Username;
        CurrentEmail = user.Email;
        CurrentPhone = user.PhoneNumber ?? string.Empty;
        ClearFields();
    }

    private void ClearFields()
    {
        NewUsername = string.Empty;
        NewEmail = string.Empty;
        NewPhone = string.Empty;
        CurrentPassword = string.Empty;
        NewPassword = string.Empty;
        ConfirmPassword = string.Empty;
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;
        ActiveSection = ProfileSection.None;
    }

    private void ClearMessages()
    {
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;
    }

    private void BeginSave(ProfileSection section)
    {
        ActiveSection = section;
        ClearMessages();
    }

    private void HandleSaveException(Exception ex)
    {
        if (ex is DomainException domain)
        {
            FocusTarget = domain.FieldName ?? string.Empty;
            ErrorMessage = domain.Message;
        }
        else
        {
            ErrorMessage = "Something went wrong. Please try again.";
        }
    }

    private async Task<int?> GetUserIdAsync()
    {
        var user = sessionService.CurrentUser;
        if (user is null)
        {
            await navigationService.GoToAsync("//login");
            return null;
        }

        return user.Id;
    }

    [RelayCommand]
    private async Task SaveAccountAsync()
    {
        BeginSave(ProfileSection.Account);

        var saveUsername = !string.IsNullOrWhiteSpace(NewUsername);
        var saveEmail = !string.IsNullOrWhiteSpace(NewEmail);

        if (!saveUsername && !saveEmail)
        {
            return;
        }

        if (saveEmail && !ValidationHelper.IsValidEmail(NewEmail))
        {
            FocusTarget = "email";
            ErrorMessage = "Invalid email format.";
            return;
        }

        var userId = await GetUserIdAsync();
        if (userId is null)
        {
            return;
        }

        using var _ = new BusyScope(b => IsLoading = b);
        try
        {
            if (saveUsername)
            {
                var updated = await userService.ChangeUsernameAsync(userId.Value, NewUsername);
                sessionService.UpdateCurrentUser(updated);
                CurrentUsername = updated.Username;
                NewUsername = string.Empty;
            }
            if (saveEmail)
            {
                var updated = await userService.ChangeEmailAsync(userId.Value, NewEmail);
                sessionService.UpdateCurrentUser(updated);
                CurrentEmail = updated.Email;
                NewEmail = string.Empty;
            }
            SuccessMessage = "Account info updated.";
        }
        catch (Exception ex)
        {
            HandleSaveException(ex);
        }
    }

    [RelayCommand]
    private async Task SavePasswordAsync()
    {
        BeginSave(ProfileSection.Password);

        if (!ValidationHelper.IsValidPassword(NewPassword))
        {
            FocusTarget = "newPassword";
            ErrorMessage = "New password must be at least 8 characters.";
            return;
        }

        if (NewPassword != ConfirmPassword)
        {
            FocusTarget = "confirmPassword";
            ErrorMessage = "Passwords do not match.";
            return;
        }

        var userId = await GetUserIdAsync();
        if (userId is null)
        {
            return;
        }

        using var _ = new BusyScope(b => IsLoading = b);
        try
        {
            await userService.ChangePasswordAsync(userId.Value, CurrentPassword, NewPassword);
            CurrentPassword = string.Empty;
            NewPassword = string.Empty;
            ConfirmPassword = string.Empty;
            SuccessMessage = "Password updated.";
        }
        catch (Exception ex)
        {
            HandleSaveException(ex);
        }
    }

    [RelayCommand]
    private async Task SavePhoneAsync()
    {
        BeginSave(ProfileSection.Phone);

        var phone = string.IsNullOrWhiteSpace(NewPhone) ? null : NewPhone;
        if (phone != null && !ValidationHelper.IsValidPhone(phone))
        {
            FocusTarget = "phone";
            ErrorMessage = "Invalid phone number format.";
            return;
        }

        var userId = await GetUserIdAsync();
        if (userId is null)
        {
            return;
        }

        using var _ = new BusyScope(b => IsLoading = b);
        try
        {
            var updated = await userService.ChangePhoneAsync(userId.Value, phone);
            sessionService.UpdateCurrentUser(updated);
            CurrentPhone = updated.PhoneNumber ?? string.Empty;
            NewPhone = string.Empty;
            SuccessMessage = "Phone updated.";
        }
        catch (Exception ex)
        {
            HandleSaveException(ex);
        }
    }

    [RelayCommand]
    private async Task DeleteAccountAsync()
    {
        var confirmed = await dialogService.ShowConfirmAsync(
            "Delete Account",
            "Are you sure? All your data will be permanently deleted.",
            "Delete",
            "Cancel");

        if (!confirmed)
        {
            return;
        }

        var userId = await GetUserIdAsync();
        if (userId is null)
        {
            return;
        }

        using var _ = new BusyScope(b => IsLoading = b);
        try
        {
            await userService.DeleteAccountAsync(userId.Value);
            sessionService.ClearCurrentUser();
            await navigationService.GoToAsync("//login");
        }
        catch (Exception)
        {
            await dialogService.ShowAlertAsync("Error", "Could not delete account. Please try again.", "OK");
        }
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        sessionService.ClearCurrentUser();
        await navigationService.GoToAsync("//login");
    }
}
