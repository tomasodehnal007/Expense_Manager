using ExpenseManager.Models;

namespace ExpenseManager.Services;

public interface ITransactionService
{
    Task<decimal> GetBalanceAsync(int userId);
    Task<IReadOnlyList<Transaction>> GetRecentAsync(int userId, int count = 10);
    Task<IReadOnlyList<Transaction>> GetForUserAsync(int userId);
    Task<Transaction?> GetByIdAsync(int id);
    Task CreateAsync(Transaction transaction);
    Task UpdateAsync(Transaction transaction);
    Task DeleteAsync(int id);
}
