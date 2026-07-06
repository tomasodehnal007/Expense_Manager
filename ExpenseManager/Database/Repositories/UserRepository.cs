using ExpenseManager.Models;

namespace ExpenseManager.Database.Repositories;

public class UserRepository(DatabaseContext context) : IUserRepository
{
    public Task<User?> GetByIdAsync(int id) =>
        context.Connection.Table<User>().Where(u => u.Id == id).FirstOrDefaultAsync();

    public Task<User?> GetByEmailAsync(string email) =>
        context.Connection.Table<User>().Where(u => u.Email == email).FirstOrDefaultAsync();

    public Task<User?> GetByUsernameAsync(string username) =>
        context.Connection.Table<User>().Where(u => u.Username == username).FirstOrDefaultAsync();

    public async Task<IReadOnlyList<User>> GetAllAsync() =>
        await context.Connection.Table<User>().ToListAsync();

    public Task CreateAsync(User user) =>
        context.Connection.InsertAsync(user);

    public Task UpdateAsync(User user) =>
        context.Connection.UpdateAsync(user);

    public async Task DeleteAsync(int id)
    {
        var user = await GetByIdAsync(id);
        if (user != null)
        {
            await context.Connection.DeleteAsync(user);
        }
    }
}