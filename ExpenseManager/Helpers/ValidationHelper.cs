using System.Text.RegularExpressions;

namespace ExpenseManager.Helpers;

public static class ValidationHelper
{
    private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
    private static readonly Regex PhoneRegex = new(@"^\+?[\d\s\-\(\)]{7,15}$", RegexOptions.Compiled);

    public static bool IsValidUsername(string username) => !string.IsNullOrWhiteSpace(username);
    public static bool IsValidEmail(string email) => EmailRegex.IsMatch(email);
    public static bool IsValidPhone(string phone) => PhoneRegex.IsMatch(phone);
    public static bool IsValidPassword(string password) => password.Length >= 8;
}
