using ExpenseManager.ViewModels;
using System.ComponentModel;

namespace ExpenseManager.Views;

public partial class ProfilePage : ContentPage
{
    private readonly ProfileViewModel _viewModel;

    public ProfilePage(ProfileViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.AppearingCommand.ExecuteAsync(null);
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(ProfileViewModel.FocusTarget))
        {
            return;
        }

        var target = _viewModel.FocusTarget;
        Dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(100), () =>
        {
            var entry = target switch
            {
                "username" => EntryNewUsername,
                "email" => EntryNewEmail,
                "currentPassword" => EntryCurrentPassword,
                "newPassword" => EntryNewPassword,
                "confirmPassword" => EntryConfirmPassword,
                "phone" => EntryNewPhone,
                _ => null
            };
            entry?.Focus();
        });
    }
}
