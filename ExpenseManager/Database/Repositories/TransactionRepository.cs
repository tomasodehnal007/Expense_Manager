using ExpenseManager.Models;

namespace ExpenseManager.Database.Repositories;

public class TransactionRepository(DatabaseContext context) : ITransactionRepository
{
    public async Task<IReadOnlyList<Transaction>> GetByUserIdAsync(int userId) =>
        await context.Connection.Table<Transaction>().Where(t => t.UserId == userId).ToListAsync();

    public async Task<IReadOnlyList<Transaction>> GetRecentByUserIdAsync(int userId, int count) =>
        await context.Connection.Table<Transaction>()
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.Date)
            .Take(count)
            .ToListAsync();

    public Task<Transaction?> GetByIdAsync(int id) =>
        context.Connection.Table<Transaction>().Where(t => t.Id == id).FirstOrDefaultAsync();

    public Task CreateAsync(Transaction transaction) =>
        context.Connection.InsertAsync(transaction);

    public Task UpdateAsync(Transaction transaction) =>
        context.Connection.UpdateAsync(transaction);

    public async Task DeleteAsync(int id)
    {
        var transaction = await GetByIdAsync(id);
        if (transaction != null)
        {
            await context.Connection.DeleteAsync(transaction);
        }
    }

    public Task DeleteAllByUserIdAsync(int userId) =>
        context.Connection.ExecuteAsync("DELETE FROM \"Transaction\" WHERE UserId = ?", userId);
}