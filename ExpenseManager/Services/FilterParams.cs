using ExpenseManager.Models;

namespace ExpenseManager.Services;

public record FilterParams
{
    public int? CategoryId { get; init; }
    public TransactionType? Type { get; init; }
    public int? Year { get; init; }
    public int? Month { get; init; }
    public int? Week { get; init; }
}