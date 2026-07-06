using ExpenseManager.Database.Repositories;
using ExpenseManager.Models;

namespace ExpenseManager.Services;

public class TransactionService(ITransactionRepository transactionRepository) : ITransactionService
{
    public async Task<decimal> GetBalanceAsync(int userId)
    {
        var transactions = await transactionRepository.GetByUserIdAsync(userId);
        return transactions.Sum(t => t.SignedAmount);
    }

    public Task<IReadOnlyList<Transaction>> GetRecentAsync(int userId, int count = 10) =>
        transactionRepository.GetRecentByUserIdAsync(userId, count);

    public Task<IReadOnlyList<Transaction>> GetForUserAsync(int userId) =>
        transactionRepository.GetByUserIdAsync(userId);

    public Task<Transaction?> GetByIdAsync(int id) =>
        transactionRepository.GetByIdAsync(id);

    public Task CreateAsync(Transaction transaction) =>
        transactionRepository.CreateAsync(transaction);

    public Task UpdateAsync(Transaction transaction) =>
        transactionRepository.UpdateAsync(transaction);

    public Task DeleteAsync(int id) =>
        transactionRepository.DeleteAsync(id);
}
