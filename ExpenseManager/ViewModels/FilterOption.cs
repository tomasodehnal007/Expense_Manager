namespace ExpenseManager.ViewModels;

public record FilterOption<T>(string Label, T? Value) where T : struct;
