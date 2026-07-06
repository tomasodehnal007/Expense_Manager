namespace ExpenseManager.Services;

public class DomainException(string message, string? fieldName = null) : Exception(message)
{
    public string? FieldName { get; } = fieldName;
}
