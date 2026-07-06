using ExpenseManager.ViewModels;

namespace ExpenseManager.Views;

public partial class ChartsPage : ContentPage
{
    private readonly ChartsViewModel _viewModel;

    public ChartsPage(ChartsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.AppearingCommand.ExecuteAsync(null);
    }
}
