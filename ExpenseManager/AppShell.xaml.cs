namespace ExpenseManager;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(Views.ProfilePage), typeof(Views.ProfilePage));
        Routing.RegisterRoute(nameof(Views.TransactionDetailPage), typeof(Views.TransactionDetailPage));
        Routing.RegisterRoute(nameof(Views.TransactionsPage), typeof(Views.TransactionsPage));
        Routing.RegisterRoute(nameof(Views.CategoriesPage), typeof(Views.CategoriesPage));
        Routing.RegisterRoute(nameof(Views.ChartsPage), typeof(Views.ChartsPage));
    }
}