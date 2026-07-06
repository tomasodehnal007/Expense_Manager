using ExpenseManager.Models;

namespace ExpenseManager.Database.Repositories;

public class CategoryRepository(DatabaseContext context) : ICategoryRepository
{
    public async Task<IReadOnlyList<Category>> GetAllAsync() =>
        await context.Connection.Table<Category>().ToListAsync();

    public async Task<IReadOnlyList<Category>> GetForUserAsync(int userId) =>
        await context.Connection.Table<Category>()
            .Where(c => c.IsDefault || c.UserId == userId)
            .ToListAsync();

    public Task<Category?> GetByIdAsync(int id) =>
        context.Connection.Table<Category>().Where(c => c.Id == id).FirstOrDefaultAsync();

    public Task CreateAsync(Category category) =>
        context.Connection.InsertAsync(category);

    public Task UpdateAsync(Category category) =>
        context.Connection.UpdateAsync(category);

    public async Task DeleteAsync(int id)
    {
        var category = await GetByIdAsync(id);
        if (category != null)
        {
            await context.Connection.DeleteAsync(category);
        }
    }
}