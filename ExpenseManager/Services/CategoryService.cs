using ExpenseManager.Database.Repositories;
using ExpenseManager.Models;

namespace ExpenseManager.Services;

public class CategoryService(ICategoryRepository categoryRepository) : ICategoryService
{
    public Task<IReadOnlyList<Category>> GetAllAsync() =>
        categoryRepository.GetAllAsync();

    public Task<IReadOnlyList<Category>> GetForUserAsync(int userId) =>
        categoryRepository.GetForUserAsync(userId);

    public Task<Category?> GetByIdAsync(int id) =>
        categoryRepository.GetByIdAsync(id);

    public Task CreateAsync(Category category) =>
        categoryRepository.CreateAsync(category);

    public Task UpdateAsync(Category category) =>
        categoryRepository.UpdateAsync(category);

    public Task DeleteAsync(int id) =>
        categoryRepository.DeleteAsync(id);
}
