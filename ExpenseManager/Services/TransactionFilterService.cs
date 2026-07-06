using System.Globalization;
using ExpenseManager.Models;

namespace ExpenseManager.Services;

public class TransactionFilterService : ITransactionFilterService
{
    public IEnumerable<Transaction> Filter(IEnumerable<Transaction> transactions, FilterParams filter)
    {
        if (filter.CategoryId.HasValue)
        {
            transactions = transactions.Where(t => t.CategoryId == filter.CategoryId.Value);
        }

        if (filter.Type.HasValue)
        {
            transactions = transactions.Where(t => t.Type == filter.Type.Value);
        }

        if (filter.Year.HasValue)
        {
            transactions = transactions.Where(t => t.Date.Year == filter.Year.Value);
        }

        if (filter.Month.HasValue)
        {
            transactions = transactions.Where(t => t.Date.Month == filter.Month.Value);
        }

        if (filter.Week.HasValue)
        {
            transactions = transactions.Where(t => ISOWeek.GetWeekOfYear(t.Date) == filter.Week.Value);
        }

        return transactions;
    }
}