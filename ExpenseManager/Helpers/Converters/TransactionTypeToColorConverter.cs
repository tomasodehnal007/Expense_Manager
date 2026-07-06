using System.Globalization;
using ExpenseManager.Models;

namespace ExpenseManager.Helpers;

public class TransactionTypeToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is TransactionType.Income
            ? Color.FromArgb("#2E7D32")
            : Color.FromArgb("#C62828");
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotImplementedException();
}