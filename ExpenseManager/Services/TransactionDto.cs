using ExpenseManager.Models;

namespace ExpenseManager.Services;

public record TransactionDto
{
    public decimal Amount { get; init; }
    public DateTime Date { get; init; }
    public string Description { get; init; } = string.Empty;
    public string? Notes { get; init; }
    public int CategoryId { get; init; }
    public TransactionType Type { get; init; }
}