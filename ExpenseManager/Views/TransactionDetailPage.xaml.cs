using ExpenseManager.ViewModels;
using System.ComponentModel;

namespace ExpenseManager.Views;

public partial class TransactionDetailPage : ContentPage
{
    private readonly TransactionDetailViewModel _viewModel;

    public TransactionDetailPage(TransactionDetailViewModel viewModel)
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
        if (e.PropertyName != nameof(TransactionDetailViewModel.FocusTarget))
        {
            return;
        }

        var target = _viewModel.FocusTarget;
        Dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(100), () =>
        {
            var entry = target switch
            {
                "amount" => EntryAmount,
                "description" => EntryDescription,
                _ => null
            };
            entry?.Focus();
        });
    }
}
