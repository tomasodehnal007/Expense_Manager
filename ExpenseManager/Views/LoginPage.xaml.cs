using ExpenseManager.ViewModels;
using System.ComponentModel;

namespace ExpenseManager.Views;

public partial class LoginPage : ContentPage
{
    private readonly LoginViewModel _viewModel;

    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.InitializeCommand.ExecuteAsync(null);
        Dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(100), () => EntryEmail.Focus());
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(LoginViewModel.FocusTarget))
        {
            return;
        }

        var target = _viewModel.FocusTarget;
        Dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(100), () =>
        {
            var entry = target switch
            {
                "username" => EntryUsername,
                "email" => EntryEmail,
                "password" => EntryPassword,
                "phone" => EntryPhone,
                _ => null
            };
            entry?.Focus();
        });
    }
}
