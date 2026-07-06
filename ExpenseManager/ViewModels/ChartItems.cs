namespace ExpenseManager.ViewModels;

public class CategoryBarItem
{
    public string Name { get; init; } = "";
    public string AmountText { get; init; } = "";
    public double Fraction { get; init; }
    public Color BarColor { get; init; } = Colors.Gray;
}

public class MonthNetItem
{
    public string Month { get; init; } = "";
    public string NetText { get; init; } = "";
    public Color CardBackground { get; init; } = Colors.Transparent;
    public Color AmountColor { get; init; } = Colors.White;
}
