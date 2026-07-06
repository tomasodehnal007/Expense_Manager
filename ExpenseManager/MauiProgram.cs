using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using ExpenseManager.Database;
using ExpenseManager.Database.Repositories;
using ExpenseManager.Services;
using ExpenseManager.ViewModels;
using ExpenseManager.Views;

namespace ExpenseManager;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            })
            .ConfigureMauiHandlers(handlers =>
            {
#if WINDOWS
                static void MakeTextBoxTransparent(Microsoft.UI.Xaml.Controls.TextBox tb)
                {
                    var transparent = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
                    tb.Background = transparent;
                    tb.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
                    tb.Padding = new Microsoft.UI.Xaml.Thickness(0);
                    tb.Resources["TextControlBackground"] = transparent;
                    tb.Resources["TextControlBackgroundPointerOver"] = transparent;
                    tb.Resources["TextControlBackgroundFocused"] = transparent;
                    tb.Resources["TextControlBackgroundDisabled"] = transparent;
                    tb.Resources["TextControlBorderBrush"] = transparent;
                    tb.Resources["TextControlBorderBrushPointerOver"] = transparent;
                    tb.Resources["TextControlBorderBrushFocused"] = transparent;
                    tb.Resources["TextControlBorderBrushDisabled"] = transparent;
                }

                Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("TransparentEntry",
                    (handler, _) => MakeTextBoxTransparent(handler.PlatformView));
                Microsoft.Maui.Handlers.EditorHandler.Mapper.AppendToMapping("TransparentEditor",
                    (handler, _) => MakeTextBoxTransparent(handler.PlatformView));
                Microsoft.Maui.Handlers.PickerHandler.Mapper.AppendToMapping("TransparentPicker", (handler, _) =>
                {
                    handler.PlatformView.Loaded += (_, _) =>
                    {
                        var transparent = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
                        handler.PlatformView.Background = transparent;
                        handler.PlatformView.BorderBrush = transparent;
                        handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
                        handler.PlatformView.Padding = new Microsoft.UI.Xaml.Thickness(0);
                        handler.PlatformView.Resources["ComboBoxBackground"] = transparent;
                        handler.PlatformView.Resources["ComboBoxBackgroundPointerOver"] = transparent;
                        handler.PlatformView.Resources["ComboBoxBackgroundPressed"] = transparent;
                        handler.PlatformView.Resources["ComboBoxBackgroundDisabled"] = transparent;
                        handler.PlatformView.Resources["ComboBoxBorderBrush"] = transparent;
                        handler.PlatformView.Resources["ComboBoxBorderBrushPointerOver"] = transparent;
                        handler.PlatformView.Resources["ComboBoxBorderBrushPressed"] = transparent;
                        handler.PlatformView.Resources["ComboBoxBorderBrushDisabled"] = transparent;
                        handler.PlatformView.Resources["ComboBoxBorderBrushFocused"] = transparent;
                    };
                });
                Microsoft.Maui.Handlers.DatePickerHandler.Mapper.AppendToMapping("TransparentDatePicker", (handler, _) =>
                {
                    handler.PlatformView.Loaded += (_, _) =>
                    {
                        var transparent = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
                        handler.PlatformView.Background = transparent;
                        handler.PlatformView.BorderBrush = transparent;
                        handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
                        handler.PlatformView.Resources["DatePickerBackground"] = transparent;
                        handler.PlatformView.Resources["DatePickerBorderBrush"] = transparent;
                        handler.PlatformView.Resources["DatePickerBorderBrushPointerOver"] = transparent;
                        handler.PlatformView.Resources["DatePickerBorderBrushPressed"] = transparent;
                    };
                });
                Microsoft.Maui.Handlers.TimePickerHandler.Mapper.AppendToMapping("TransparentTimePicker", (handler, _) =>
                {
                    handler.PlatformView.Loaded += (_, _) =>
                    {
                        var transparent = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
                        handler.PlatformView.Background = transparent;
                        handler.PlatformView.BorderBrush = transparent;
                        handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
                        handler.PlatformView.Resources["TimePickerBackground"] = transparent;
                        handler.PlatformView.Resources["TimePickerBorderBrush"] = transparent;
                        handler.PlatformView.Resources["TimePickerBorderBrushPointerOver"] = transparent;
                        handler.PlatformView.Resources["TimePickerBorderBrushPressed"] = transparent;
                    };
                });
#endif
            });
    
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "expensemanager.db");
        builder.Services.AddSingleton(_ => new DatabaseContext(dbPath));
        builder.Services.AddSingleton<IDatabaseInitializer>(sp => sp.GetRequiredService<DatabaseContext>());
        builder.Services.AddSingleton<IUserRepository, UserRepository>();
        builder.Services.AddSingleton<ICategoryRepository, CategoryRepository>();
        builder.Services.AddSingleton<ITransactionRepository, TransactionRepository>();
        builder.Services.AddSingleton<IAuthService, AuthService>();
        builder.Services.AddSingleton<IUserService, UserService>();
        builder.Services.AddSingleton<ITransactionFilterService, TransactionFilterService>();
        builder.Services.AddSingleton<ITransactionService, TransactionService>();
        builder.Services.AddSingleton<ICategoryService, CategoryService>();
        builder.Services.AddSingleton<IImportExportService, ImportExportService>();
        builder.Services.AddSingleton<ISessionService, SessionService>();
        builder.Services.AddSingleton<IUiDialogService, UiDialogService>();
        builder.Services.AddSingleton<IJsonFileService, JsonFileService>();
        builder.Services.AddSingleton<INavigationService, ShellNavigationService>();

        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<ProfileViewModel>();
        builder.Services.AddTransient<ProfilePage>();
        builder.Services.AddTransient<TransactionDetailViewModel>();
        builder.Services.AddTransient<TransactionDetailPage>();
        builder.Services.AddTransient<TransactionsViewModel>();
        builder.Services.AddTransient<TransactionsPage>();
        builder.Services.AddTransient<CategoriesViewModel>();
        builder.Services.AddTransient<CategoriesPage>();
        builder.Services.AddTransient<ChartsViewModel>();
        builder.Services.AddTransient<ChartsPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}