using SQLite;

namespace ExpenseManager.Models;

public class Transaction
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; init; }

    [Indexed]
    public int UserId { get; init; }

    [Indexed]
    public int CategoryId { get; set; }

    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public TransactionType Type { get; set; }

    public decimal SignedAmount => Type == TransactionType.Income ? Amount : -Amount;
}