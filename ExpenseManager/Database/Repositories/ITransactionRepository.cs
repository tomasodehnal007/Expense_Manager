using ExpenseManager.Models;

namespace ExpenseManager.Database.Repositories;

public interface ITransactionRepository
{
    Task<IReadOnlyList<Transaction>> GetByUserIdAsync(int userId);
    Task<IReadOnlyList<Transaction>> GetRecentByUserIdAsync(int userId, int count);
    Task<Transaction?> GetByIdAsync(int id);
    Task CreateAsync(Transaction transaction);
    Task UpdateAsync(Transaction transaction);
    Task DeleteAsync(int id);
    Task DeleteAllByUserIdAsync(int userId);
}
