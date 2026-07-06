using ExpenseManager.Models;

namespace ExpenseManager.Services;

public interface ITransactionFilterService
{
    IEnumerable<Transaction> Filter(IEnumerable<Transaction> transactions, FilterParams filter);
}