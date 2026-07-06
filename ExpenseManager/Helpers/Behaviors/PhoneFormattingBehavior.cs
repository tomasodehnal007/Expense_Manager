using System.Text;

namespace ExpenseManager.Helpers;

public class PhoneFormattingBehavior : Behavior<Entry>
{
    protected override void OnAttachedTo(Entry entry)
    {
        base.OnAttachedTo(entry);
        entry.TextChanged += OnTextChanged;
    }

    protected override void OnDetachingFrom(Entry entry)
    {
        base.OnDetachingFrom(entry);
        entry.TextChanged -= OnTextChanged;
    }

    private static void OnTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (sender is not Entry entry)
        {
            return;
        }

        var text = e.NewTextValue ?? string.Empty;
        var formatted = Format(text);
        if (formatted == text)
        {
            return;
        }

        entry.TextChanged -= OnTextChanged;
        entry.Text = formatted;
        entry.TextChanged += OnTextChanged;
    }

    private static string Format(string input)
    {
        var hasPlus = input.StartsWith('+');
        var digits = new string(input.Where(char.IsDigit).ToArray());

        if (digits.Length == 0)
        {
            return hasPlus ? "+" : string.Empty;
        }

        var sb = new StringBuilder();
        if (hasPlus)
        {
            sb.Append('+');
        }

        for (var i = 0; i < digits.Length; i++)
        {
            if (i > 0 && i % 3 == 0)
            {
                sb.Append(' ');
            }
            sb.Append(digits[i]);
        }

        return sb.ToString();
    }
}